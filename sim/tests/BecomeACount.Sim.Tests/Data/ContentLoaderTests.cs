using BecomeACount.Sim.Data;
using static BecomeACount.Sim.Tests.Data.TestData;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>Loader: gültige Daten, Ids, Symmetrie, Herrschaftsverhältnisse, Reihenfolge-Unabhängigkeit.</summary>
public class ContentLoaderTests
{
    [Fact]
    public void GueltigeDaten_LadenFehlerfreiUndOhneWarnungen()
    {
        var r = Load(Valid());
        Assert.True(r.Success, string.Join("\n", r.Diagnostics));
        Assert.Empty(r.Diagnostics.Select(d => d.ToString()));
        var c = r.Catalog!;
        Assert.Single(c.Regionen);
        Assert.Equal(2, c.Orte.Length);
        Assert.Equal(4, c.Haeuser.Length);
        Assert.Equal(4, c.Personen.Length);
        Assert.Equal(5, c.Rechte.Length);
    }

    [Fact]
    public void IntIds_SindNachSchluesselSortiertUndAbEinsNummeriert()
    {
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        Assert.Equal(new[] { "ort-gambach", "ort-trais" }, c.Orte.Select(o => o.Key));
        Assert.Equal(1, c.Orte[0].Id.Value);
        Assert.Equal(2, c.Orte[1].Id.Value);
        Assert.Equal(new[] { "haus-erzbistum-mainz", "haus-falkenstein", "haus-muenzenberg", "haus-reich" }, c.Haeuser.Select(h => h.Key));
        Assert.True(c.TryGetOrt("ort-trais", out var trais));
        Assert.Equal("Trais", c.Ort(trais).Name);
        Assert.False(c.TryGetOrt("ort-nirgends", out var none));
        Assert.Equal(0, none.Value);
    }

    [Fact]
    public void Koordinaten_WerdenOhneGleitkommaInMikrogradGewandelt()
    {
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        c.TryGetOrt("ort-trais", out var id);
        Assert.Equal(new GeoPunkt(50_451_234, 8_814_400), c.Ort(id).Lage);
    }

    [Fact]
    public void NegativeKoordinate_WirdKorrektGewandelt()
    {
        var files = Valid().Mut(Region, "\"laenge\": 8.5", "\"laenge\": -1.5");
        var c = Load(files).Catalog!;
        Assert.Equal(-1_500_000, c.Region(new RegionId(1)).Suedwest!.Value.LaengeMikrograd);
    }

