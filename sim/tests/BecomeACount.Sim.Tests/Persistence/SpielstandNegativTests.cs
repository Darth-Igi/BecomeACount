using System.Text;
using System.Text.Json.Nodes;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Persistence;
using BecomeACount.Sim.Tests.Data;
using static BecomeACount.Sim.Tests.Persistence.SaveTestSupport;

namespace BecomeACount.Sim.Tests.Persistence;

/// <summary>T13: Je L-Code (ADR 0006, Abschnitt 7) mindestens ein Negativtest; kein Teilladen.</summary>
public class SpielstandNegativTests
{
    private static void Lehnt(string code, SaveLoadResult r)
    {
        Assert.False(r.Success);
        Assert.Null(r.Simulation);
        var d = Assert.Single(r.Diagnostics);
        Assert.Equal(code, d.Code);
        Assert.False(string.IsNullOrWhiteSpace(d.Message));
    }

    private static Simulation Proto()
    {
        var sim = Simulation.CreatePrototype(1);
        sim.StepDays(10);
        sim.Enqueue(new VerkaufeGetreide(400, 0, 1, 10, 6));
        return sim;
    }

    private static string ProtoJson() => Json(Proto());

    // ---- L001
    [Fact]
    public void L001_AbgeschnittenesGzip()
    {
        byte[] gz = Save(Proto(), compress: true);
        Lehnt("L001", Load(gz[..(gz.Length / 2)]));
        Lehnt("L001", Load(gz[..10]));
    }

    [Fact]
    public void L001_AbgeschnittenesJson_KeinJson_Leer()
    {
        string json = ProtoJson();
        Lehnt("L001", Load(json[..(json.Length / 2)]));
        Lehnt("L001", Load("das ist kein Spielstand"));
        Lehnt("L001", Load(Array.Empty<byte>()));
    }

    // ---- L002
    [Fact]
    public void L002_FremdesFormat_OderKeinObjekt()
    {
        Lehnt("L002", Load(Edit(ProtoJson(), "becomeacount-spielstand", "anderes-format")));
        Lehnt("L002", Load("{\"version\":1}"));
        Lehnt("L002", Load("[1,2,3]"));
    }

    // ---- L003
    [Fact]
    public void L003_HoehereVersion()
    {
        var r = Load(Edit(ProtoJson(), "\"version\":1", "\"version\":2"));
        Lehnt("L003", r);
    }

    // ---- L004
    [Fact]
    public void L004_MigrationFehlgeschlagen_OderFehlt()
    {
        byte[] bytes = Save(Proto());
        using (var ms = new MemoryStream(bytes))
            Lehnt("L004", SaveFormat.Read(ms, null, 2, new Func<JsonObject, JsonObject>[] { _ => throw new InvalidOperationException("kaputt") }));
        using (var ms = new MemoryStream(bytes))
            Lehnt("L004", SaveFormat.Read(ms, null, 2, Array.Empty<Func<JsonObject, JsonObject>>()));
    }

    [Fact]
    public void Migration_IdentischeKette_LaedtMitNeuerVersion()
    {
        var sim = Proto();
        byte[] bytes = Save(sim);
        int aufgerufen = 0;
        using var ms = new MemoryStream(bytes);
        var r = SaveFormat.Read(ms, null, 2, new Func<JsonObject, JsonObject>[] { n => { aufgerufen++; return n; } });
        Assert.True(r.Success, string.Join("\n", r.Diagnostics));
        Assert.Equal(1, aufgerufen);
        Assert.Equal(sim.State.ComputeHash(), r.Simulation!.State.ComputeHash());
        Assert.Equal(2, r.Header!.Version);
    }

    // ---- L010
    [Fact]
    public void L010_PflichtfeldFehlt_UnbekanntesFeld_FalscherTyp_HexUngueltig()
    {
        string json = ProtoJson();
        Lehnt("L010", Load(Edit(json, "\"pfennig\":240,", "")));
        Lehnt("L010", Load(Edit(json, "\"fristEndeTick\":0", "\"fristEndeTick\":0,\"extra\":1")));
        Lehnt("L010", Load(Edit(json, "\"pfennig\":240", "\"pfennig\":\"viel\"")));
        Lehnt("L010", Load(Edit(json, "\"pfennig\":240", "\"pfennig\":240.5")));
        Lehnt("L010", Load(EditRegex(json, "\"zufall\":\"[0-9A-F]{16}\"", "\"zufall\":\"XYZ\"")));
    }

    [Fact]
    public void L010_UnbekannterEnumWert_UndUnbekanntesFeldImKopf()
    {
        string json = ProtoJson();
        Lehnt("L010", Load(Edit(json, "\"mahnstufe\":0", "\"mahnstufe\":9")));
        Lehnt("L010", Load(Edit(json, "\"frontend\":{", "\"frontend\":{\"neu\":1,")));
    }

    // ---- L020 / L021 / L022
    [Fact]
    public void L020_InhaltsformatVersionUngleich()
    {
        var r = Load(Edit(ProtoJson(), "\"formatVersion\":1", "\"formatVersion\":2"));
        Lehnt("L020", r);
        Assert.NotNull(r.Header);
    }

    [Fact]
    public void L021_ContentHashUngleich_MeldungNenntBeideHashes()
    {
        var cat = Cat();
        byte[] bytes = Save(Wetterau(cat));
        var anders = Cat(TestData.Valid().Mut(TestData.Orte, "50.451234", "50.451299"));
        var r = Load(bytes, anders);
        Lehnt("L021", r);
        Assert.Contains($"{cat.ContentHash:X16}", r.Diagnostics[0].Message);
        Assert.Contains($"{anders.ContentHash:X16}", r.Diagnostics[0].Message);
        Lehnt("L021", Load(bytes, null));   // Katalog fehlt
        Lehnt("L021", Load(ProtoJson(), cat));   // Prototyp-Stand ohne Inhalte, Katalog geladen
    }

