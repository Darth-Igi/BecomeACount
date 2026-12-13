using BecomeACount.Sim.Data;
using BecomeACount.Sim.World;
using static BecomeACount.Sim.Tests.Data.TestData;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>T12: Startzustand aus Inhaltsdaten (S001 bis S005, Determinismus, echte Wetterau-Daten).</summary>
public class StartStateBuilderTests
{
    private static ContentCatalog Cat(Dictionary<string, string>? files = null) =>
        ContentLoader.LoadOrThrow(new InMemoryDataSource(files ?? Valid()));

    private static StartBuildResult Build(Dictionary<string, string>? files = null, ulong seed = 42, int jahr = 1250, string? heimat = "ort-trais") =>
        StartStateBuilder.Build(Cat(files), new StartOptions(seed, jahr, heimat));

    [Fact]
    public void GueltigeDaten_ErgebenZustandMitKatalogIds()
    {
        var r = Build();
        Assert.True(r.Success, string.Join("\n", r.Diagnostics));
        var s = r.State!;
        var c = Cat();
        Assert.Equal(c.Orte.Length, s.Orte.Count);
        Assert.Equal(c.Haeuser.Length, s.Haeuser.Count);
        Assert.Equal(c.Personen.Length, s.Personen.Count);
        Assert.Equal(c.Rechte.Length, s.Rechte.Count);
        for (int i = 0; i < s.Orte.Count; i++) Assert.Equal(i + 1, s.Orte[i].Id.Value);
        c.TryGetOrt("ort-trais", out var trais);
        Assert.Equal(trais, s.Heimatort);
        Assert.Equal(1250, s.Date.Year);
        Assert.Equal(c.ContentHash, s.ContentHash);
        Assert.Equal(c.Personen.Length + 1, s.NextPersonId);
        Assert.Equal(c.Rechte.Length + 1, s.NextRechtId);
        Assert.Equal(c.Haeuser.Length + 1, s.NextHausId);
        Assert.Equal(c.Orte.Length + 1, s.NextOrtId);
    }

    [Fact]
    public void Zustandsobjekte_UebernehmenGrunddaten()
    {
        var s = Build().State!;
        var c = Cat();
        c.TryGetPerson("person-philipp", out var ph);
        var p = s.Personen[ph.Value - 1];
        Assert.Equal(1225, p.Geboren);
        Assert.Equal(0, p.Gestorben);   // Tod 1270 liegt nach dem Startjahr und kommt nicht in den Zustand
        Assert.Equal(Lebensstand.Lebt, p.Lebensstand);
        c.TryGetPerson("person-ulrich-1", out var ul);
        c.TryGetPerson("person-adelheid", out var ad);
        Assert.Equal(new[] { ad }, s.Personen[ul.Value - 1].Ehepartner);
        c.TryGetRecht("recht-zehnt-trais-b", out var pf);
        Assert.Equal(300 * StartWerte.PfennigJeMarkSilber, s.Rechte[pf.Value - 1].PfandsummePfennig);
        Assert.Equal(Besitzform.Pfand, s.Rechte[pf.Value - 1].Form);
        c.TryGetHaus("haus-muenzenberg", out var hm);
        Assert.Equal(ul, s.Haeuser[hm.Value - 1].Oberhaupt);
        Assert.Equal(Stand.Herr, s.Haeuser[hm.Value - 1].Stand);
    }

    [Fact]
    public void Spannen_LiegenInDerSpanneUndHaengenVomSeedAb()
    {
        var c = Cat();
        c.TryGetOrt("ort-trais", out var t);
        var werte = new HashSet<int>();
        for (ulong seed = 1; seed <= 20; seed++)
        {
            int e = StartStateBuilder.Build(c, new StartOptions(seed, 1250)).State!.Orte[t.Value - 1].Einwohner;
            Assert.InRange(e, 80, 140);
            werte.Add(e);
        }
        Assert.True(werte.Count > 1, "Andere Seeds müssen andere Spannenwerte ergeben.");
        // Ort ohne Spanne: 0
        c.TryGetOrt("ort-gambach", out var g);
        Assert.Equal(0, StartStateBuilder.Build(c, new StartOptions(1, 1250)).State!.Orte[g.Value - 1].Einwohner);
    }

