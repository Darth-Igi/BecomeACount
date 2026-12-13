using BecomeACount.Sim;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using Xunit;

namespace BecomeACount.Sim.Tests;

/// <summary>
/// Der wichtigste Test des Projekts: gleiche Eingaben müssen immer denselben Zustand
/// ergeben. Schlägt er fehl, ist der Multiplayer nicht mehr nachrüstbar.
/// </summary>
public class DeterminismTests
{
    private const int HundertJahre = 100 * GameDate.DaysPerYear;

    private static ulong RunAndHash(ulong seed, int days, bool withCommand = false)
    {
        var sim = Simulation.CreatePrototype(seed);
        if (withCommand)
            sim.Enqueue(new VerkaufeGetreide(ExecuteAtTick: 400, Sequence: 0, HouseholdId: 1, Scheffel: 10, PfennigJeScheffel: 6));
        sim.StepDays(days);
        return sim.State.ComputeHash();
    }

    [Fact]
    public void GleicherSeed_ErgibtNachHundertJahrenGleicheSumme()
    {
        Assert.Equal(RunAndHash(42, HundertJahre), RunAndHash(42, HundertJahre));
    }

    [Fact]
    public void AndererSeed_ErgibtAndereSumme()
    {
        Assert.NotEqual(RunAndHash(42, HundertJahre), RunAndHash(43, HundertJahre));
    }

    [Fact]
    public void GleicheBefehle_ErgebenGleicheSumme()
    {
        Assert.Equal(RunAndHash(7, 2000, withCommand: true), RunAndHash(7, 2000, withCommand: true));
        Assert.NotEqual(RunAndHash(7, 2000, withCommand: true), RunAndHash(7, 2000, withCommand: false));
    }

    [Fact]
    public void Zufallsgenerator_IstNachWiederherstellungIdentisch()
    {
        var a = new DeterministicRandom(99);
        for (int i = 0; i < 10; i++) a.NextULong();
        var b = DeterministicRandom.FromState(a.State);
        for (int i = 0; i < 100; i++) Assert.Equal(a.NextInt(0, 1000), b.NextInt(0, 1000));
    }

    [Fact]
    public void Zufallsgenerator_HatFesteReferenzfolge()
    {
        // Schützt gegen versehentliche Änderungen am Algorithmus (würde alle Spielstände brechen).
        var r = new DeterministicRandom(0);
        Assert.Equal(0xE220A8397B1DCDAFUL, r.NextULong());
    }
}
