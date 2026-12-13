using System.Text.Json;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.World;
using static BecomeACount.Sim.Tests.Data.TestData;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>Schema-Gleichlauf, abgeleitete Zufallsströme, Zustandsfeld ContentHash, echte Daten in data/.</summary>
public class ContentSupportTests
{
    private static string? FindDataDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "data");
            if (Directory.Exists(Path.Combine(candidate, "schema"))) return candidate;
            dir = dir.Parent;
        }
        return null;
    }

    private static string[] SchemaEnum(string file, params string[] path)
    {
        var dataDir = FindDataDir() ?? throw new InvalidOperationException("data/ nicht gefunden");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dataDir, "schema", file)));
        var el = doc.RootElement;
        foreach (var p in path) el = el.GetProperty(p);
        return el.EnumerateArray().Select(e => e.GetString()!).OrderBy(x => x, StringComparer.Ordinal).ToArray();
    }

    [Fact]
    public void SchemaGleichlauf_AufzaehlungenImSchemaUndImLoaderSindGleich()
    {
        var t = ContentLoader.EnumTables;
        var cases = new (string Key, string[] Schema)[]
        {
            ("quelle", SchemaEnum("common.schema.json", "$defs", "quelle", "enum")),
            ("nachweis.art", SchemaEnum("common.schema.json", "$defs", "nachweis", "properties", "art", "enum")),
            ("koordinaten.genauigkeit", SchemaEnum("common.schema.json", "$defs", "koordinaten", "properties", "genauigkeit", "enum")),
            ("betrag.einheit", SchemaEnum("common.schema.json", "$defs", "betrag", "properties", "einheit", "enum")),
            ("ort.typ", SchemaEnum("ort.schema.json", "$defs", "ort", "properties", "typ", "enum")),
            ("ort.siedlung.zustand", SchemaEnum("ort.schema.json", "$defs", "ort", "properties", "siedlung", "properties", "zustand", "enum")),
            ("haus.typ", SchemaEnum("haus.schema.json", "$defs", "haus", "properties", "typ", "enum")),
            ("haus.stand", SchemaEnum("haus.schema.json", "$defs", "haus", "properties", "stand", "enum")),
            ("person.geschlecht", SchemaEnum("person.schema.json", "$defs", "person", "properties", "geschlecht", "enum")),
            ("person.stellung", SchemaEnum("person.schema.json", "$defs", "person", "properties", "stellung", "enum")),
            ("recht.art", SchemaEnum("recht.schema.json", "$defs", "recht", "properties", "art", "enum")),
            ("recht.form", SchemaEnum("recht.schema.json", "$defs", "recht", "properties", "form", "enum")),
        };
        Assert.Equal(cases.Length, t.Count);
        foreach (var (key, schema) in cases)
            Assert.True(schema.SequenceEqual(t[key]), $"{key}: Schema [{string.Join(",", schema)}] <> Loader [{string.Join(",", t[key])}]");
    }

    [Fact]
    public void Derive_GleicheSchluessel_GleicherStrom()
    {
        var a = DeterministicRandom.Derive(42, StateHasher.Fnv64("ort-trais"), StateHasher.Fnv64("einwohner"));
        var b = DeterministicRandom.Derive(42, StateHasher.Fnv64("ort-trais"), StateHasher.Fnv64("einwohner"));
        for (int i = 0; i < 20; i++) Assert.Equal(a.NextULong(), b.NextULong());
    }

    [Fact]
    public void Derive_AndereSchluesselOderSeed_AndererStrom()
    {
        ulong First(ulong seed, string o, string f) => DeterministicRandom.Derive(seed, StateHasher.Fnv64(o), StateHasher.Fnv64(f)).NextULong();
        var basis = First(42, "ort-trais", "einwohner");
        Assert.NotEqual(basis, First(43, "ort-trais", "einwohner"));
        Assert.NotEqual(basis, First(42, "ort-gambach", "einwohner"));
        Assert.NotEqual(basis, First(42, "ort-trais", "hufen"));
        Assert.NotEqual(First(42, "a", "b"), First(42, "b", "a"));
    }

    [Fact]
    public void Derive_VerbrauchtDenHauptstromNicht()
    {
        var main = new DeterministicRandom(7);
        ulong vorher = main.State;
        DeterministicRandom.Derive(7, 1, 2).NextULong();
        Assert.Equal(vorher, main.State);
    }

    [Fact]
    public void Fnv64_IstStabil()
    {
        Assert.Equal(StateHasher.Fnv64("ort-trais"), StateHasher.Fnv64("ort-trais"));
        Assert.NotEqual(StateHasher.Fnv64("ort-trais"), StateHasher.Fnv64("ort-gambach"));
    }

    [Fact]
    public void SpanneSample_LiegtInDerSpanneUndHaengtNurVonSeedIdUndFeldAb()
    {
        var s = new Spanne(80, 140, Quelle.Ergaenzt);
        for (ulong seed = 0; seed < 200; seed++)
        {
            int v = s.Sample(seed, "ort-trais", "einwohner");
            Assert.InRange(v, 80, 140);
            Assert.Equal(v, s.Sample(seed, "ort-trais", "einwohner"));
        }
        Assert.Equal(5, new Spanne(5, 5, Quelle.Belegt).Sample(1, "x", "y"));
        Assert.True(Enumerable.Range(0, 50).Select(i => s.Sample((ulong)i, "ort-trais", "einwohner")).Distinct().Count() > 10);
    }

    [Fact]
    public void SpanneSample_NeuerOrtVerschiebtAndereStartwerteNicht()
    {
        var a = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        var f = Valid();
        f["regionen/wetterau/orte-neu.json"] = "{ \"format\": 1, \"art\": \"orte\", \"eintraege\": [" +
            "{ \"id\": \"ort-aaa\", \"name\": \"Neu\", \"region\": \"region-wetterau\", \"typ\": \"dorf\", " + Belegt +
            ", \"lage\": { \"koordinaten\": { \"breite\": 50.3, \"laenge\": 8.7 } }, \"siedlung\": { \"zustand\": \"bewohnt\" }, \"nachbarorte\": [\"ort-trais\"] }] }";
        var b = ContentLoader.LoadOrThrow(new InMemoryDataSource(f));
        a.TryGetOrt("ort-trais", out var ta); b.TryGetOrt("ort-trais", out var tb);
        Assert.NotEqual(ta.Value, tb.Value);   // Int-Ids verschieben sich ...
        Assert.Equal(a.Ort(ta).Einwohner!.Value.Sample(9, a.Ort(ta).Key, "einwohner"),
                     b.Ort(tb).Einwohner!.Value.Sample(9, b.Ort(tb).Key, "einwohner"));   // ... Startwerte nicht
    }

    [Fact]
    public void SimState_ContentHash_GehtInDiePruefsummeEin_UndOhneInhaltBleibtSieGleich()
    {
        SimState Neu() => new() { Date = GameDate.Start(1250), Random = new DeterministicRandom(1) };
        var ohne = Neu().ComputeHash();
        var s = Neu();
        Assert.Equal(ohne, s.ComputeHash());
        s.ContentHash = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid())).ContentHash;
        Assert.NotEqual(ohne, s.ComputeHash());
        var t = Neu(); t.ContentHash = s.ContentHash + 1;
        Assert.NotEqual(s.ComputeHash(), t.ComputeHash());
    }

    [Fact]
    public void EchteDaten_AusDataVerzeichnis_LadenFehlerfrei()
    {
        var dir = FindDataDir();
        Assert.NotNull(dir);
        var r = ContentLoader.Load(new FileSystemDataSource(dir!));
        Assert.True(r.Success, string.Join("\n", r.Diagnostics.Select(d => d.Severity + " " + d)));
        Assert.Equal(r.Catalog!.ContentHash, ContentLoader.Load(new FileSystemDataSource(dir!)).Catalog!.ContentHash);
    }

    [Fact]
    public void FileSystemDataSource_LiestVerzeichnisRekursiv()
    {
        string tmp = Path.Combine(Path.GetTempPath(), "bac-" + Guid.NewGuid().ToString("N"));   // nur Testwerkzeug, kein Spielzustand
        try
        {
            foreach (var (path, text) in Valid())
            {
                var full = Path.Combine(tmp, path);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, text);
            }
            var disk = ContentLoader.LoadOrThrow(new FileSystemDataSource(tmp));
            var mem = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
            Assert.Equal(mem.ContentHash, disk.ContentHash);
        }
        finally { if (Directory.Exists(tmp)) Directory.Delete(tmp, true); }
    }
}