    [Fact]
    public void Nachbarorte_WerdenSymmetrischErgaenztSortiertUndDedupliziert()
    {
        var files = Valid().Mut(Orte, "\"pfarrei\": \"ort-trais\"", "\"pfarrei\": \"ort-trais\", \"nachbarorte\": [\"ort-trais\"]");
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(files));
        c.TryGetOrt("ort-gambach", out var g); c.TryGetOrt("ort-trais", out var t);
        Assert.Equal(new[] { t }, c.Ort(g).Nachbarorte);
        Assert.Equal(new[] { g }, c.Ort(t).Nachbarorte);
    }

    [Fact]
    public void Ehen_WerdenSymmetrischErgaenzt()
    {
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        c.TryGetPerson("person-adelheid", out var a); c.TryGetPerson("person-ulrich-1", out var u);
        Assert.Equal(new[] { u }, c.Person(a).Ehepartner);
        Assert.Equal(new[] { a }, c.Person(u).Ehepartner);
    }

    [Fact]
    public void RechteAnOrt_ListetHerrschaftsverhaeltnisseNachIdSortiert()
    {
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        c.TryGetOrt("ort-trais", out var trais); c.TryGetOrt("ort-gambach", out var gambach);
        var keys = c.RechteAnOrt(trais).Select(id => c.Recht(id).Key).ToList();
        Assert.Equal(4, keys.Count);
        Assert.Equal(keys.OrderBy(k => k, StringComparer.Ordinal), keys);
        Assert.Empty(c.RechteAnOrt(gambach));
    }

    [Fact]
    public void Recht_Felder_WerdenUebernommen()
    {
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        c.TryGetRecht("recht-zehnt-trais-b", out var id);
        var r = c.Recht(id);
        Assert.Equal(RechtArt.Zehnt, r.Art);
        Assert.Equal(Besitzform.Pfand, r.Form);
        Assert.Equal(500, r.AnteilPromille);
        Assert.Equal(new Betrag(300, Geldeinheit.MarkSilber), r.Pfandsumme);
        Assert.Equal(RechtstraegerArt.Haus, r.Inhaber.Art);
        c.TryGetRecht("recht-grundherrschaft-trais", out var gid);
        Assert.Equal(1000, c.Recht(gid).AnteilPromille);
        Assert.NotNull(c.Recht(gid).Oberrecht);
    }

    [Fact]
    public void Jahresangabe_MitUnsicherheit_WirdUebernommen()
    {
        var c = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid()));
        c.TryGetPerson("person-adelheid", out var id);
        Assert.Equal(new Jahresangabe(1195, true, 1190, 1200), c.Person(id).Geboren);
    }

    [Fact]
    public void ReihenfolgeVonDateienUndEintraegen_AendertKatalogUndHashNicht()
    {
        var files = Valid();
        var reversedFiles = files.Reverse().ToDictionary(kv => kv.Key, kv => kv.Value);
        var a = ContentLoader.LoadOrThrow(new InMemoryDataSource(files));
        var b = ContentLoader.LoadOrThrow(new InMemoryDataSource(reversedFiles));
        Assert.Equal(a.ContentHash, b.ContentHash);

        // Einträge in den Rechten vertauschen: zwei Dateien mit je der Hälfte, anders aufgeteilt
        var split1 = new Dictionary<string, string>(files);
        var split2 = new Dictionary<string, string>(files);
        string rechte = files[Rechte];
        int cut = rechte.IndexOf("{ \"id\": \"recht-zehnt-trais-a\"", StringComparison.Ordinal);
        string head = rechte[..cut].TrimEnd().TrimEnd(',');
        string tail = rechte[cut..];
        string tailEntries = tail[..tail.LastIndexOf(']')];
        string headEntries = head[(head.IndexOf('[') + 1)..];
        string Env(string e) => "{ \"format\": 1, \"art\": \"rechte\", \"eintraege\": [" + e + "] }";
        split1.Remove(Rechte); split1["regionen/wetterau/rechte-1.json"] = Env(headEntries); split1["regionen/wetterau/rechte-2.json"] = Env(tailEntries);
        split2.Remove(Rechte); split2["regionen/wetterau/rechte-1.json"] = Env(tailEntries); split2["regionen/wetterau/rechte-2.json"] = Env(headEntries);
        var c1 = ContentLoader.LoadOrThrow(new InMemoryDataSource(split1));
        var c2 = ContentLoader.LoadOrThrow(new InMemoryDataSource(split2));
        Assert.Equal(a.ContentHash, c1.ContentHash);
        Assert.Equal(a.ContentHash, c2.ContentHash);
        Assert.Equal(c1.Rechte.Select(r => r.Key), c2.Rechte.Select(r => r.Key));
    }

    [Fact]
    public void ContentHash_IgnoriertAnzeigetexteUndHerkunft_ReagiertAufSpielwerte()
    {
        var basis = ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid())).ContentHash;
        var andereAnmerkung = Valid().Mut(Personen, "plausibel nach Nachbardörfern", "andere Begründung");
        Assert.Equal(basis, Load(andereAnmerkung).Catalog!.ContentHash);
        var andererNachweis = Valid().Mut(Orte, "Hessisches Urkundenbuch", "Anderes Werk");
        Assert.Equal(basis, Load(andererNachweis).Catalog!.ContentHash);
        var andereKoordinate = Valid().Mut(Orte, "50.451234", "50.451235");
        Assert.NotEqual(basis, Load(andereKoordinate).Catalog!.ContentHash);
        var andererAnteil = Valid().Mut(Rechte, "\"anteil\": 500, \"pfandsumme\"", "\"anteil\": 400, \"pfandsumme\"");
        Assert.NotEqual(basis, Load(andererAnteil).Catalog!.ContentHash);
    }

    [Fact]
    public void SchemaDateienUndAndereDateien_WerdenUebersprungen()
    {
        var files = Valid();
        files["schema/ort.schema.json"] = "kein json {{{";
        files["README.md"] = "Hinweis";
        Assert.True(Load(files).Success);
    }

    [Fact]
    public void ByteOrderMark_WirdToleriert()
    {
        var src = new BomSource(Valid());
        Assert.True(ContentLoader.Load(src).Success);
    }

    [Fact]
    public void LoadOrThrow_WirftMitMeldungen()
    {
        var files = Valid().Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"x\"");
        var ex = Assert.Throws<DataLoadException>(() => ContentLoader.LoadOrThrow(new InMemoryDataSource(files)));
        Assert.NotEmpty(ex.Diagnostics);
        Assert.Contains("Fehler", ex.Message);
    }

    [Fact]
    public void MehrereFehler_WerdenAlleGesammeltUndKatalogFehlt()
    {
        var files = Valid()
            .Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"burgstall\"")
            .Mut(Haeuser, "\"stand\": \"herr\", \"region\"", "\"stand\": \"kaiser\", \"region\"")
            .Mut(Rechte, "\"form\": \"amt\"", "\"form\": \"erbpacht\"");
        var r = Load(files);
        Assert.Null(r.Catalog);
        Assert.False(r.Success);
        Assert.True(r.Diagnostics.Count(d => d.Code == "D012") >= 3);
    }

    [Fact]
    public void MaxDiagnostics_BegrenztDieAusgabe()
    {
        var files = Valid().Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"x\"");
        Assert.Single(Load(files, new DataLoadOptions(MaxDiagnostics: 1)).Diagnostics);
    }

    [Fact]
    public void MeldungenSindNachDateiUndPfadSortiert()
    {
        var files = Valid()
            .Mut(Personen, "\"geschlecht\": \"w\"", "\"geschlecht\": \"x\"")
            .Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"x\"");
        var d = Load(files).Diagnostics;
        var sorted = d.OrderBy(x => x.File, StringComparer.Ordinal).ToList();
        Assert.Equal(sorted.Select(x => x.File), d.Select(x => x.File));
    }

    [Fact]
    public void Meldung_EnthaeltCodeDateiPfadUndId()
    {
        var files = Valid().Mut(Orte, "\"typ\": \"dorf\", \"quelle\"", "\"typ\": \"dorf\", \"quelle\": \"belegt\", \"x\": 1, \"quelle2\"");
        var d = Load(files).Diagnostics.First(x => x.Code == "D011");
        Assert.Equal(Orte, d.File);
        Assert.StartsWith("$.eintraege[0]", d.JsonPath);
        Assert.Equal("ort-trais", d.EntryId);
        Assert.Contains("[D011]", d.ToString());
    }

    private sealed class BomSource(Dictionary<string, string> files) : IDataSource
    {
        public IReadOnlyList<string> ListFiles() => files.Keys.ToList();
        public ReadOnlyMemory<byte> ReadFile(string p) =>
            new byte[] { 0xEF, 0xBB, 0xBF }.Concat(System.Text.Encoding.UTF8.GetBytes(files[p])).ToArray();
    }
}