    [Fact]
    public void Spannenwert_EinesOrtes_BleibtBeiNeuemOrtGleich()
    {
        var a = Build().State!;
        var mehr = Valid().Mut(Orte, "{ \"id\": \"ort-gambach\"",
            "{ \"id\": \"ort-aaa\", \"name\": \"Aaa\", \"region\": \"region-wetterau\", \"typ\": \"dorf\", " + Belegt +
            ", \"lage\": { \"koordinaten\": { \"breite\": 50.3, \"laenge\": 8.7 } }, \"siedlung\": { \"zustand\": \"bewohnt\" }, " +
            "\"einwohner\": { \"min\": 1, \"max\": 1000, \"quelle\": \"ergaenzt\", \"anmerkung\": \"x\" } },\n{ \"id\": \"ort-gambach\"");
        var b = Build(mehr).State!;
        int ta = Cat().TryGetOrt("ort-trais", out var i1) ? a.Orte[i1.Value - 1].Einwohner : -1;
        int tb = Cat(mehr).TryGetOrt("ort-trais", out var i2) ? b.Orte[i2.Value - 1].Einwohner : -2;
        Assert.Equal(ta, tb);
    }

    [Fact]
    public void GleicherSeedGleicheDaten_GleicherHash_AndereSeedsAndererHash()
    {
        ulong h1 = Build(seed: 7).State!.ComputeHash();
        ulong h2 = Build(seed: 7).State!.ComputeHash();
        Assert.Equal(h1, h2);
        Assert.NotEqual(h1, Build(seed: 8).State!.ComputeHash());
        Assert.NotEqual(h1, Build(seed: 7, heimat: null).State!.ComputeHash());
    }

    [Fact]
    public void Hash_ReagiertAufJedesNeueZustandsfeld()
    {
        ulong basis = Build().State!.ComputeHash();
        void Aendert(Action<SimState> f)
        {
            var s = Build().State!;
            f(s);
            Assert.NotEqual(basis, s.ComputeHash());
        }
        Aendert(s => s.Orte[0].Einwohner++);
        Aendert(s => s.Orte[0].Hufen++);
        Aendert(s => s.Orte[0].Zustand = SiedlungsZustand.Wuest);
        Aendert(s => s.Haeuser[0].Oberhaupt = new PersonId(3));
        Aendert(s => s.Haeuser[0].Stand = Stand.Graf);
        Aendert(s => s.Personen[0].Gestorben = 1260);
        Aendert(s => s.Personen[0].Lebensstand = Lebensstand.Tot);
        Aendert(s => s.Personen[0].Residenz = new OrtId(1));
        Aendert(s => s.Personen[0].Ehepartner.Add(new PersonId(2)));
        Aendert(s => s.Rechte[0].AnteilPromille--);
        Aendert(s => s.Rechte[0].Aktiv = !s.Rechte[0].Aktiv);
        Aendert(s => s.Rechte[0].PfandsummePfennig++);
        Aendert(s => s.Rechte[0].Inhaber = new Rechtstraeger(RechtstraegerArt.Person, 1));
        Aendert(s => s.NextPersonId++);
        Aendert(s => s.NextRechtId++);
        Aendert(s => s.NextHausId++);
        Aendert(s => s.NextOrtId++);
        Aendert(s => s.Heimatort = new OrtId(1));
        Aendert(s => s.Personen.Add(new PersonState { Id = new PersonId(99) }));
    }

    [Fact]
    public void ReihenfolgeUnabhaengig_GleicherZustandsHash()
    {
        var files = Valid();
        var rev = files.Reverse().ToDictionary(kv => kv.Key, kv => kv.Value);
        var a = StartStateBuilder.Build(ContentLoader.LoadOrThrow(new InMemoryDataSource(files)), new StartOptions(5, 1250, "ort-trais"));
        var b = StartStateBuilder.Build(ContentLoader.LoadOrThrow(new InMemoryDataSource(rev)), new StartOptions(5, 1250, "ort-trais"));
        Assert.Equal(a.State!.ComputeHash(), b.State!.ComputeHash());
    }

    [Fact]
    public void Aufbau_VerbrauchtDenHauptZufallsstromNicht()
    {
        var s = Build(seed: 99).State!;
        Assert.Equal(new BecomeACount.Sim.Core.DeterministicRandom(99).State, s.Random.State);
    }