    [Fact]
    public void L022_GespeicherteRegionNichtImKatalog()
    {
        var cat = Cat();
        string json = Json(Wetterau(cat));
        Lehnt("L022", Load(Edit(json, "\"region-wetterau\"", "\"region-nirgendwo\""), cat));
    }

    // ---- L030
    [Fact]
    public void L030_UnbekannterBefehlstyp()
    {
        Lehnt("L030", Load(Edit(ProtoJson(), "verkaufe-getreide", "verkaufe-gold")));
    }

    // ---- L031
    [Fact]
    public void L031_VerweisAufUnbekanntesObjekt_UndSchluesselPasstNichtZumKatalog()
    {
        var cat = Cat();
        string json = Json(Wetterau(cat));
        Lehnt("L031", Load(EditRegex(json, "\"mutter\":[1-9]", "\"mutter\":999"), cat));
        Lehnt("L031", Load(Edit(json, "\"person-ulrich-1\"", "\"person-xyz\""), cat));
        Lehnt("L031", Load(Edit(Json(Proto()), "\"haushalt\":1", "\"haushalt\":7")));
    }

    // ---- L040
    [Fact]
    public void L040_DatumPasstNichtZuTick()
    {
        Lehnt("L040", Load(Edit(ProtoJson(), "\"datum\":{\"jahr\":1250,\"tagImJahr\":11}", "\"datum\":{\"jahr\":1250,\"tagImJahr\":12}")));
    }

    [Fact]
    public void L040_KopfTickUndKopfDatumWeichenVomZustandAb()
    {
        string json = ProtoJson();
        Lehnt("L040", Load(EditRegex(json, "\"kopf\":\\{(.*?)\"tick\":\\d+", "\"kopf\":{$1\"tick\":1")));
        Lehnt("L040", Load(EditRegex(json, "\"jahr\":1250,\"tagImJahr\":(\\d+),\"zustandHash\"", "\"jahr\":1251,\"tagImJahr\":$1,\"zustandHash\"")));
        Lehnt("L040", Load(EditRegex(json, "\"jahr\":1250,\"tagImJahr\":\\d+,\"zustandHash\"", "\"jahr\":1250,\"tagImJahr\":99,\"zustandHash\"")));
    }

    [Fact]
    public void L040_ContentHashImZustandWeichtVomKopfAb()
    {
        Lehnt("L040", Load(EditRegex(ProtoJson(), "\"partie\":\\{(.*?)\"contentHash\":\"[0-9A-F]+\"", "\"partie\":{$1\"contentHash\":\"0000000000000005\"")));
    }

    [Fact]
    public void L040_ListeNichtNachIdSortiert()
    {
        var sim = Simulation.CreatePrototype(1);
        sim.State.Households.Add(new BecomeACount.Sim.World.Household { Id = 2, Name = "Zweiter" });
        Lehnt("L040", Load(Edit(Json(sim), "\"id\":1,\"name\"", "\"id\":3,\"name\"")));
    }

    [Fact]
    public void L040_ZaehlerKleinerAlsHoechsteId_UndBefehlszaehler()
    {
        var cat = Cat();
        string json = Json(Wetterau(cat));
        Lehnt("L040", Load(EditRegex(json, "\"naechstePersonId\":\\d+", "\"naechstePersonId\":2"), cat));
        Lehnt("L040", Load(EditRegex(json, "\"naechsteBefehlsnummer\":\\d+", "\"naechsteBefehlsnummer\":1"), cat));
    }

    [Fact]
    public void L040_BefehlInDerVergangenheit_UndUnsortierteWarteschlange()
    {
        string json = ProtoJson();   // Tick 10, Befehl bei 400
        Lehnt("L040", Load(Edit(json, "\"tick\":400", "\"tick\":5")));
        var sim = Proto();
        sim.Enqueue(new VerkaufeGetreide(500, 0, 1, 1, 1));
        Lehnt("L040", Load(Edit(Json(sim), "\"tick\":500", "\"tick\":300")));
    }

    // ---- L050
    [Fact]
    public void L050_VonHandGeaenderterWert()
    {
        var r = Load(Edit(ProtoJson(), "\"pfennig\":240", "\"pfennig\":241"));
        Lehnt("L050", r);
        Assert.NotNull(r.Header);
    }

    [Fact]
    public void L050_GeaenderterZufallszustand()
    {
        Lehnt("L050", Load(EditRegex(ProtoJson(), "\"zufall\":\"[0-9A-F]{15}[0-9A-E]\"", "\"zufall\":\"0000000000000002\"")));
    }

    [Fact]
    public void Intakt_LaedtOhneMeldung()
    {
        var r = Load(ProtoJson());
        Assert.True(r.Success);
        Assert.Empty(r.Diagnostics);
        Assert.NotNull(r.Header);
    }

    [Fact]
    public void ReadHeader_Fehler_SindSaveExceptions()
    {
        Assert.Equal("L001", Assert.Throws<SaveException>(() => SaveFormat.ReadHeader(new MemoryStream(Encoding.UTF8.GetBytes("kein json")))).Code);
        Assert.Equal("L002", Assert.Throws<SaveException>(() => SaveFormat.ReadHeader(new MemoryStream(Encoding.UTF8.GetBytes("{\"format\":\"x\"}")))).Code);
        Assert.Equal("L003", Assert.Throws<SaveException>(() => SaveFormat.ReadHeader(new MemoryStream(
            Encoding.UTF8.GetBytes(Edit(ProtoJson(), "\"version\":1", "\"version\":9"))))).Code);
    }
}
