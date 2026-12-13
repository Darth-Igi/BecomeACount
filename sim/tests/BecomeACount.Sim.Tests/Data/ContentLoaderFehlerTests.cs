using BecomeACount.Sim.Data;
using static BecomeACount.Sim.Tests.Data.TestData;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>Mindestens ein Negativfall je Meldungscode aus ADR 0004, Abschnitt 6.</summary>
public class ContentLoaderFehlerTests
{
    private static List<DataDiagnostic> Diags(Dictionary<string, string> f) => Load(f).Diagnostics.ToList();

    private static DataDiagnostic Eine(Dictionary<string, string> f, string code)
    {
        var all = Diags(f);
        var treffer = all.Where(d => d.Code == code).ToList();
        Assert.True(treffer.Count > 0, $"Code {code} fehlt. Gefunden: " + string.Join(" | ", all));
        return treffer[0];
    }

    private static void KeinKatalog(Dictionary<string, string> f) => Assert.Null(Load(f).Catalog);

    [Fact]
    public void D001_KaputtesJson_MitZeileUndPosition()
    {
        var f = Valid(); f[Orte] = "{ \"format\": 1,\n \"art\": ";
        var d = Eine(f, "D001");
        Assert.Equal(Orte, d.File);
        Assert.Contains("Zeile", d.Message);
        KeinKatalog(f);
    }

    [Fact]
    public void D001_NachgestelltesKomma_WirdAbgelehnt()
    {
        var f = Valid(); f[Region] = f[Region].Replace("1250,", "1250,").Replace("] }", ",] }");
        Eine(f, "D001");
    }

    [Fact]
    public void D001_DateiNichtLesbar()
    {
        var src = new ThrowingSource();
        var r = ContentLoader.Load(src);
        Assert.Contains(r.Diagnostics, d => d.Code == "D001");
    }

    [Fact] public void D002_FormatFehlt() => Eine(Valid().Mut(Orte, "\"format\": 1, ", ""), "D002");
    [Fact] public void D002_FalscheFormatversion() => Eine(Valid().Mut(Orte, "\"format\": 1", "\"format\": 2"), "D002");
    [Fact] public void D003_ArtUnbekannt() => Eine(Valid().Mut(Orte, "\"art\": \"orte\"", "\"art\": \"burgen\""), "D003");
    [Fact] public void D003_ArtFehlt() => Eine(Valid().Mut(Orte, "\"art\": \"orte\", ", ""), "D003");
    [Fact] public void D003_EintraegeLeer() { var f = Valid(); f[Orte] = "{ \"format\": 1, \"art\": \"orte\", \"eintraege\": [] }"; Eine(f, "D003"); }
    [Fact] public void D003_EintraegeFehlen() { var f = Valid(); f[Orte] = "{ \"format\": 1, \"art\": \"orte\" }"; Eine(f, "D003"); }

    [Fact] public void ReservierteArten_WerdenIgnoriert()
    {
        var f = Valid(); f["regionen/wetterau/startpunkte.json"] = "{ \"format\": 1, \"art\": \"startpunkte\", \"eintraege\": [{}] }";
        Assert.True(Load(f).Success);
    }

    [Fact] public void D010_PflichtfeldFehlt() => Assert.Contains("name", Eine(Valid().Mut(Orte, "\"name\": \"Trais\", ", ""), "D010").Message);
    [Fact] public void D010_StandBeiGeschlecht() => Eine(Valid().Mut(Haeuser, "\"stand\": \"herr\", \"region\"", "\"region\""), "D010");
    [Fact] public void D010_HerrBeiLehen() => Eine(Valid().Mut(Rechte, "\"herr\": \"haus-reich\", \"oberrecht\"", "\"oberrecht\""), "D010");
    [Fact] public void D010_PfandsummeBeiPfand() => Eine(Valid().Mut(Rechte, ", \"pfandsumme\": { \"wert\": 300, \"einheit\": \"mark-silber\" }", ""), "D010");
    [Fact] public void D010_RechtOhneBezug() => Eine(Valid().Mut(Rechte, "\"region\": \"region-wetterau\", \"inhaber\": \"person-ulrich-1\"", "\"inhaber\": \"person-ulrich-1\""), "D010");
    [Fact] public void D010_GeborenFehlt() => Eine(Valid().Mut(Personen, "\"geboren\": 1200, ", ""), "D010");