    [Fact]
    public void Startzustand_LaesstSichSimulieren_Deterministisch()
    {
        ulong Lauf()
        {
            var sim = new Simulation(Build(seed: 3).State!);
            sim.StepDays(365 * 5);
            return sim.State.ComputeHash();
        }
        Assert.Equal(Lauf(), Lauf());
    }

    // ---- Fehlercodes ----

    [Fact]
    public void S001_StartjahrPasstNichtZumStichjahr()
    {
        var r = Build(jahr: 1300);
        Assert.False(r.Success);
        Assert.Null(r.State);
        Assert.Contains(r.Diagnostics, d => d.Code == "S001" && d.Severity == DiagnosticSeverity.Fehler && d.EntryId == "region-wetterau");
    }

    [Fact]
    public void S002_OberhauptNochNichtGeboren()
    {
        var files = Valid().Mut(Haeuser, "\"oberhaupt\": \"person-ulrich-1\"", "\"oberhaupt\": \"person-philipp\"")
            .Mut(Personen, "\"geboren\": 1225", "\"geboren\": 1260");
        var r = Build(files);
        Assert.False(r.Success);
        Assert.Contains(r.Diagnostics, d => d.Code == "S002" && d.EntryId == "haus-muenzenberg" && d.Message.Contains("noch nicht geboren"));
    }

    [Fact]
    public void S002_OberhauptSchonTot()
    {
        var files = Valid().Mut(Personen, "\"geboren\": 1190,", "\"geboren\": 1190, \"gestorben\": 1240,");
        var r = Build(files);
        Assert.False(r.Success);
        Assert.Contains(r.Diagnostics, d => d.Code == "S002" && d.EntryId == "haus-muenzenberg" && d.Message.Contains("schon tot"));
    }

    [Fact]
    public void S003_InhaberOderHerrIstTot()
    {
        var files = Valid().Mut(Personen, "\"geboren\": 1190,", "\"geboren\": 1190, \"gestorben\": 1240,");
        var r = Build(files);
        Assert.Contains(r.Diagnostics, d => d.Code == "S003" && d.EntryId == "recht-vogtei-wetterau");

        // Herr tot: Zehnt-Pfand mit Herr Person
        var herr = Valid().Mut(Rechte, "\"form\": \"pfand\", \"herr\": \"haus-muenzenberg\"", "\"form\": \"pfand\", \"herr\": \"person-konrad\"")
            .Mut(Personen, "\"geboren\": 1200,", "\"geboren\": 1200, \"gestorben\": 1249,");
        var r2 = Build(herr);
        Assert.False(r2.Success);
        Assert.Contains(r2.Diagnostics, d => d.Code == "S003" && d.EntryId == "recht-zehnt-trais-b" && d.Message.StartsWith("Herr"));
    }

    [Fact]
    public void S003_InhaberOderHerrUngeboren()
    {
        // Inhaber des Vogtei-Rechts wird person-konrad (ohne Kinder); Geburt nach dem Startjahr.
        var files = Valid().Mut(Rechte, "\"inhaber\": \"person-ulrich-1\"", "\"inhaber\": \"person-konrad\"")
            .Mut(Personen, "\"geboren\": 1200,", "\"geboren\": 1260,");
        var r = Build(files);
        Assert.False(r.Success);
        Assert.Contains(r.Diagnostics, d => d.Code == "S003" && d.EntryId == "recht-vogtei-wetterau" && d.Message.Contains("noch nicht geboren"));

        var herr = Valid().Mut(Rechte, "\"form\": \"pfand\", \"herr\": \"haus-muenzenberg\"", "\"form\": \"pfand\", \"herr\": \"person-konrad\"")
            .Mut(Personen, "\"geboren\": 1200,", "\"geboren\": 1255,");
        var r2 = Build(herr);
        Assert.False(r2.Success);
        Assert.Contains(r2.Diagnostics, d => d.Code == "S003" && d.EntryId == "recht-zehnt-trais-b" && d.Message.StartsWith("Herr") && d.Message.Contains("noch nicht geboren"));
    }

