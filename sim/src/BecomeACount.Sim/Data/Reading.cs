using System.Collections.Immutable;
using System.Text.Json;

namespace BecomeACount.Sim.Data;

/// <summary>Verweis auf eine andere Id mit Pfad und den erlaubten Typpräfixen (z. B. "haus|person").</summary>
internal readonly record struct Ref(string Key, string Path, string Expected);

/// <summary>Sammelstelle für Meldungen der gerade gelesenen Datei und des gerade gelesenen Eintrags.</summary>
internal sealed class Ctx(List<DataDiagnostic> diags)
{
    public string File = "";
    public string? EntryId;
    public List<Ref>? Refs;
    public bool AnyError => diags.Any(d => d.Severity == DiagnosticSeverity.Fehler);

    public void Err(string code, string path, string msg) =>
        diags.Add(new DataDiagnostic(code, DiagnosticSeverity.Fehler, File, path, EntryId, msg));

    public void Warn(string code, string path, string msg) =>
        diags.Add(new DataDiagnostic(code, DiagnosticSeverity.Warnung, File, path, EntryId, msg));
}

/// <summary>Ein Wert-Wörterbuch JSON-Text zu Enum. Kulturunabhängig, kein Enum.Parse (ADR 0004).</summary>
internal sealed class EnumTable<T> where T : struct, Enum
{
    private readonly Dictionary<string, T> _map = new(StringComparer.Ordinal);
    public EnumTable(params (string Json, T Value)[] items)
    {
        foreach (var (j, v) in items) _map[j] = v;
        Names = items.Select(i => i.Json).OrderBy(x => x, StringComparer.Ordinal).ToArray();
    }
    public string[] Names { get; }
    public bool TryGet(string json, out T value) => _map.TryGetValue(json, out value);
    public string Erlaubt => string.Join(", ", Names.Select(n => "\"" + n + "\""));
}

/// <summary>Lesehilfe für ein JSON-Objekt: Pfade, Pflichtfelder, Typen, unbekannte Felder.</summary>
internal sealed class Obj
{
    private readonly Ctx _c;
    private readonly JsonElement _e;
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    public string Path { get; }

    private Obj(Ctx c, JsonElement e, string path) { _c = c; _e = e; Path = path; }

    public static Obj? Of(Ctx c, JsonElement e, string path)
    {
        if (e.ValueKind != JsonValueKind.Object)
        {
            c.Err("D012", path, $"Objekt erwartet, gefunden: {Describe(e)}.");
            return null;
        }
        return new Obj(c, e, path);
    }

    public static string Describe(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => "Text",
        JsonValueKind.Number => "Zahl",
        JsonValueKind.True or JsonValueKind.False => "Wahrheitswert",
        JsonValueKind.Array => "Liste",
        JsonValueKind.Null => "null",
        _ => "Objekt",
    };

    public bool Has(string name) { _seen.Add(name); return _e.TryGetProperty(name, out _); }
    public string P(string name) => Path + "." + name;

    private bool TryGet(string name, bool required, out JsonElement v)
    {
        _seen.Add(name);
        if (_e.TryGetProperty(name, out v)) return true;
        if (required) _c.Err("D010", Path, $"Pflichtfeld \"{name}\" fehlt.");
        return false;
    }

    public string? Str(string name, bool required, int min = 1, int max = 2000)
    {
        if (!TryGet(name, required, out var v)) return null;
        if (v.ValueKind != JsonValueKind.String)
        {
            _c.Err("D012", P(name), $"Text erwartet, gefunden: {Describe(v)}.");
            return null;
        }
        var s = v.GetString()!;
        if (s.Length < min || s.Length > max)
        {
            _c.Err("D012", P(name), $"Text mit {min} bis {max} Zeichen erwartet, gefunden: {s.Length} Zeichen.");
            return null;
        }
        return s;
    }

    public int? Int(string name, bool required, int min, int max)
    {
        if (!TryGet(name, required, out var v)) return null;
        return IntOf(_c, v, P(name), min, max);
    }

    public bool? Bool(string name)
    {
        if (!TryGet(name, false, out var v)) return null;
        if (v.ValueKind is JsonValueKind.True) return true;
        if (v.ValueKind is JsonValueKind.False) return false;
        _c.Err("D012", P(name), $"Wahrheitswert erwartet, gefunden: {Describe(v)}.");
        return null;
    }

    public T? Enum<T>(string name, EnumTable<T> table, bool required) where T : struct, Enum
    {
        if (!TryGet(name, required, out var v)) return null;
        return EnumOf(_c, v, P(name), table);
    }

    public Obj? Object(string name, bool required)
    {
        if (!TryGet(name, required, out var v)) return null;
        return Of(_c, v, P(name));
    }

    /// <summary>Liste von Elementen mit Pfad "name[i]"; null bei Fehler.</summary>
    public List<(JsonElement El, string Path)>? List(string name, bool required, bool nonEmpty = false)
    {
        if (!TryGet(name, required, out var v)) return null;
        if (v.ValueKind != JsonValueKind.Array)
        {
            _c.Err("D012", P(name), $"Liste erwartet, gefunden: {Describe(v)}.");
            return null;
        }
        var list = new List<(JsonElement, string)>();
        int i = 0;
        foreach (var item in v.EnumerateArray()) list.Add((item, $"{P(name)}[{i++}]"));
        if (nonEmpty && list.Count == 0)
        {
            _c.Err("D012", P(name), "Liste darf nicht leer sein.");
            return null;
        }
        return list;
    }

    public JsonElement? Raw(string name, bool required) => TryGet(name, required, out var v) ? v : null;

