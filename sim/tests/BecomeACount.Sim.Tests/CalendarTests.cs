using BecomeACount.Sim;
using BecomeACount.Sim.Core;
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
        sim.StepDays(GameDate.DaysPerYear);
        Assert.Equal(new GameDate(1251, 1), sim.State.Date);
        Assert.Contains(sim.State.Log, line => line.Contains("Ernte"));
        Assert.Contains(sim.State.Log, line => line.Contains("Martini") || line.Contains("Zins"));
    }
}
