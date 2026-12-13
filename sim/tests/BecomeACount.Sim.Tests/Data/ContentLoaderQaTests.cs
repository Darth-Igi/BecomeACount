using System.Diagnostics;
using System.Globalization;
using System.Text;
using BecomeACount.Sim.Data;
using Xunit.Abstractions;
using static BecomeACount.Sim.Tests.Data.TestData;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>Zusatztests der QA-Abnahme T03 Teil 2: Kulturunabhängigkeit, Reihenfolge der Meldungen, Randfälle, Leistung.</summary>
public class ContentLoaderQaTests(ITestOutputHelper output)
{
    private sealed class BytesSource(Dictionary<string, byte[]> files, bool reverse = false) : IDataSource
    {
        public IReadOnlyList<string> ListFiles() => reverse ? files.Keys.Reverse().ToList() : files.Keys.ToList();
        public ReadOnlyMemory<byte> ReadFile(string relativePath) => files[relativePath];
    }

    private static T InCulture<T>(string name, Func<T> f)
    {
        var old = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo(name);
            return f();
        }
        finally { (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = old; }
    }

    [Theory]
    [InlineData("tr-TR")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    [InlineData("sv-SE")]
    public void Kultur_BeeinflusstWederHashNochMeldungen(string kultur)
    {
        var kaputt = Valid()
            .Mut(Orte, "\"min\": 80, \"max\": 140", "\"min\": 150, \"max\": 140")
            .Mut(Rechte, "\"anteil\": 500, \"pfandsumme\"", "\"anteil\": 600, \"pfandsumme\"")
            .Mut(Personen, "\"gestorben\": 1270", "\"gestorben\": 1200");
        ulong hash0 = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid())).ContentHash;
        string[] diag0 = Load(kaputt).Diagnostics.Select(d => d.ToString()).ToArray();
        Assert.NotEmpty(diag0);
        Assert.Equal(hash0, InCulture(kultur, () => ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid())).ContentHash));
        Assert.Equal(diag0, InCulture(kultur, () => Load(kaputt).Diagnostics.Select(d => d.ToString()).ToArray()));
    }

    [Fact]
    public void Meldungen_SindUnabhaengigVonDateireihenfolge()
    {
        var kaputt = Valid()
            .Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"burgstall\"")
            .Mut(Haeuser, "\"dienstherr\": \"haus-reich\", \"quelle\"", "\"dienstherr\": \"haus-nirgends\", \"quelle\"")
            .Mut(Personen, "\"geboren\": 1200, ", "\"geboren\": 300, ");
        var a = Load(kaputt).Diagnostics.Select(d => d.ToString()).ToArray();
        var rev = kaputt.Reverse().ToDictionary(kv => kv.Key, kv => kv.Value);
        var b = Load(rev).Diagnostics.Select(d => d.ToString()).ToArray();
        Assert.True(a.Length >= 3, string.Join("\n", a));
        Assert.Equal(a, b);
    }

    [Fact]
    public void D053_ZweitesBlattrechtAmselbenOberrecht_UeberschreitetSumme()
    {
        // Oberrecht (reich, 1000) zählt nicht; zwei Blätter mit 1000 und 1 ergeben 1001
        var f = Valid().Mut(Rechte, "{ \"id\": \"recht-zehnt-trais-a\"",
            "{ \"id\": \"recht-grundherrschaft-trais-zwei\", \"art\": \"grundherrschaft\", \"ort\": \"ort-trais\", \"inhaber\": \"haus-falkenstein\", \"form\": \"lehen\", \"herr\": \"haus-reich\", \"oberrecht\": \"recht-grundherrschaft-trais-reich\", \"anteil\": 1, " + Belegt + " },\n            { \"id\": \"recht-zehnt-trais-a\"");
        var r = Load(f);
        Assert.Contains(r.Diagnostics, d => d.Code == "D053");
        Assert.Null(r.Catalog);
    }

    [Fact]
    public void D053_OhneKette_ZaehltOberrechtMit()
    {
        // Gleiche Daten, aber das Blatt verweist nicht mehr auf das Oberrecht: 1000 + 1000 > 1000
        var f = Valid().Mut(Rechte, "\"herr\": \"haus-reich\", \"oberrecht\": \"recht-grundherrschaft-trais-reich\", \"seit\": 1230,", "\"herr\": \"haus-reich\", \"seit\": 1230,");
        Assert.Contains(Load(f).Diagnostics, d => d.Code == "D053");
    }

    [Fact]
    public void EheSeit_WirdGeprueftObwohlNichtUebernommen()
    {
        var ok = Valid().Mut(Personen, "\"ehen\": [{ \"partner\": \"person-adelheid\" }]", "\"ehen\": [{ \"partner\": \"person-adelheid\", \"seit\": 1215 }]");
        Assert.True(Load(ok).Success);
        var schlecht = Valid().Mut(Personen, "\"ehen\": [{ \"partner\": \"person-adelheid\" }]", "\"ehen\": [{ \"partner\": \"person-adelheid\", \"seit\": 3000 }]");
        Assert.Contains(Load(schlecht).Diagnostics, d => d.Code == "D012");
    }

    public static IEnumerable<object[]> Randfaelle() => new[]
    {
        new object[] { "leereDatei", Array.Empty<byte>() },
        new object[] { "arrayAlsWurzel", Encoding.UTF8.GetBytes("[1,2,3]") },
        new object[] { "skalarAlsWurzel", Encoding.UTF8.GetBytes("42") },
        new object[] { "nurLeerzeichen", Encoding.UTF8.GetBytes("   \n ") },
        new object[] { "tiefeSchachtelung", Encoding.UTF8.GetBytes(new string('[', 100) + new string(']', 100)) },
        new object[] { "formatAlsText", Encoding.UTF8.GetBytes("{ \"format\": \"1\", \"art\": \"orte\", \"eintraege\": [{}] }") },
        new object[] { "formatKomma", Encoding.UTF8.GetBytes("{ \"format\": 1.0, \"art\": \"orte\", \"eintraege\": [{}] }") },
        new object[] { "riesigeZahl", Encoding.UTF8.GetBytes("{ \"format\": 99999999999999999999, \"art\": \"orte\", \"eintraege\": [{}] }") },
        new object[] { "eintragKeinObjekt", Encoding.UTF8.GetBytes("{ \"format\": 1, \"art\": \"orte\", \"eintraege\": [1, \"x\", null, []] }") },
        new object[] { "artKeinText", Encoding.UTF8.GetBytes("{ \"format\": 1, \"art\": 5, \"eintraege\": [{}] }") },
    };

    private static byte[] Concat(string a, byte[] b, string c) => Encoding.UTF8.GetBytes(a).Concat(b).Concat(Encoding.UTF8.GetBytes(c)).ToArray();

    [Theory]
    [MemberData(nameof(Randfaelle))]
    public void Randfaelle_ErgebenMeldungenUndWerfenNicht(string name, byte[] inhalt)
    {
        var files = new Dictionary<string, byte[]> { ["x/" + name + ".json"] = inhalt };
        var r = ContentLoader.Load(new BytesSource(files));
        Assert.Null(r.Catalog);
        Assert.NotEmpty(r.Diagnostics);
        Assert.All(r.Diagnostics, d => Assert.Equal(DiagnosticSeverity.Fehler, d.Severity));
    }

    /// <summary>Fehler F1 (QA T03): Loader wirft InvalidOperationException statt D001 zu melden.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UngueltigesUtf8_ErgibtD001StattAusnahme(bool inWert)
    {
        byte[] inhalt = inWert
            ? Concat("{ \"format\": 1, \"art\": \"orte\", \"eintraege\": [ { \"id\": \"ort-x\", \"name\": \"", new byte[] { 0xC3 }, "\" } ] }")
            : new byte[] { (byte)'{', (byte)'"', (byte)'a', 0xFF, 0xFE, (byte)'"', (byte)':', (byte)'1', (byte)'}' };
        var r = ContentLoader.Load(new BytesSource(new Dictionary<string, byte[]> { ["x/kaputt.json"] = inhalt }));
        Assert.Null(r.Catalog);
        Assert.Contains(r.Diagnostics, d => d.Code == "D001");
    }

    [Fact]
    public void KoordinateAlsText_UndNegativeNull_UndGrenzen()
    {
        Assert.Contains(Load(Valid().Mut(Orte, "\"breite\": 50.451234", "\"breite\": \"50.45\"")).Diagnostics, d => d.Code == "D012");
        Assert.Contains(Load(Valid().Mut(Orte, "\"breite\": 50.451234", "\"breite\": 50.")).Diagnostics, d => d.Code == "D001");
        Assert.Contains(Load(Valid().Mut(Orte, "\"breite\": 50.451234", "\"breite\": 5E1")).Diagnostics, d => d.Code == "D015");
    }

    [Fact]
    public void EchteDaten_ReihenfolgeUnabhaengig()
    {
        string? dir = null;
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "data", "schema"))) { dir = Path.Combine(d.FullName, "data"); break; }
        Assert.NotNull(dir);
        var fs = new FileSystemDataSource(dir!);
        var files = fs.ListFiles().Where(f => !f.StartsWith("schema/", StringComparison.Ordinal) && f.EndsWith(".json", StringComparison.Ordinal))
            .ToDictionary(f => f, f => fs.ReadFile(f).ToArray());
        var a = ContentLoader.Load(new BytesSource(files));
        var b = ContentLoader.Load(new BytesSource(files, reverse: true));
        Assert.Equal(a.Diagnostics.Select(x => x.ToString()), b.Diagnostics.Select(x => x.ToString()));
        Assert.True(a.Success, string.Join("\n", a.Diagnostics));
        Assert.Equal(a.Catalog!.ContentHash, b.Catalog!.ContentHash);
        output.WriteLine($"Echte Daten: {files.Count} Dateien, Hash {a.Catalog.ContentHash:X16}, Orte {a.Catalog.Orte.Length}, Personen {a.Catalog.Personen.Length}, Rechte {a.Catalog.Rechte.Length}");
    }

    [Fact]
    public void Leistung_GrosserSyntheticerSatz()
    {
        const int regionen = 3, orteJe = 2000, personenJe = 8000, rechteJe = 4000;
        var files = new Dictionary<string, string>();
        for (int r = 0; r < regionen; r++)
        {
            string rid = $"region-r{r:D2}";
            files[$"regionen/r{r:D2}/region.json"] = "{ \"format\": 1, \"art\": \"regionen\", \"eintraege\": [{ \"id\": \"" + rid + "\", \"name\": \"R\", \"stichjahr\": 1250, " + Belegt + ", \"ausdehnung\": { \"suedwest\": { \"breite\": 45.0, \"laenge\": 5.0 }, \"nordost\": { \"breite\": 55.0, \"laenge\": 15.0 } } }] }";
            var o = new StringBuilder(); var p = new StringBuilder(); var c = new StringBuilder(); var h = new StringBuilder();
            for (int i = 0; i < orteJe; i++)
            {
                if (i > 0) o.Append(',');
                string nb = i > 0 ? $", \"nachbarorte\": [\"ort-r{r:D2}-{i - 1:D5}\"]" : "";
                o.Append($"{{ \"id\": \"ort-r{r:D2}-{i:D5}\", \"name\": \"Ort {i}\", \"region\": \"{rid}\", \"typ\": \"dorf\", {Belegt}, \"lage\": {{ \"koordinaten\": {{ \"breite\": {45 + i % 9}.{i:D6}, \"laenge\": {5 + i % 9}.{i:D6} }} }}, \"siedlung\": {{ \"zustand\": \"bewohnt\" }}, \"einwohner\": {{ \"min\": 50, \"max\": 100, \"quelle\": \"ergaenzt\", \"anmerkung\": \"x\" }}{nb} }}");
            }
            for (int i = 0; i < personenJe; i++)
            {
                if (i > 0) p.Append(',');
                string vater = i >= 2 ? $", \"vater\": \"person-r{r:D2}-{i / 2 - (i / 2 == i ? 1 : 0):D5}\"" : "";
                p.Append($"{{ \"id\": \"person-r{r:D2}-{i:D5}\", \"vorname\": \"P{i}\", \"geschlecht\": \"m\", \"geboren\": {1000 + i % 500}{(i >= 2 ? "" : "")}, {Ergaenzt} }}");
                _ = vater;
            }
            for (int i = 0; i < rechteJe; i++)
            {
                if (i > 0) c.Append(',');
                c.Append($"{{ \"id\": \"recht-r{r:D2}-{i:D5}\", \"art\": \"zehnt\", \"ort\": \"ort-r{r:D2}-{i % orteJe:D5}\", \"inhaber\": \"person-r{r:D2}-{i:D5}\", \"form\": \"eigen\", \"anteil\": {(i < orteJe ? 900 : 1)}, {Belegt} }}");
                if (i >= orteJe) { /* Summe je Ort würde 1000 überschreiten: Anteile oben bewusst klein halten */ }
            }
            files[$"regionen/r{r:D2}/orte.json"] = "{ \"format\": 1, \"art\": \"orte\", \"eintraege\": [" + o + "] }";
            files[$"regionen/r{r:D2}/personen.json"] = "{ \"format\": 1, \"art\": \"personen\", \"eintraege\": [" + p + "] }";
            files[$"regionen/r{r:D2}/rechte.json"] = "{ \"format\": 1, \"art\": \"rechte\", \"eintraege\": [" + c + "] }";
        }
        long bytes = files.Values.Sum(s => (long)s.Length);
        var src = new InMemoryDataSource(files);
        ContentLoader.Load(src);   // Aufwärmen
        var sw = Stopwatch.StartNew();
        var res = ContentLoader.Load(src);
        sw.Stop();
        int orte = regionen * orteJe, personen = regionen * personenJe, rechte = regionen * rechteJe;
        output.WriteLine($"Synthetisch: {orte} Orte, {personen} Personen, {rechte} Rechte, {bytes / 1024} KiB JSON; Ladezeit {sw.ElapsedMilliseconds} ms; Erfolg={res.Success}; Meldungen={res.Diagnostics.Count}");
        output.WriteLine(string.Join("\n", res.Diagnostics.Take(5)));
        Assert.InRange(sw.ElapsedMilliseconds, 0, 10_000);
    }
}
