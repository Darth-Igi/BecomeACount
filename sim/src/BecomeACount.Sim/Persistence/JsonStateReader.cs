using System.Globalization;
using System.Text.Json;

namespace BecomeACount.Sim.Persistence;

/// <summary>Ein beim Lesen gefundener Verweis; der Pfad wird erst bei Bedarf gebildet (Leistung).</summary>
public readonly record struct ReadRef(RefKind Kind, int Id, JsonStateReader Owner, string Name)
{
    /// <summary>JSON-Pfad der Verweisstelle.</summary>
    public string Path => Owner.PathOf(Name);
}

/// <summary>
/// Liest den Zustand aus einem JSON-Element nach Namen. Jedes gelesene Feld wird vermerkt;
/// <see cref="CheckAllConsumed"/> meldet unbekannte Felder (L010). Verweise werden gesammelt (<see cref="Refs"/>).
/// </summary>
public sealed class JsonStateReader : IStateReader
{
    private sealed class Context
    {
        public readonly List<JsonStateReader> Readers = new();
        public readonly List<ReadRef> Refs = new();
    }

    private readonly JsonElement _el;
    private readonly JsonStateReader? _parent;
    private readonly string _segment;   // Feldname, oder Wurzelpfad beim Wurzelleser
    private readonly int _index;        // >= 0: Listenelement
    private readonly Context _ctx;
    private List<string>? _used;

    private JsonStateReader(JsonElement el, JsonStateReader? parent, string segment, int index, Context ctx)
    {
        _el = el; _parent = parent; _segment = segment; _index = index; _ctx = ctx;
        ctx.Readers.Add(this);
    }

    /// <summary>Wurzelleser über einem Element.</summary>
    public static JsonStateReader Root(JsonElement element, string path) => new(element, null, path, -1, new Context());

    /// <summary>Alle gelesenen Verweise in Lesereihenfolge.</summary>
    public IReadOnlyList<ReadRef> Refs => _ctx.Refs;

    /// <summary>JSON-Pfad dieses Lesers.</summary>
    public string Path => _parent is null ? _segment : _index >= 0 ? $"{_parent.Path}[{_index}]" : $"{_parent.Path}.{_segment}";

    internal string PathOf(string field) => field.Length == 0 ? Path : $"{Path}.{field}";

    private static string Kind(JsonValueKind k) => k switch
    {
        JsonValueKind.Object => "Objekt", JsonValueKind.Array => "Liste", JsonValueKind.String => "Text",
        JsonValueKind.Number => "Zahl", JsonValueKind.True or JsonValueKind.False => "Wahrheitswert", _ => "null",
    };

    private JsonElement Field(string name)
    {
        if (name.Length == 0 && _el.ValueKind != JsonValueKind.Object) return _el;   // Einzelwert in einer Liste
        if (_el.ValueKind != JsonValueKind.Object)
            throw new SaveException("L010", PathOf(name), $"{Path} ist {Kind(_el.ValueKind)}, erwartet wird ein Objekt mit dem Feld \"{name}\".");
        if (!_el.TryGetProperty(name, out var v))
            throw new SaveException("L010", PathOf(name), $"Pflichtfeld \"{name}\" fehlt in {Path}.");
        (_used ??= new List<string>(16)).Add(name);
        return v;
    }

    private SaveException Wrong(string name, string erwartet, JsonValueKind found) =>
        new("L010", PathOf(name), $"{PathOf(name)}: {erwartet} erwartet, gefunden: {Kind(found)}.");

    /// <inheritdoc />
    public IStateReader Object(string name)
    {
        var v = Field(name);
        if (v.ValueKind != JsonValueKind.Object) throw Wrong(name, "Objekt", v.ValueKind);
        return new JsonStateReader(v, this, name, -1, _ctx);
    }

    /// <inheritdoc />
    public IReadOnlyList<IStateReader> List(string name)
    {
        var v = Field(name);
        if (v.ValueKind != JsonValueKind.Array) throw Wrong(name, "Liste", v.ValueKind);
        var list = new List<IStateReader>(v.GetArrayLength());
        int i = 0;
        foreach (var e in v.EnumerateArray()) list.Add(new JsonStateReader(e, this, name, i++, _ctx));
        return list;
    }

    /// <inheritdoc />
    public long Int(string name)
    {
        var v = Field(name);
        if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt64(out long x)) throw Wrong(name, "Ganzzahl", v.ValueKind);
        return x;
    }

    /// <inheritdoc />
    public ulong UInt(string name)
    {
        var v = Field(name);
        if (v.ValueKind != JsonValueKind.String) throw Wrong(name, "Hex-Text", v.ValueKind);
        string s = v.GetString()!;
        if (s.Length != 16 || !ulong.TryParse(s, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong x))
            throw new SaveException("L010", PathOf(name), $"{PathOf(name)}: \"{s}\" ist kein 16-stelliger Hex-Text.");
        return x;
    }

    /// <inheritdoc />
    public bool Bool(string name)
    {
        var v = Field(name);
        if (v.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) throw Wrong(name, "Wahrheitswert", v.ValueKind);
        return v.GetBoolean();
    }

    /// <inheritdoc />
    public string String(string name)
    {
        var v = Field(name);
        if (v.ValueKind != JsonValueKind.String) throw Wrong(name, "Text", v.ValueKind);
        return v.GetString()!;
    }

    /// <inheritdoc />
    public int Ref(string name, RefKind kind)
    {
        var v = Field(name);
        if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out int id)) throw Wrong(name, "Ganzzahl", v.ValueKind);
        if (id < 0) throw new SaveException("L031", PathOf(name), $"{PathOf(name)}: Verweis {id} ist negativ.");
        _ctx.Refs.Add(new ReadRef(kind, id, this, name));
        return id;
    }

    /// <summary>Meldet das erste Feld, das niemand gelesen hat (L010).</summary>
    public void CheckAllConsumed()
    {
        foreach (var r in _ctx.Readers)
        {
            if (r._el.ValueKind != JsonValueKind.Object) continue;
            foreach (var prop in r._el.EnumerateObject())
                if (r._used is null || !r._used.Contains(prop.Name))
                    throw new SaveException("L010", r.PathOf(prop.Name), $"Unbekanntes Feld \"{prop.Name}\" in {r.Path}.");
        }
    }
}
