using BecomeACount.Sim;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Events;
using Xunit;

namespace BecomeACount.Sim.Tests;

public class CalendarTests
{
    [Fact]
    public void Martini_IstDer11November()
    {
        var date = new GameDate(1250, GameDate.Martini);
        Assert.Equal((11, 11), date.ToMonthDay());
        Assert.Equal(Season.Herbst, date.Season);
    }

    [Fact]
    public void Jahreswechsel_Funktioniert()
    {
        var last = new GameDate(1250, GameDate.DaysPerYear);
        Assert.Equal(new GameDate(1251, 1), last.NextDay());
        Assert.Equal(Season.Winter, last.Season);
    }

    [Fact]
    public void EinJahrSimulation_EndetAmNeujahr()
    {
        var sim = Simulation.CreatePrototype(1);
        var ereignisse = new List<SimEvent>();
        for (int i = 0; i < GameDate.DaysPerYear; i++)
        {
            sim.Step();
            ereignisse.AddRange(sim.LastEvents);
        }
        Assert.Equal(new GameDate(1251, 1), sim.State.Date);
        // Das Log ist nur Debug-Ausgabe (ADR 0006); geprüft werden die Ereignisse.
        Assert.Single(ereignisse, e => e.Type == SimEventType.ErnteEingefahren);
        Assert.Single(ereignisse, e => e.Type == SimEventType.ZinsterminFaellig);
        Assert.Single(ereignisse, e => e.Type == SimEventType.ZinsBezahlt);
    }

    [Fact]
    public void Log_IstBegrenzt_UndKeinTeilDesZustands()
    {
        var sim = Simulation.CreatePrototype(1);
        ulong vorher = sim.State.ComputeHash();
        for (int i = 0; i < SimState_LogMax() + 50; i++) sim.State.AddLog("x");
        Assert.Equal(SimState_LogMax(), sim.State.Log.Count);
        Assert.Equal(vorher, sim.State.ComputeHash());
    }

    private static int SimState_LogMax() => World.SimState.LogMaxZeilen;
}
