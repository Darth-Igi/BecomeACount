using BecomeACount.Sim.Core;
using BecomeACount.Sim.Events;
using BecomeACount.Sim.World;
using Xunit;

namespace BecomeACount.Sim.Tests;

public class EventAndMahnTests
{
    /// <summary>Simuliert Jahre und sammelt alle Ereignisse mit dem Datum ihres Tages.</summary>
    private static List<SimEvent> Sammeln(Simulation sim, int days)
    {
        var all = new List<SimEvent>();
        for (int i = 0; i < days; i++)
        {
            sim.Step();
            all.AddRange(sim.LastEvents);
        }
        return all;
    }

    [Theory]
    [InlineData(SimEventType.TerminWalpurgis, 5, 1)]
    [InlineData(SimEventType.TerminMichaelis, 9, 29)]
    [InlineData(SimEventType.TerminMartini, 11, 11)]
    [InlineData(SimEventType.Neujahr, 1, 1)]
    [InlineData(SimEventType.ErnteEingefahren, 9, 29)]
    [InlineData(SimEventType.ZinsterminFaellig, 11, 11)]
    public void Ereignis_ErscheintGenauEinmalAmRichtigenTag(SimEventType type, int month, int day)
    {
        var events = Sammeln(Simulation.CreatePrototype(7), GameDate.DaysPerYear);
        var hits = events.Where(e => e.Type == type).ToList();
        Assert.Single(hits);
        Assert.Equal((month, day), hits[0].Date.ToMonthDay());
    }

    [Fact]
    public void Jahreszeiten_BeginnenAmErstenDesMonats()
    {
        var events = Sammeln(Simulation.CreatePrototype(7), GameDate.DaysPerYear);
        var s = events.Where(e => e.Type == SimEventType.JahreszeitBeginn).ToList();
        Assert.Equal(new[] { 3, 6, 9, 12 }, s.Select(e => e.Date.ToMonthDay().Month));
        Assert.Equal(new long[] { (long)Season.Fruehling, (long)Season.Sommer, (long)Season.Herbst, (long)Season.Winter },
            s.Select(e => e.Value));
    }

    [Fact]
    public void Ereignisse_HabenFortlaufendeIdsUndLeerenSichProTick()
    {
        var sim = Simulation.CreatePrototype(3);
        var all = Sammeln(sim, GameDate.DaysPerYear * 2);
        Assert.Equal(Enumerable.Range(1, all.Count).Select(i => (long)i), all.Select(e => e.Id));
        sim.Step();
        Assert.All(sim.LastEvents, e => Assert.Equal(sim.State.Tick - 1, e.Tick));
    }

    [Fact]
    public void Ereignisreihenfolge_KalenderVorHaushalten_HaushalteNachId()
    {
        var sim = Simulation.CreatePrototype(3);
        sim.State.Households.Add(new Household { Id = 0 + 2, Name = "B", Pfennig = 500, Morgen = 1, Koepfe = 1, ZinsPfennig = 10 });
        sim.State.Households.Insert(0, sim.State.Households[1]); // absichtlich unsortiert
        sim.State.Households.RemoveAt(2);
        while (sim.State.Date.DayOfYear != GameDate.Martini) sim.Step();
        sim.Step();
        var ev = sim.LastEvents;
        Assert.Equal(SimEventType.TerminMartini, ev[0].Type);
        var faellig = ev.Where(e => e.Type == SimEventType.ZinsterminFaellig).Select(e => e.HouseholdId);
        Assert.Equal(new[] { 1, 2 }, faellig);
    }

    // Haushalt ohne Geld: Zins zu Martini nicht bezahlbar.
    private static Simulation Arm()
    {
        var sim = Simulation.CreatePrototype(5);
        sim.State.Households[0].Pfennig = 0;
        return sim;
    }

    private static void BisMartini(Simulation sim)
    {
        while (sim.State.Date.DayOfYear <= GameDate.Martini) sim.Step();
    }

