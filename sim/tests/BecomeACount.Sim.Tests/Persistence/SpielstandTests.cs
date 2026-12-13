using System.Diagnostics;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Persistence;
using BecomeACount.Sim.World;
using Xunit.Abstractions;
using static BecomeACount.Sim.Tests.Persistence.SaveTestSupport;

namespace BecomeACount.Sim.Tests.Persistence;

/// <summary>T13 (ADR 0006): Roundtrips, kanonische Bytes, Warteschlange, Schlüssel, Kopf.</summary>
public class SpielstandTests
{
    private const int Tage50 = 50 * GameDate.DaysPerYear;
    private readonly ITestOutputHelper _out;

    public SpielstandTests(ITestOutputHelper output) => _out = output;

    [Fact]
    public void T02_Roundtrip_50Jahre_Speichern_Laden_50Jahre_GleichePruefsummeWieOhneSpeichern()
    {
        var ohne = Harness(42);
        ohne.StepDays(2 * Tage50);

        var sim = Harness(42);
        sim.StepDays(Tage50);
        ulong vorher = sim.State.ComputeHash();
        Assert.NotEmpty(sim.State.PendingCommands);   // sonst prüft der Test die Warteschlange nicht
        int offen = sim.State.PendingCommands.Count;

        var geladen = RoundTrip(sim);
        Assert.Equal(vorher, geladen.State.ComputeHash());
        Assert.Equal(offen, geladen.State.PendingCommands.Count);
        geladen.StepDays(Tage50);

        Assert.Equal(ohne.State.ComputeHash(), geladen.State.ComputeHash());
    }

    [Fact]
    public void Mehrpunkt_Roundtrip_150Jahre_AnVielenStellen_GleicheEndpruefsumme()
    {
        // Haushalt, der den Zins nicht zahlen kann: Mahnfristen laufen über viele Tage.
        Simulation Neu()
        {
            var sim = Harness(7);
            sim.State.Households[0].ZinsPfennig = 5000;
            return sim;
        }
        const int tage = 150 * GameDate.DaysPerYear;
        var ohne = Neu();
        ohne.StepDays(tage);

        var sim = Neu();
        int gespeichert = 0;
        bool mahnfristGesehen = false, martini = false, michaelis = false, befehlTag = false;
        for (int t = 0; t < tage; t++)
        {
            int tag = sim.State.Date.DayOfYear;
            int jahr = sim.State.Date.Year;
            bool speichern =
                tag == 1 + (jahr * 37) % GameDate.DaysPerYear   // wechselnder Tag je Jahr
                || (jahr % 5 == 0 && (tag == GameDate.Martini || tag == GameDate.Michaelis))
                || sim.State.Households[0].FristEndeTick > 0   // mitten in einer Mahnfrist, an allen Tagen der Frist
                || (sim.State.PendingCommands.Count > 0 && sim.State.PendingCommands[0].Command.ExecuteAtTick == sim.State.Tick);   // im Tick eines fälligen Befehls, vor Step
            if (speichern)
            {
                mahnfristGesehen |= sim.State.Households[0].FristEndeTick > 0;
                martini |= tag == GameDate.Martini; michaelis |= tag == GameDate.Michaelis;
                befehlTag |= sim.State.PendingCommands.Count > 0 && sim.State.PendingCommands[0].Command.ExecuteAtTick == sim.State.Tick;
                ulong h = sim.State.ComputeHash();
                sim = RoundTrip(sim);
                Assert.Equal(h, sim.State.ComputeHash());
                gespeichert++;
            }
            sim.Step();
        }
        _out.WriteLine($"{gespeichert} Speicherpunkte");
        Assert.True(mahnfristGesehen && martini && michaelis && befehlTag, "Nicht alle gezielten Speicherpunkte kamen vor.");
        Assert.True(gespeichert > 150);
        Assert.Equal(ohne.State.ComputeHash(), sim.State.ComputeHash());
    }

    [Fact]
    public void KanonischeBytes_SpeichernLadenSpeichern_GleicheBytes()
    {
        foreach (var sim in new[] { Harness(1), Wetterau() })
        {
            sim.StepDays(3 * GameDate.DaysPerYear + 77);
            byte[] a = Save(sim);
            var geladen = LoadOrFail(a, sim.Catalog);
            Assert.Equal(a, Save(geladen));
            Assert.Equal(sim.State.ComputeHash(), geladen.State.ComputeHash());
        }
    }