    [Fact] public void D011_UnbekanntesFeld() => Eine(Valid().Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"dorf\", \"herr\": \"haus-reich\""), "D011");
    [Fact] public void D011_UnbekanntesFeldInVerschachteltem() => Eine(Valid().Mut(Orte, "\"zustand\": \"bewohnt\"", "\"zustand\": \"bewohnt\", \"wuest\": true"), "D011");
    [Fact] public void D011_UnbekanntesFeldInHuelle() => Eine(Valid().Mut(Orte, "\"format\": 1", "\"format\": 1, \"version\": 3"), "D011");

    [Fact] public void D012_UngueltigerAufzaehlungswert() => Eine(Valid().Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"burgstall\""), "D012");
    [Fact] public void D012_FalscherTyp() => Eine(Valid().Mut(Region, "\"stichjahr\": 1250", "\"stichjahr\": \"1250\""), "D012");
    [Fact] public void D012_KommazahlStattGanzzahl() => Eine(Valid().Mut(Region, "\"stichjahr\": 1250", "\"stichjahr\": 1250.5"), "D012");
    [Fact] public void D012_WertAusserhalbBereich() => Eine(Valid().Mut(Region, "\"stichjahr\": 1250", "\"stichjahr\": 1800"), "D012");
    [Fact] public void D012_AnteilNull() => Eine(Valid().Mut(Rechte, "\"anteil\": 500, \"pfandsumme\"", "\"anteil\": 0, \"pfandsumme\""), "D012");
    [Fact] public void D012_JahrAusserhalbBereich() => Eine(Valid().Mut(Personen, "\"geboren\": 1200", "\"geboren\": 300"), "D012");
    [Fact] public void D012_VerweisMitUngueltigemFormat() => Eine(Valid().Mut(Orte, "\"pfarrei\": \"ort-trais\"", "\"pfarrei\": \"Ort Trais\""), "D012");
    [Fact] public void D012_NachbarortDoppelt() => Eine(Valid().Mut(Orte, "\"nachbarorte\": [\"ort-gambach\"]", "\"nachbarorte\": [\"ort-gambach\", \"ort-gambach\"]"), "D012");
    [Fact] public void D012_NullWert() => Eine(Valid().Mut(Orte, "\"name\": \"Trais\"", "\"name\": null"), "D012");
    [Fact] public void D012_KoordinateAusserhalbGrenzen() => Eine(Valid().Mut(Orte, "\"breite\": 50.4,", "\"breite\": 70.4,"), "D012");

    [Fact] public void D013_IdMusterVerletzt() => Eine(Valid().Mut(Orte, "\"id\": \"ort-gambach\"", "\"id\": \"ort-Gambach\""), "D013");
    [Fact] public void D013_PraefixPasstNichtZurArt() => Eine(Valid().Mut(Orte, "\"id\": \"ort-gambach\"", "\"id\": \"haus-gambach\""), "D013");
    [Fact] public void D013_IdZuLang() => Eine(Valid().Mut(Orte, "\"id\": \"ort-gambach\"", "\"id\": \"ort-" + new string('a', 70) + "\""), "D012");

    [Fact] public void D014_SpanneMinGroesserMax() => Eine(Valid().Mut(Orte, "\"min\": 80, \"max\": 140", "\"min\": 150, \"max\": 140"), "D014");
    [Fact] public void D014_FruehestensNachWert() => Eine(Valid().Mut(Personen, "\"fruehestens\": 1190", "\"fruehestens\": 1199"), "D014");
    [Fact] public void D014_SpaetestensVorWert() => Eine(Valid().Mut(Personen, "\"spaetestens\": 1200", "\"spaetestens\": 1193"), "D014");

    [Fact] public void D015_KoordinateMitExponent() => Eine(Valid().Mut(Orte, "\"laenge\": 8.8144", "\"laenge\": 8.8144e0"), "D015");
    [Fact] public void D015_ZuvieleNachkommastellen() => Eine(Valid().Mut(Orte, "50.451234", "50.4512345"), "D015");
    [Fact] public void D015_AusserhalbDerRegion() => Eine(Valid().Mut(Orte, "\"breite\": 50.4, \"laenge\": 8.8", "\"breite\": 50.7, \"laenge\": 8.8"), "D015");

    [Fact]
    public void D016_DoppelterSchluessel()
    {
        var d = Eine(Valid().Mut(Orte, "\"typ\": \"dorf\"", "\"typ\": \"dorf\", \"typ\": \"burg\""), "D016");
        Assert.Contains("typ", d.Message);
        Assert.Equal("$.eintraege[0].typ", d.JsonPath);
    }

    [Fact] public void D017_HerrBeiEigen() => Eine(Valid().Mut(Rechte, "\"inhaber\": \"haus-reich\", \"form\": \"eigen\"", "\"inhaber\": \"haus-reich\", \"form\": \"eigen\", \"herr\": \"haus-muenzenberg\""), "D017");
    [Fact] public void D017_StandBeiNichtGeschlecht() => Eine(Valid().Mut(AllgemeinHaeuser, "\"typ\": \"reich\"", "\"typ\": \"reich\", \"stand\": \"fuerst\""), "D017");
    [Fact] public void D017_OrtUndRegionZugleich() => Eine(Valid().Mut(Rechte, "\"art\": \"vogtei\", \"region\": \"region-wetterau\"", "\"art\": \"vogtei\", \"region\": \"region-wetterau\", \"ort\": \"ort-trais\""), "D017");
    [Fact] public void D017_PfandsummeBeiNichtPfand() => Eine(Valid().Mut(Rechte, "\"form\": \"amt\"", "\"form\": \"amt\", \"pfandsumme\": { \"wert\": 1, \"einheit\": \"pfennig\" }"), "D017");

    [Fact] public void D020_QuelleFehlt() => Eine(Valid().Mut(Region, "\"quelle\":\"belegt\",", ""), "D020");
    [Fact] public void D020_QuelleUngueltig() => Eine(Valid().Mut(Region, "\"quelle\":\"belegt\"", "\"quelle\":\"vermutet\""), "D020");
    [Fact] public void D021_BelegtOhneNachweis() => Eine(Valid().Mut(Region, ",\"nachweis\":[{\"art\":\"regest\",\"titel\":\"Hessisches Urkundenbuch\",\"fundstelle\":\"Nr. 12\"}]", ""), "D021");
    [Fact] public void D021_BelegtMitLeeremNachweis() => Eine(Valid().Mut(Region, "\"nachweis\":[{\"art\":\"regest\",\"titel\":\"Hessisches Urkundenbuch\",\"fundstelle\":\"Nr. 12\"}]", "\"nachweis\":[]"), "D021");
    [Fact] public void D022_ErgaenztOhneAnmerkung() => Eine(Valid().Mut(Personen, "\"quelle\":\"ergaenzt\",\"anmerkung\":\"plausibel nach Nachbardörfern\"", "\"quelle\":\"ergaenzt\""), "D022");
    [Fact] public void D023_NurWikipedia() => Eine(Valid().Mut(Region, "\"art\":\"regest\"", "\"art\":\"wikipedia\""), "D023");
    [Fact]
    public void D023_WikipediaNebenAnderemNachweis_IstErlaubt()
    {
        var f = Valid().Mut(Region, "\"nachweis\":[{", "\"nachweis\":[{\"art\":\"wikipedia\",\"titel\":\"Wetterau\",\"url\":\"https://de.wikipedia.org/wiki/Wetterau\"},{");
        Assert.True(Load(f).Success);
    }

    [Fact]
    public void D030_DoppelteId_NenntBeideFundstellen()
    {
        var d = Eine(Valid().Mut(Orte, "\"id\": \"ort-gambach\"", "\"id\": \"ort-trais\""), "D030");
        Assert.Contains("ort-trais", d.Message);
        Assert.Contains(Orte, d.Message);
    }

    [Fact]
    public void D030_DoppelteIdUeberDateigrenzen()
    {
        var f = Valid();
        f["regionen/wetterau/orte2.json"] = "{ \"format\": 1, \"art\": \"orte\", \"eintraege\": [" +
            "{ \"id\": \"ort-trais\", \"name\": \"Trais 2\", \"region\": \"region-wetterau\", \"typ\": \"dorf\", " + Belegt +
            ", \"lage\": { \"koordinaten\": { \"breite\": 50.4, \"laenge\": 8.8 } }, \"siedlung\": { \"zustand\": \"bewohnt\" } }] }";
        var d = Eine(f, "D030");
        Assert.Equal("regionen/wetterau/orte2.json", d.File);
    }

    [Fact]
    public void D040_UnbekannteId_MitVorschlag()
    {
        var d = Eine(Valid().Mut(Rechte, "\"inhaber\": \"haus-muenzenberg\", \"form\": \"lehen\"", "\"inhaber\": \"haus-muenzenburg\", \"form\": \"lehen\""), "D040");
        Assert.Contains("haus-muenzenburg", d.Message);
        Assert.Contains("Meinten Sie \"haus-muenzenberg\"", d.Message);
    }

    [Fact] public void D040_OhneAehnlicheId_KeinVorschlag() => Assert.DoesNotContain("Meinten", Eine(Valid().Mut(Orte, "\"pfarrei\": \"ort-trais\"", "\"pfarrei\": \"ort-voellig-anders-xyz\""), "D040").Message);
    [Fact] public void D040_NachbarortUnbekannt() => Eine(Valid().Mut(Orte, "\"nachbarorte\": [\"ort-gambach\"]", "\"nachbarorte\": [\"ort-gambach\", \"ort-nirgends\"]"), "D040");
    [Fact] public void D041_FalscherTyp() => Eine(Valid().Mut(Orte, "\"region\": \"region-wetterau\", \"typ\"", "\"region\": \"haus-reich\", \"typ\""), "D041");
    [Fact] public void D041_PfarreiVerweistAufHaus() => Eine(Valid().Mut(Orte, "\"pfarrei\": \"ort-trais\"", "\"pfarrei\": \"haus-reich\""), "D041");
    [Fact] public void D041_ZielExistiertAberAndererTyp() => Eine(Valid().Mut(Personen, "\"vater\": \"person-ulrich-1\"", "\"vater\": \"haus-reich\""), "D041");

    [Fact] public void D042_NachbarortSelbst() => Eine(Valid().Mut(Orte, "\"nachbarorte\": [\"ort-gambach\"]", "\"nachbarorte\": [\"ort-trais\"]"), "D042");
    [Fact] public void D042_VaterSelbst() => Eine(Valid().Mut(Personen, "\"vater\": \"person-ulrich-1\"", "\"vater\": \"person-philipp\""), "D042");
    [Fact] public void D042_EheMitSichSelbst() => Eine(Valid().Mut(Personen, "\"partner\": \"person-adelheid\"", "\"partner\": \"person-ulrich-1\""), "D042");
    [Fact] public void D042_DienstherrSelbst() => Eine(Valid().Mut(Haeuser, "\"dienstherr\": \"haus-reich\", \"quelle\"", "\"dienstherr\": \"haus-falkenstein\", \"quelle\""), "D042");
    [Fact] public void D042_OberrechtSelbst() => Eine(Valid().Mut(Rechte, "\"oberrecht\": \"recht-grundherrschaft-trais-reich\"", "\"oberrecht\": \"recht-grundherrschaft-trais\""), "D042");

    [Fact]
    public void D043_AbstammungsZyklus_MeldetIdFolge()
    {
        // Ulrich wird zum Sohn seines Sohnes
        var f = Valid().Mut(Personen, "\"ehen\": [{ \"partner\": \"person-adelheid\" }],", "\"ehen\": [{ \"partner\": \"person-adelheid\" }], \"vater\": \"person-philipp\",");
        var all = Diags(f).Where(d => d.Code is "D043" or "D052").ToList();
        Assert.Contains(all, d => d.Code == "D043" && d.Message.Contains("person-philipp -> person-ulrich-1 -> person-philipp") || d.Message.Contains("person-ulrich-1 -> person-philipp -> person-ulrich-1"));
    }

    [Fact]
    public void D043_DienstherrKette()
    {
        var f = Valid().Mut(AllgemeinHaeuser, "\"typ\": \"reich\"", "\"typ\": \"reich\", \"dienstherr\": \"haus-muenzenberg\"");
        var d = Eine(f, "D043");
        Assert.Contains("haus-muenzenberg", d.Message);
        Assert.Contains("haus-reich", d.Message);
    }

    [Fact]
    public void D043_OberrechtKette()
    {
        var f = Valid().Mut(Rechte, "\"form\": \"eigen\", \"quelle\"", "\"form\": \"lehen\", \"herr\": \"haus-muenzenberg\", \"oberrecht\": \"recht-grundherrschaft-trais\", \"quelle\"");
        Eine(f, "D043");
    }

    [Fact] public void D050_OberhauptGehoertNichtZumHaus() => Eine(Valid().Mut(Haeuser, "\"oberhaupt\": \"person-ulrich-1\"", "\"oberhaupt\": \"person-konrad\""), "D050");
    [Fact] public void D051_VaterNichtMaennlich() => Eine(Valid().Mut(Personen, "\"vater\": \"person-ulrich-1\"", "\"vater\": \"person-adelheid\""), "D051");
    [Fact] public void D051_MutterNichtWeiblich() => Eine(Valid().Mut(Personen, "\"mutter\": \"person-adelheid\"", "\"mutter\": \"person-ulrich-1\""), "D051");
    [Fact] public void D052_GestorbenVorGeboren() => Eine(Valid().Mut(Personen, "\"gestorben\": 1270", "\"gestorben\": 1200"), "D052");
    [Fact] public void D052_ElternteilNachDemKindGeboren() => Eine(Valid().Mut(Personen, "\"geboren\": 1225", "\"geboren\": 1185"), "D052");

    [Fact]
    public void D053_AnteileUeberEintausend()
    {
        var d = Eine(Valid().Mut(Rechte, "\"anteil\": 500, \"pfandsumme\"", "\"anteil\": 600, \"pfandsumme\""), "D053");
        Assert.Contains("1100", d.Message);
    }

    [Fact]
    public void D053_AfterlehenKetteZaehltNichtDoppelt()
    {
        // grundherrschaft_trais und sein Oberrecht halten je 1000, Summe der Blattrechte bleibt 1000
        Assert.True(Load(Valid()).Success);
    }

    [Fact] public void D054_OberrechtAndereArt() => Eine(Valid().Mut(Rechte, "\"oberrecht\": \"recht-grundherrschaft-trais-reich\"", "\"oberrecht\": \"recht-zehnt-trais-a\""), "D054");
    [Fact] public void D054_InhaberDesOberrechtsIstNichtHerr() => Eine(Valid().Mut(Rechte, "\"herr\": \"haus-reich\", \"oberrecht\"", "\"herr\": \"haus-falkenstein\", \"oberrecht\""), "D054");
    [Fact] public void D055_StammsitzInAndererRegion()
    {
        var f = Valid();
        f["regionen/anders/region.json"] = Valid()[Region].Replace("region-wetterau", "region-anders").Replace("Wetterau", "Anders");
        f = f.Mut(Haeuser, "\"stand\": \"herr\", \"region\": \"region-wetterau\"", "\"stand\": \"herr\", \"region\": \"region-anders\"");
        Eine(f, "D055");
    }

    [Fact] public void W001_SpanneErgaenztOhneAnmerkung() => Warnung(Valid().Mut(Orte, ", \"anmerkung\": \"Schätzung\" }", " }"), "W001");
    [Fact] public void W002_NachweisOhneUrlUndFundstelle() => Warnung(Valid().Mut(Region, ",\"fundstelle\":\"Nr. 12\"", ""), "W002");
    [Fact] public void W003_OrtOhneNachbarn() => Warnung(Valid().Mut(Orte, "\"nachbarorte\": [\"ort-gambach\"]", "\"nachbarorte\": []").Mut(Orte, "\"pfarrei\": \"ort-trais\"", "\"pfarrei\": \"ort-trais\""), "W003");
    [Fact] public void W003_GeschlechtOhnePersonen() => Warnung(Valid().Mut(Personen, "\"haus\": \"haus-falkenstein\", ", ""), "W003");
    [Fact] public void W004_Anachronismus() => Warnung(Valid().Mut(Haeuser, "\"name\": \"Falkenstein\"", "\"name\": \"Reichsgraf Falkenstein\""), "W004");

    [Fact]
    public void WarnungenAlleinVerhindernKeinenKatalog_AusserMitWarningsAsErrors()
    {
        var f = Valid().Mut(Haeuser, "\"name\": \"Falkenstein\"", "\"name\": \"Reichsgraf Falkenstein\"");
        Assert.True(Load(f).Success);
        Assert.False(Load(f, new DataLoadOptions(WarningsAsErrors: true)).Success);
    }

    private static void Warnung(Dictionary<string, string> f, string code)
    {
        var r = Load(f);
        var d = r.Diagnostics.FirstOrDefault(x => x.Code == code);
        Assert.True(d is not null, $"{code} fehlt. Gefunden: " + string.Join(" | ", r.Diagnostics));
        Assert.Equal(DiagnosticSeverity.Warnung, d!.Severity);
        Assert.True(r.Success, string.Join(" | ", r.Diagnostics));
    }

    private sealed class ThrowingSource : IDataSource
    {
        public IReadOnlyList<string> ListFiles() => new[] { "a.json" };
        public ReadOnlyMemory<byte> ReadFile(string p) => throw new IOException("gesperrt");
    }
}