    [Fact]
    public void ZinsBezahlt_KeineMahnung()
    {
        var sim = Simulation.CreatePrototype(5);
        var ev = Sammeln(sim, GameDate.DaysPerYear);
        Assert.Contains(ev, e => e.Type == SimEventType.ZinsBezahlt);
        Assert.DoesNotContain(ev, e => e.Type == SimEventType.Mahnung);
        Assert.Equal(Mahnstufe.Keine, sim.State.Households[0].Mahnstufe);
    }

    [Fact]
    public void UnbezahlterZins_FuehrtAmTerminZurMahnung()
    {
        var sim = Arm();
        BisMartini(sim);
        var h = sim.State.Households[0];
        Assert.Equal(Mahnstufe.Mahnung, h.Mahnstufe);
        Assert.Equal(h.ZinsPfennig, h.SchuldPfennig);
        Assert.Contains(sim.LastEvents, e => e.Type == SimEventType.Mahnung);
    }

    [Fact]
    public void Mahnstufen_EskalierenNachFristen()
    {
        var sim = Arm();
        BisMartini(sim);
        var h = sim.State.Households[0];
        long zins = h.ZinsPfennig;

        var ev = Sammeln(sim, MahnWerte.MahnfristTage - 1);
        Assert.Equal(Mahnstufe.Mahnung, h.Mahnstufe);
        Assert.DoesNotContain(ev, e => e.Type == SimEventType.Busse);

        ev = Sammeln(sim, 1);
        Assert.Equal(Mahnstufe.Busse, h.Mahnstufe);
        Assert.Single(ev, e => e.Type == SimEventType.Busse);
        Assert.Equal(zins + zins * MahnWerte.BussePromille / 1000, h.SchuldPfennig);

        ev = Sammeln(sim, MahnWerte.BussefristTage - 1);
        Assert.Equal(Mahnstufe.Busse, h.Mahnstufe);
        ev = Sammeln(sim, 1);
        Assert.Equal(Mahnstufe.Klage, h.Mahnstufe);
        Assert.Single(ev, e => e.Type == SimEventType.Klage);

        // Danach keine weitere Eskalation.
        ev = Sammeln(sim, 100);
        Assert.DoesNotContain(ev, e => e.Type is SimEventType.Busse or SimEventType.Klage or SimEventType.Mahnung);
    }

    [Fact]
    public void Nachzahlung_BeendetMahnverfahren()
    {
        var sim = Arm();
        BisMartini(sim);
        var h = sim.State.Households[0];
        h.Pfennig = 1000;
        var ev = Sammeln(sim, 1);
        Assert.Single(ev, e => e.Type == SimEventType.ZinsNachgezahlt);
        Assert.Equal(Mahnstufe.Keine, h.Mahnstufe);
        Assert.Equal(0, h.SchuldPfennig);
        Assert.Equal(940, h.Pfennig);
    }

    [Fact]
    public void Mahnstufe_VerandertPruefsumme()
    {
        var a = Simulation.CreatePrototype(5);
        var b = Simulation.CreatePrototype(5);
        Assert.Equal(a.State.ComputeHash(), b.State.ComputeHash());
        b.State.Households[0].Mahnstufe = Mahnstufe.Busse;
        Assert.NotEqual(a.State.ComputeHash(), b.State.ComputeHash());
        b.State.Households[0].Mahnstufe = Mahnstufe.Keine;
        b.State.Households[0].SchuldPfennig = 1;
        Assert.NotEqual(a.State.ComputeHash(), b.State.ComputeHash());
        b.State.Households[0].SchuldPfennig = 0;
        b.State.Households[0].FristEndeTick = 1;
        Assert.NotEqual(a.State.ComputeHash(), b.State.ComputeHash());
    }

    [Fact]
    public void Mahnwesen_IstDeterministisch()
    {
        ulong Lauf(ulong seed)
        {
            var sim = Arm2(seed);
            sim.StepDays(GameDate.DaysPerYear * 10);
            return sim.State.ComputeHash();
        }
        Assert.Equal(Lauf(9), Lauf(9));
        Assert.NotEqual(Lauf(9), Lauf(10));
    }

    private static Simulation Arm2(ulong seed)
    {
        var sim = Simulation.CreatePrototype(seed);
        sim.State.Households[0].Pfennig = 0;
        return sim;
    }
}