    [Fact]
    public void Komprimiert_UndUnkomprimiert_LadenGleich_UndGzipWirdAnDenErstenBytesErkannt()
    {
        var sim = Wetterau();
        sim.StepDays(400);
        byte[] gz = Save(sim, compress: true), plain = Save(sim);
        Assert.Equal(new byte[] { 0x1F, 0x8B }, gz[..2]);
        Assert.NotEqual(0x1F, plain[0]);
        Assert.True(gz.Length < plain.Length);
        Assert.Equal(LoadOrFail(gz, sim.Catalog).State.ComputeHash(), LoadOrFail(plain, sim.Catalog).State.ComputeHash());
    }

    [Fact]
    public void Wetterau_Startzustand_Roundtrip_UndWeiterlaufGleich()
    {
        var cat = Cat();
        var ohne = Wetterau(cat);
        ohne.StepDays(20 * GameDate.DaysPerYear);

        var sim = Wetterau(cat);
        sim.StepDays(5 * GameDate.DaysPerYear + 3);
        var geladen = RoundTrip(sim, cat);
        Assert.Same(cat, geladen.Catalog);
        Assert.Equal(sim.State.ComputeHash(), geladen.State.ComputeHash());
        geladen.StepDays(15 * GameDate.DaysPerYear - 3);
        Assert.Equal(ohne.State.ComputeHash(), geladen.State.ComputeHash());
        Assert.NotEmpty(sim.State.Personen);
    }

    [Fact]
    public void EchteDaten_Startzustand_Roundtrip()
    {
        var dir = FindDataDir();
        Assert.NotNull(dir);
        var r = ContentLoader.Load(new FileSystemDataSource(dir!));
        Assert.True(r.Success, string.Join("\n", r.Diagnostics.Select(d => d.ToString())));
        var cat = r.Catalog!;
        var b = StartStateBuilder.Build(cat, new StartOptions(42, cat.Regionen[0].Stichjahr, null));
        Assert.True(b.Success, string.Join("\n", b.Diagnostics.Select(d => d.ToString())));
        var sim = new Simulation(b.State!, cat);
        sim.StepDays(GameDate.DaysPerYear);
        byte[] bytes = Save(sim);
        var geladen = LoadOrFail(bytes, cat);
        Assert.Equal(sim.State.ComputeHash(), geladen.State.ComputeHash());
        Assert.Equal(bytes, Save(geladen));
        _out.WriteLine($"Echte Daten: {sim.State.Personen.Count} Personen, {sim.State.Rechte.Count} Rechte, {bytes.Length} Bytes JSON");
    }

    [Fact]
    public void Warteschlange_SortiertNachTickSequenzNummer_UndUeberstehtSpeichern()
    {
        var sim = Simulation.CreatePrototype(1);
        sim.Enqueue(new VerkaufeGetreide(50, 5, 1, 1, 1));   // Nummer 1
        sim.Enqueue(new VerkaufeGetreide(10, 9, 1, 2, 1));   // Nummer 2
        sim.Enqueue(new VerkaufeGetreide(50, 5, 1, 3, 1));   // Nummer 3, gleicher Schlüssel wie Nummer 1
        sim.Enqueue(new VerkaufeGetreide(50, 2, 1, 4, 1));   // Nummer 4
        var q = sim.State.PendingCommands;
        Assert.Equal(new long[] { 2, 4, 1, 3 }, q.Select(x => x.Serial).ToArray());
        Assert.Equal(5, sim.State.NextCommandSerial);

        var geladen = RoundTrip(sim);
        Assert.Equal(q, geladen.State.PendingCommands);   // Records: Wertgleichheit
        geladen.Enqueue(new VerkaufeGetreide(50, 5, 1, 5, 1));
        Assert.Equal(5, geladen.State.PendingCommands.Last(x => x.Command.Sequence == 5).Serial);
    }

    [Fact]
    public void Warteschlange_GehtInDenHash()
    {
        var a = Simulation.CreatePrototype(1);
        var b = Simulation.CreatePrototype(1);
        Assert.Equal(a.State.ComputeHash(), b.State.ComputeHash());
        b.Enqueue(new VerkaufeGetreide(100, 0, 1, 1, 1));
        Assert.NotEqual(a.State.ComputeHash(), b.State.ComputeHash());
        a.Enqueue(new VerkaufeGetreide(100, 0, 1, 1, 2));
        Assert.NotEqual(a.State.ComputeHash(), b.State.ComputeHash());   // anderer Parameter
        var c = Simulation.CreatePrototype(1);
        c.Enqueue(new VerkaufeGetreide(100, 0, 1, 1, 1));
        Assert.Equal(b.State.ComputeHash(), c.State.ComputeHash());
    }

