using System.Diagnostics;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using Xunit;
using Xunit.Abstractions;

namespace BecomeACount.Sim.Tests;

/// <summary>
/// Determinismus-Harness (T02): 150 Spieljahre mit festem Seed und fester Befehlsfolge.
/// Die Stoppuhr dient nur der Messung im Test, nie dem Spielzustand.
/// </summary>
public class LangzeitDeterminismTests
{
    private const int Jahre = 150;
    private const int Tage = Jahre * GameDate.DaysPerYear;
    private const ulong Seed = 42;

    private readonly ITestOutputHelper _out;

    public LangzeitDeterminismTests(ITestOutputHelper output) => _out = output;

    /// <summary>Feste Befehlsfolge: über die Laufzeit verteilt, auch mehrere im selben Tick.</summary>
    private static Simulation Aufbauen(ulong seed, bool mitBefehlen = true)
    {
        var sim = Simulation.CreatePrototype(seed);
        if (!mitBefehlen) return sim;
        for (int jahr = 1; jahr < Jahre; jahr += 7)
        {
            long tick = (long)jahr * GameDate.DaysPerYear + 100;
            // Absichtlich in umgekehrter Reihenfolge eingereiht: die Sequenz muss ordnen.
            sim.Enqueue(new VerkaufeGetreide(tick, 2, 1, 5, 7));
            sim.Enqueue(new VerkaufeGetreide(tick, 1, 1, 20, 6));
            sim.Enqueue(new VerkaufeGetreide(tick + 200, 0, 1, 15, 5));
        }
        return sim;
    }

    private static ulong Lauf(ulong seed, bool mitBefehlen = true)
    {
        var sim = Aufbauen(seed, mitBefehlen);
        sim.StepDays(Tage);
        return sim.State.ComputeHash();
    }

    [Fact]
    public void HundertfuenfzigJahre_ZweimalSimuliert_GleichePruefsumme()
    {
        var sw = Stopwatch.StartNew();
        ulong a = Lauf(Seed);
        long ersteMs = sw.ElapsedMilliseconds;
        ulong b = Lauf(Seed);
        sw.Stop();
        _out.WriteLine($"150 Jahre: erster Lauf {ersteMs} ms, beide Läufe {sw.ElapsedMilliseconds} ms, Prüfsumme {a:X16}");
        Assert.Equal(a, b);
    }

    [Fact]
    public void HundertfuenfzigJahre_BefehleUndSeedBeeinflussenDieSumme()
    {
        ulong basis = Lauf(Seed);
        Assert.NotEqual(basis, Lauf(Seed, mitBefehlen: false));
        Assert.NotEqual(basis, Lauf(Seed + 1));
    }

    [Fact]
    public void HundertfuenfzigJahre_BefehlswarteschlangeIstAmEndeLeer_UndTickStimmt()
    {
        var sim = Aufbauen(Seed);
        sim.StepDays(Tage);
        Assert.Equal(Tage, sim.State.Tick);
        // Ein weiterer Befehl in der Vergangenheit wird abgelehnt: die Befehle wurden verbraucht, nicht übersprungen.
        Assert.Throws<InvalidOperationException>(() => sim.Enqueue(new VerkaufeGetreide(0, 0, 1, 1, 1)));
    }

    [Fact]
    public void HundertfuenfzigJahre_Referenzpruefsumme_IstStabil()
    {
        // Goldener Wert: ändert sich nur durch bewusste Änderung der Spielregeln, Befehlsfolge oder des Hash-Verfahrens.
        Assert.Equal(ReferenzSeed42, Lauf(Seed));
    }

    /// <summary>
    /// Beweist, dass die einmalige Änderung der Referenzprüfsumme (ADR 0006) nur das Hash-Verfahren betrifft und nicht das
    /// Verhalten: Die alte, handgepflegte Feldliste (T02) über denselben Lauf ergibt weiter den alten Wert.
    /// </summary>
    [Fact]
    public void HundertfuenfzigJahre_AlteFeldliste_LiefertWeiterDieReferenzVorADR0006()
    {
        var sim = Aufbauen(Seed);
        sim.StepDays(Tage);
        var s = sim.State;
        var h = new StateHasher().Add(s.Tick).Add(s.Date.Year).Add(s.Date.DayOfYear).Add(s.Random.State).Add(s.NextEventId);
        foreach (var x in s.Households.OrderBy(x => x.Id))
            h.Add(x.Id).Add(x.Name).Add(x.Pfennig).Add(x.GetreideScheffel).Add(x.Morgen).Add(x.Koepfe).Add(x.ZinsPfennig).Add(x.UnbezahlteZinsen)
                .Add((long)x.Mahnstufe).Add(x.SchuldPfennig).Add(x.FristEndeTick);
        Assert.Equal(0x34883C0788EEC69DUL, h.Value);
    }

    /// <summary>
    /// Neue Referenz seit ADR 0006 / T13 (vorher 34883C0788EEC69D): Der Hash läuft jetzt über SimState.Write, also zusätzlich
    /// über Seed, Startjahr, Zähler, Listenlängen, Warteschlange und Chronik. Das Spielverhalten ist unverändert (Test oben).
    /// </summary>
    private const ulong ReferenzSeed42 = 0xAAEA04BA05274737UL;
}
