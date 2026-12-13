using System.Collections.Immutable;
using System.Text.Json;

namespace BecomeACount.Sim.Data;

/// <summary>
/// Lädt und validiert die Inhaltsdaten nach ADR 0004 und liefert einen unveränderlichen <see cref="ContentCatalog"/>.
/// Sammelt alle Befunde, liefert bei mindestens einem Fehler keinen Katalog. Ergebnis hängt nur von der Menge der
/// Dateien und Einträge ab, nie von deren Reihenfolge.
/// </summary>
public static class ContentLoader
{
    /// <summary>Einzige unterstützte Formatversion.</summary>
    public const int FormatVersion = 1;
    private const int MaxJsonDepth = 32;

    /// <summary>Alle Aufzählungswerte der Zuordnungstabellen, je Schema-Feld (für den Schema-Gleichlauf-Test).</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> EnumTables { get; } =
        new SortedDictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["quelle"] = Tables.Quelle.Names,
            ["nachweis.art"] = Tables.NachweisArt.Names,
            ["ort.typ"] = Tables.OrtTyp.Names,
            ["ort.siedlung.zustand"] = Tables.Zustand.Names,
            ["koordinaten.genauigkeit"] = Tables.Genauigkeit.Names,
            ["haus.typ"] = Tables.HausTyp.Names,
            ["haus.stand"] = Tables.Stand.Names,
            ["person.geschlecht"] = Tables.Geschlecht.Names,
            ["person.stellung"] = Tables.Stellung.Names,
            ["recht.art"] = Tables.RechtArt.Names,
            ["recht.form"] = Tables.Besitzform.Names,
            ["betrag.einheit"] = Tables.Geldeinheit.Names,
        };

    /// <summary>Lädt und validiert alle Dateien der Quelle.</summary>
    public static DataLoadResult Load(IDataSource source, DataLoadOptions? options = null)
    {
        options ??= new DataLoadOptions();
        var diags = new List<DataDiagnostic>();
        var c = new Ctx(diags);
        var entries = new EntrySet();

        // Phase 1 bis 3: Dateien, Struktur, Herkunft (in sortierter Dateireihenfolge)
        var files = source.ListFiles()
            .Select(f => f.Replace('\\', '/'))
            .Where(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase) && !f.StartsWith("schema/", StringComparison.Ordinal))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(f => f, StringComparer.Ordinal)
            .ToList();
        foreach (var file in files) ReadFile(source, file, c, entries);

        // Phase 4: Id-Index
        var index = new Dictionary<string, RawEntry>(StringComparer.Ordinal);
        foreach (var e in entries.All)
        {
            if (e.Key.Length == 0) continue;
            if (index.TryGetValue(e.Key, out var first))
            {
                c.File = e.File; c.EntryId = e.Key;
                c.Err("D030", e.Path + ".id", $"Id \"{e.Key}\" doppelt, zuerst in {first.File} {first.Path}.id.");
            }
            else index[e.Key] = e;
        }

        // Phase 5 und 6 nur ohne Fehler: sie setzen aufgelöste Verweise voraus
        ContentCatalog? catalog = null;
        if (!diags.Any(d => d.Severity == DiagnosticSeverity.Fehler))
        {
            var v = new Validator(c, entries, index);
            v.CheckReferences();
            if (!diags.Any(d => d.Severity == DiagnosticSeverity.Fehler))
            {
                v.CheckConsistency();
                if (!diags.Any(d => d.Severity == DiagnosticSeverity.Fehler) &&
                    !(options.WarningsAsErrors && diags.Count > 0))
                    catalog = CatalogBuilder.Build(entries);
            }
        }

        var sorted = diags
            .OrderBy(d => d.File, StringComparer.Ordinal)
            .ThenBy(d => d.JsonPath, PathComparer.Instance)
            .ThenBy(d => d.Code, StringComparer.Ordinal)
            .ThenBy(d => d.Message, StringComparer.Ordinal)
            .ToList();
        // Fehler vor Warnungen behalten, wenn gekürzt wird (Reihenfolge der Ausgabe bleibt sortiert)
        if (sorted.Count > options.MaxDiagnostics)
        {
            int keepErrors = Math.Min(options.MaxDiagnostics, sorted.Count(d => d.Severity == DiagnosticSeverity.Fehler));
            int warnBudget = options.MaxDiagnostics - keepErrors;
            int errSeen = 0, warnSeen = 0;
            sorted = sorted.Where(d => d.Severity == DiagnosticSeverity.Fehler ? errSeen++ < keepErrors : warnSeen++ < warnBudget).ToList();
        }
        return new DataLoadResult(catalog, sorted);
    }

    /// <summary>Wie <see cref="Load"/>, wirft <see cref="DataLoadException"/> bei Fehlern.</summary>
    public static ContentCatalog LoadOrThrow(IDataSource source, DataLoadOptions? options = null)
    {
        var r = Load(source, options);
        return r.Catalog ?? throw new DataLoadException(r.Diagnostics);
    }

    private static void ReadFile(IDataSource source, string file, Ctx c, EntrySet entries)
    {
        c.File = file; c.EntryId = null; c.Refs = null;
        ReadOnlyMemory<byte> bytes;
        try { bytes = source.ReadFile(file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            c.Err("D001", "$", $"Datei nicht lesbar: {ex.Message}");
            return;
        }
        var span = bytes.Span;
        if (span.Length >= 3 && span[0] == 0xEF && span[1] == 0xBB && span[2] == 0xBF) { span = span[3..]; bytes = bytes[3..]; }

        try { _ = new System.Text.UTF8Encoding(false, true).GetCharCount(span); }
        catch (System.Text.DecoderFallbackException ex)
        {
            c.Err("D001", "$", $"Datei ist kein gültiges UTF-8 (Position {ex.Index + 1}). Datei als UTF-8 speichern.");
            return;
        }

        JsonDocument doc;
        try
        {
            DuplicateKeyScanner.Scan(span, MaxJsonDepth, (path, name) =>
            {

                c.Err("D016", path, $"Schlüssel \"{name}\" kommt im selben Objekt mehrfach vor.");
            });
            doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = MaxJsonDepth });
        }
        catch (JsonException ex)
        {
            c.Err("D001", "$", $"Kein gültiges JSON (Zeile {(ex.LineNumber ?? 0) + 1}, Position {(ex.BytePositionInLine ?? 0) + 1}): {ex.Message}");
            return;
        }

        using (doc)
        {
            var root = Obj.Of(c, doc.RootElement, "$");
            if (root is null) return;
            root.Str("$schema", false, 1, 500);
            int? format = null;
            if (!root.Has("format")) c.Err("D002", "$", $"Hülle: \"format\" fehlt (unterstützt: {FormatVersion}).");
            else
            {
                var raw = root.Raw("format", false)!.Value;
                if (raw.ValueKind != JsonValueKind.Number || !raw.TryGetInt32(out int f) || f != FormatVersion)
                    c.Err("D002", "$.format", $"Formatversion {raw.GetRawText()} nicht unterstützt (unterstützt: {FormatVersion}).");
                else format = f;
            }
            string? art = null;
            if (!root.Has("art") || root.Str("art", false, 1, 40) is not { } a)
                c.Err("D003", "$.art", "Hülle: \"art\" fehlt oder ist kein Text (regionen, orte, haeuser, personen, rechte).");
            else art = a;
            var items = root.List("eintraege", false);
            if (items is null) c.Err("D003", "$.eintraege", "Hülle: \"eintraege\" fehlt oder ist keine Liste.");
            else if (items.Count == 0) c.Err("D003", "$.eintraege", "Hülle: \"eintraege\" ist leer.");
            root.Done();
            if (art is null || items is null || items.Count == 0 || format is null) return;

            switch (art)
            {
                case "regionen": foreach (var (el, p) in items) AddIf(entries.Regionen, EntryParser.Region(c, el, p)); break;
                case "orte": foreach (var (el, p) in items) AddIf(entries.Orte, EntryParser.Ort(c, el, p)); break;
                case "haeuser": foreach (var (el, p) in items) AddIf(entries.Haeuser, EntryParser.Haus(c, el, p)); break;
                case "personen": foreach (var (el, p) in items) AddIf(entries.Personen, EntryParser.Person(c, el, p)); break;
                case "rechte": foreach (var (el, p) in items) AddIf(entries.Rechte, EntryParser.Recht(c, el, p)); break;
                case "startpunkte" or "ereignisse": break;   // reserviert für spätere ADRs, wird ignoriert
                default:
                    c.Err("D003", "$.art", $"Unbekannte art \"{art}\". Erlaubt: regionen, orte, haeuser, personen, rechte.");
                    break;
            }
            c.EntryId = null; c.Refs = null;
        }
    }

    private static void AddIf<T>(List<T> list, T? item) where T : RawEntry { if (item is not null) list.Add(item); }
}