    [Fact]
    public void EventsUndLog_SindNichtImSpielstandUndNichtImHash()
    {
        var sim = Simulation.CreatePrototype(1);
        sim.StepDays(GameDate.Martini);   // der letzte Schritt war Martini: Ereignisse und Logzeilen liegen vor
        Assert.NotEmpty(sim.LastEvents);
        Assert.NotEmpty(sim.State.Log);
        ulong h = sim.State.ComputeHash();
        sim.State.Events.Clear();
        sim.State.AddLog("nur im Log");
        Assert.Equal(h, sim.State.ComputeHash());
        Assert.DoesNotContain("nur im Log", Json(sim));
        var geladen = RoundTrip(sim);
        Assert.Empty(geladen.LastEvents);
        Assert.Empty(geladen.State.Log);
        Assert.Equal(h, geladen.State.ComputeHash());
    }
    [Fact]
    public void ImSpielEntstandeneObjekte_BekommenErzeugungsnummerUndDauerhaftenSchluessel()
    {
        var cat = Cat();
        var sim = Wetterau(cat);
        var (pid, pe) = sim.State.ReservePerson();
        var (rid, re) = sim.State.ReserveRecht();
        Assert.Equal((cat.Personen.Length + 1, 1), (pid.Value, pe));
        sim.State.Personen.Add(new PersonState { Id = pid, Erzeugung = pe, Geschlecht = Geschlecht.Weiblich, Geboren = 1251, Vater = new PersonId(1) });
        sim.State.Rechte.Add(new RechtState { Id = rid, Erzeugung = re, Inhaber = new Rechtstraeger(RechtstraegerArt.Person, pid.Value), Form = Besitzform.Eigen, AnteilPromille = 1000, Aktiv = true });
        sim.State.Personen[^1].Ehepartner.Add(new PersonId(2));

        string json = Json(sim);
        Assert.Contains("\"person-*1\"", json);
        Assert.Contains("\"recht-*1\"", json);
        var geladen = RoundTrip(sim, cat);
        Assert.Equal(sim.State.ComputeHash(), geladen.State.ComputeHash());
        Assert.Equal(1, geladen.State.Personen[^1].Erzeugung);
        Assert.Equal(2, geladen.State.NextPersonErzeugung);

        // Der Schlüssel hängt nicht an der int-Id: neue Zählerstände vergeben weiter fortlaufend.
        var (_, e2) = geladen.State.ReservePerson();
        Assert.Equal(2, e2);
    }

    [Fact]
    public void KopfSteht_VorneUndLiestSichOhneZustand()
    {
        var cat = Cat();
        var sim = Wetterau(cat);
        sim.StepDays(123);
        string json = Json(sim);
        string nurKopf = json[..json.IndexOf("\"zustand\"", StringComparison.Ordinal)];
        Assert.StartsWith("{\"format\":\"becomeacount-spielstand\",\"version\":1,\"kopf\":", nurKopf);

        foreach (var bytes in new[] { Save(sim, compress: true), Save(sim), System.Text.Encoding.UTF8.GetBytes(nurKopf) })
        {
            using var ms = new MemoryStream(bytes);
            var h = SaveFormat.ReadHeader(ms);
            Assert.Equal(SaveFormat.Version, h.Version);
            Assert.Equal(123, h.Tick);
            Assert.Equal(1250, h.Jahr);
            Assert.Equal(124, h.TagImJahr);
            Assert.Equal(sim.State.ComputeHash(), h.ZustandHash);
            Assert.Equal(cat.ContentHash, h.ContentHash);
            Assert.Equal(ContentLoader.FormatVersion, h.ContentFormatVersion);
            Assert.Equal(new[] { "region-wetterau" }, h.Regionen.ToArray());
            Assert.Equal(Meta, h.Frontend);
            Assert.False(string.IsNullOrEmpty(h.KernVersion));
        }
    }

    [Fact]
    public void Speichern_WaehrendStep_WirdAbgelehnt()
    {
        var sim = Simulation.CreatePrototype(1);
        sim.State.PendingCommands.Add(new QueuedCommand(1, new SpeichereImStep(0, 0, sim)));
        sim.State.NextCommandSerial = 2;
        Assert.False(sim.IsStepping);
        Assert.Throws<InvalidOperationException>(() => sim.Step());   // Apply ruft SaveFormat.Write
        Assert.False(sim.IsStepping);
    }