    /// <summary>Verweis auf eine Id. Format wird geprüft; Ziel und Typ erst in Phase 5.</summary>
    public Ref? Reference(string name, params string[] prefixes)
    {
        if (!TryGet(name, false, out var v)) return null;
        return RefOf(_c, v, P(name), prefixes);
    }

    /// <summary>Meldet alle nicht abgefragten Felder als D011 (in Dokumentreihenfolge).</summary>
    public void Done()
    {
        foreach (var p in _e.EnumerateObject())
            if (!_seen.Contains(p.Name))
                _c.Err("D011", P(p.Name), $"Unbekanntes Feld \"{p.Name}\". Tippfehler im Schlüssel? Erlaubt sind nur die Felder des Schemas.");
    }

    // ---- statische Helfer für Einzelwerte (auch für Listenelemente) ----
    public static int? IntOf(Ctx c, JsonElement v, string path, int min, int max)
    {
        if (v.ValueKind != JsonValueKind.Number)
        {
            c.Err("D012", path, $"Ganzzahl erwartet, gefunden: {Describe(v)}.");
            return null;
        }
        var raw = v.GetRawText();
        if (!IsPlainInteger(raw) || !v.TryGetInt32(out int n))
        {
            c.Err("D012", path, $"Ganzzahl erwartet, gefunden: {raw}.");
            return null;
        }
        if (n < min || n > max)
        {
            c.Err("D012", path, $"Wert zwischen {min} und {max} erwartet, gefunden: {n}.");
            return null;
        }
        return n;
    }

    public static T? EnumOf<T>(Ctx c, JsonElement v, string path, EnumTable<T> table) where T : struct, Enum
    {
        if (v.ValueKind != JsonValueKind.String)
        {
            c.Err("D012", path, $"Text aus {table.Erlaubt} erwartet, gefunden: {Describe(v)}.");
            return null;
        }
        var s = v.GetString()!;
        if (!table.TryGet(s, out var r))
        {
            c.Err("D012", path, $"Ungültiger Wert \"{s}\". Erlaubt: {table.Erlaubt}.");
            return null;
        }
        return r;
    }

    public static Ref? RefOf(Ctx c, JsonElement v, string path, string[] prefixes)
    {
        if (v.ValueKind != JsonValueKind.String)
        {
            c.Err("D012", path, $"Id (Text) erwartet, gefunden: {Describe(v)}.");
            return null;
        }
        var s = v.GetString()!;
        if (!Ids.IsWellFormed(s))
        {
            c.Err("D012", path, $"Id \"{s}\" hat ein ungültiges Format (erwartet z. B. ort-gambach: a-z, 0-9, Bindestrich, höchstens 64 Zeichen).");
            return null;
        }
        var r = new Ref(s, path, string.Join("|", prefixes));
        c.Refs?.Add(r);
        return r;
    }

    private static bool IsPlainInteger(string raw)
    {
        int i = raw.StartsWith('-') ? 1 : 0;
        if (i >= raw.Length) return false;
        for (; i < raw.Length; i++) if (raw[i] is < '0' or > '9') return false;
        return true;
    }
}

/// <summary>Regeln für Ids.</summary>
internal static class Ids
{
    public static readonly string[] Prefixes = { "region", "ort", "haus", "person", "recht" };

    public static bool IsWellFormed(string s)
    {
        if (s.Length > 64 || s.Length == 0) return false;
        bool prevDash = true;   // verbietet führenden Bindestrich
        foreach (char ch in s)
        {
            if (ch == '-') { if (prevDash) return false; prevDash = true; }
            else if (ch is (>= 'a' and <= 'z') or (>= '0' and <= '9')) prevDash = false;
            else return false;
        }
        if (prevDash) return false;
        int dash = s.IndexOf('-');
        return dash > 0 && Array.IndexOf(Prefixes, s[..dash]) >= 0;
    }

    public static string PrefixOf(string s) => s[..s.IndexOf('-')];
}

/// <summary>Prüft ein Dokument auf doppelte Schlüssel im selben Objekt (JsonDocument erlaubt sie still) und Syntaxfehler.</summary>
internal static class DuplicateKeyScanner
{
    private sealed class Frame(bool isObject, string path)
    {
        public bool IsObject = isObject;
        public string Path = path;
        public HashSet<string>? Names = isObject ? new HashSet<string>(StringComparer.Ordinal) : null;
        public int Index;
    }

    /// <summary>Wirft <see cref="JsonException"/> bei Syntaxfehlern.</summary>
    public static void Scan(ReadOnlySpan<byte> utf8, int maxDepth, Action<string, string> duplicate)
    {
        var reader = new Utf8JsonReader(utf8, new JsonReaderOptions { MaxDepth = maxDepth });
        var stack = new Stack<Frame>();
        string? pending = null;

        string ChildPath()
        {
            if (stack.Count == 0) return "$";
            var top = stack.Peek();
            return top.IsObject ? $"{top.Path}.{pending}" : $"{top.Path}[{top.Index}]";
        }
        void ValueDone()
        {
            if (stack.Count > 0 && !stack.Peek().IsObject) stack.Peek().Index++;
            pending = null;
        }

        while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.PropertyName:
                    pending = reader.GetString()!;
                    var top = stack.Peek();
                    if (!top.Names!.Add(pending)) duplicate($"{top.Path}.{pending}", pending);
                    break;
                case JsonTokenType.StartObject:
                    stack.Push(new Frame(true, ChildPath()));
                    break;
                case JsonTokenType.StartArray:
                    stack.Push(new Frame(false, ChildPath()));
                    break;
                case JsonTokenType.EndObject:
                case JsonTokenType.EndArray:
                    stack.Pop();
                    ValueDone();
                    break;
                default:
                    ValueDone();
                    break;
            }
        }
    }
}