/// <summary>Alle gelesenen Einträge, nach Art getrennt (in Lesereihenfolge: Datei ordinal, Eintrag).</summary>
internal sealed class EntrySet
{
    public readonly List<RawRegion> Regionen = new();
    public readonly List<RawOrt> Orte = new();
    public readonly List<RawHaus> Haeuser = new();
    public readonly List<RawPerson> Personen = new();
    public readonly List<RawRecht> Rechte = new();

    public IEnumerable<RawEntry> All => Regionen.Cast<RawEntry>().Concat(Orte).Concat(Haeuser).Concat(Personen).Concat(Rechte);
}

/// <summary>Vergleicht JSON-Pfade in Dokumentreihenfolge: Listenindizes numerisch, Namen ordinal.</summary>
internal sealed class PathComparer : IComparer<string>
{
    public static readonly PathComparer Instance = new();

    public int Compare(string? x, string? y)
    {
        var a = Tokens(x ?? ""); var b = Tokens(y ?? "");
        for (int i = 0; i < Math.Min(a.Count, b.Count); i++)
        {
            int r = a[i].Index.HasValue && b[i].Index.HasValue
                ? a[i].Index!.Value.CompareTo(b[i].Index!.Value)
                : string.CompareOrdinal(a[i].Name, b[i].Name);
            if (r != 0) return r;
        }
        return a.Count.CompareTo(b.Count);
    }

    private static List<(string Name, int? Index)> Tokens(string path)
    {
        var list = new List<(string, int?)>();
        int i = 0;
        while (i < path.Length)
        {
            if (path[i] == '[')
            {
                int end = path.IndexOf(']', i);
                int.TryParse(path.AsSpan(i + 1, end - i - 1), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int n);
                list.Add(("", n)); i = end + 1;
            }
            else
            {
                if (path[i] == '.') i++;
                int start = i;
                while (i < path.Length && path[i] != '.' && path[i] != '[') i++;
                list.Add((path[start..i], null));
            }
        }
        return list;
    }
}