    [Fact]
    public void NichtRegistrierterBefehl_WirdBeimEinreihenAbgelehnt()
    {
        var sim = Simulation.CreatePrototype(1);
        Assert.Throws<InvalidOperationException>(() => sim.Enqueue(new Fremd()));
        Assert.Empty(sim.State.PendingCommands);
    }

    [Fact]
    public void Leistung_SpaeterZustand_Schreiben_Lesen_Groesse()
    {
        var cat = Cat();
        var sim = Wetterau(cat);
        sim.StepDays(GameDate.DaysPerYear);
        var s = sim.State;
        for (int i = 0; i < 20_000; i++)
        {
            var (id, e) = s.ReservePerson();
            var p = new PersonState
            {
                Id = id, Erzeugung = e, Geschlecht = i % 2 == 0 ? Geschlecht.Maennlich : Geschlecht.Weiblich, Geboren = 1250 + i / 100,
                Lebensstand = i % 3 == 0 ? Lebensstand.Tot : Lebensstand.Lebt, Gestorben = i % 3 == 0 ? 1300 : 0,
                Haus = new HausId(1 + i % 2), Vater = new PersonId(1 + i % 4), Mutter = new PersonId(2), Residenz = new OrtId(1), Stellung = Stellung.Bauer,
            };
            p.Ehepartner.Add(new PersonId(1 + (i + 1) % 4));
            s.Personen.Add(p);
        }
        for (int i = 0; i < 3_000; i++)
        {
            var (id, e) = s.ReserveRecht();
            s.Rechte.Add(new RechtState { Id = id, Erzeugung = e, Inhaber = new Rechtstraeger(RechtstraegerArt.Person, 1 + i % 20_000), Herr = new Rechtstraeger(RechtstraegerArt.Haus, 1),
                Form = Besitzform.Lehen, AnteilPromille = 500, PfandsummePfennig = i, Aktiv = true });
        }
        for (int i = 0; i < 2_000; i++) s.Chronik.Add(new ChronikEintrag(i + 1, i, 1, i));

        // Aufwärmen (JIT), dann je dreimal messen und den besten Wert nehmen (nur Messung im Test, nie im Spielzustand).
        byte[] plain = Save(sim), gz = Save(sim, compress: true);
        LoadOrFail(gz, cat);
        long Beste(Action a)
        {
            long best = long.MaxValue;
            for (int i = 0; i < 3; i++) { var sw = Stopwatch.StartNew(); a(); best = Math.Min(best, sw.ElapsedMilliseconds); }
            return best;
        }
        long schreibenMs = Beste(() => Save(sim));
        long schreibenGzMs = Beste(() => Save(sim, compress: true));
        Simulation? geladen = null;
        long ladenMs = Beste(() => geladen = LoadOrFail(gz, cat));
        ulong h = 0;
        long hashMs = Beste(() => h = s.ComputeHash());

        _out.WriteLine($"{s.Personen.Count} Personen, {s.Rechte.Count} Rechte: JSON {plain.Length / 1024} KiB, gzip {gz.Length / 1024} KiB; " +
                       $"Schreiben roh {schreibenMs} ms, mit gzip {schreibenGzMs} ms, Laden (gzip) {ladenMs} ms, Hash {hashMs} ms");
        Assert.Equal(h, geladen!.State.ComputeHash());
        Assert.True(gz.Length < 2 * 1024 * 1024, "Budget ADR 0006: Datei unter 2 MB");
        // Budget (ADR 0006): Schreiben unter 50 ms, Laden unter 150 ms. Hier mit Debug-Build und parallelen Testläufen nur eine
        // grobe Obergrenze (dreifaches Budget), damit der Test nicht flackert. Gemessene Werte: docs/qa/T02.md.
        Assert.True(schreibenGzMs < 150, $"Schreiben {schreibenGzMs} ms");
        Assert.True(ladenMs < 450, $"Laden {ladenMs} ms");
    }

    private sealed record SpeichereImStep(long ExecuteAtTick, int Sequence, Simulation Sim) : ICommand
    {
        public void Apply(SimState state) => SaveFormat.Write(Sim, Meta, new MemoryStream());
    }

    private sealed record Fremd : ICommand
    {
        public long ExecuteAtTick => 0;
        public int Sequence => 0;
        public void Apply(SimState state) { }
    }
}