    [Fact]
    public void S004_RechtMitSeitNachStartjahr_IstWarnungUndInaktiv()
    {
        var files = Valid().Mut(Rechte, "\"seit\": 1230", "\"seit\": 1260");
        var r = Build(files);
        Assert.True(r.Success);
        var w = Assert.Single(r.Diagnostics);
        Assert.Equal("S004", w.Code);
        Assert.Equal(DiagnosticSeverity.Warnung, w.Severity);
        Assert.Equal("recht-grundherrschaft-trais", w.EntryId);
        Cat(files).TryGetRecht("recht-grundherrschaft-trais", out var id);
        Assert.False(r.State!.Rechte[id.Value - 1].Aktiv);
        Cat(files).TryGetRecht("recht-zehnt-trais-a", out var id2);
        Assert.True(r.State.Rechte[id2.Value - 1].Aktiv);
    }

    [Fact]
    public void S005_HeimatortUnbekanntOderWuest()
    {
        var r = Build(heimat: "ort-nirgends");
        Assert.False(r.Success);
        Assert.Contains(r.Diagnostics, d => d.Code == "S005");

        var wuest = Valid().Mut(Orte, "\"zustand\": \"bewohnt\" }, \"pfarrei\"", "\"zustand\": \"wuest\" }, \"pfarrei\"");
        Assert.Contains(Build(wuest, heimat: "ort-gambach").Diagnostics, d => d.Code == "S005" && d.Message.Contains("wüst"));
    }

    [Fact]
    public void Meldungen_SindStabilSortiert()
    {
        var files = Valid().Mut(Personen, "\"geboren\": 1190,", "\"geboren\": 1190, \"gestorben\": 1240,");
        var codes = Build(files).Diagnostics.Select(d => d.Code + d.EntryId).ToList();
        Assert.Equal(codes.OrderBy(x => x, StringComparer.Ordinal).ToList(), codes);
    }

    [Fact]
    public void Pfennig_Umrechnung()
    {
        Assert.Equal(5, StartWerte.InPfennig(new Betrag(5, Geldeinheit.Pfennig)));
        Assert.Equal(2, StartWerte.InPfennig(new Betrag(5, Geldeinheit.Heller)));
        Assert.Equal(60, StartWerte.InPfennig(new Betrag(5, Geldeinheit.Schilling)));
        Assert.Equal(1200, StartWerte.InPfennig(new Betrag(5, Geldeinheit.Pfund)));
        Assert.Equal(800, StartWerte.InPfennig(new Betrag(5, Geldeinheit.MarkSilber)));
    }

    // ---- echte Daten ----

    private static ContentCatalog EchtKatalog()
    {
        string? dir = null;
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "data", "schema"))) { dir = Path.Combine(d.FullName, "data"); break; }
        Assert.NotNull(dir);
        return ContentLoader.LoadOrThrow(new FileSystemDataSource(dir!));
    }

    [Fact]
    public void EchteWetterauDaten_ErgebenGueltigenStartzustandMitTraisAlsHeimat()
    {
        var c = EchtKatalog();
        var r = StartStateBuilder.Build(c, new StartOptions(42, 1250, "ort-trais"));
        Assert.True(r.Success, string.Join("\n", r.Diagnostics));
        Assert.DoesNotContain(r.Diagnostics, d => d.Severity == DiagnosticSeverity.Fehler);
        var s = r.State!;
        Assert.True(c.TryGetOrt("ort-trais", out var trais));
        Assert.Equal(trais, s.Heimatort);
        Assert.Equal(SiedlungsZustand.Bewohnt, s.Orte[trais.Value - 1].Zustand);
        var span = c.Ort(trais).Einwohner;
        if (span is { } sp) Assert.InRange(s.Orte[trais.Value - 1].Einwohner, sp.Min, sp.Max);
        Assert.Equal(StartStateBuilder.Build(c, new StartOptions(42, 1250, "ort-trais")).State!.ComputeHash(), s.ComputeHash());
        Assert.NotEqual(s.ComputeHash(), StartStateBuilder.Build(c, new StartOptions(43, 1250, "ort-trais")).State!.ComputeHash());
        var sim = new Simulation(s);
        sim.StepDays(365);
        Assert.Equal(1251, sim.State.Date.Year);
    }
}
