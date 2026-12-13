using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.World;

namespace BecomeACount.Sim;

/// <summary>
/// Einstiegspunkt der Simulation. Kennt keine Engine, keine Uhrzeit und keinen Zufall
/// außer <see cref="DeterministicRandom"/>. Das Godot-Frontend ruft <see cref="Step"/>
/// so oft auf, wie es die eingestellte Spielgeschwindigkeit verlangt.
/// </summary>
public sealed class Simulation
{
    private readonly List<ICommand> _pending = new();

    public SimState State { get; }

    public Simulation(SimState state) => State = state;

    /// <summary>Platzhalter-Startzustand für den Prototyp (Start 1250, ein Bauernhaushalt).</summary>
    public static Simulation CreatePrototype(ulong seed)
    {
        var state = new SimState
        {
            Date = GameDate.Start(1250),
            Random = new DeterministicRandom(seed),
        };
        state.Households.Add(new Household
        {
            Id = 1,
            Name = "Familia des Spielers",
            Pfennig = 240,
            GetreideScheffel = 40,
            Morgen = 30,
            Koepfe = 6,
            ZinsPfennig = 60,
        });
        return new Simulation(state);
    }

    public void Enqueue(ICommand command)
    {
        if (command.ExecuteAtTick < State.Tick)
            throw new InvalidOperationException("Befehl liegt in der Vergangenheit.");
        _pending.Add(command);
    }

    /// <summary>Einen Spieltag simulieren.</summary>
    public void Step()
    {
        foreach (var command in _pending
                     .Where(c => c.ExecuteAtTick == State.Tick)
                     .OrderBy(c => c.Sequence)
                     .ToList())
        {
            command.Apply(State);
            _pending.Remove(command);
        }

        foreach (var household in State.Households.OrderBy(h => h.Id))
        {
            Verbrauch(household);
            if (State.Date.DayOfYear == GameDate.Michaelis) Ernte(household);
            if (State.Date.DayOfYear == GameDate.Martini) Zinstermin(household);
        }

        State.Date = State.Date.NextDay();
        State.Tick++;
    }

    public void StepDays(int days)
    {
        for (int i = 0; i < days; i++) Step();
    }

    // Designwerte, keine Quellenwerte. Ausgearbeitet werden sie in docs/design/.
    private const int VerbrauchTageJeScheffelUndKopf = 30;

    private void Verbrauch(Household household)
    {
        // Pro Kopf ein Scheffel je 30 Tage, als ganzzahlige Rate.
        if (State.Tick % VerbrauchTageJeScheffelUndKopf == 0)
            household.GetreideScheffel = Math.Max(0, household.GetreideScheffel - household.Koepfe);
    }

    private void Ernte(Household household)
    {
        // Ertrag je Morgen in Scheffel: normal 2-4, bei Missernte (100 Promille = 10 %) 0-1.
        bool missernte = State.Random.ChancePromille(100);
        int jeMorgen = missernte ? State.Random.NextInt(0, 2) : State.Random.NextInt(2, 5);
        long ertrag = (long)household.Morgen * jeMorgen;
        household.GetreideScheffel += ertrag;
        State.Log.Add($"{State.Date}: Ernte {ertrag} Scheffel{(missernte ? " (Missernte)" : "")}.");
    }

    private void Zinstermin(Household household)
    {
        if (household.Pfennig >= household.ZinsPfennig)
        {
            household.Pfennig -= household.ZinsPfennig;
            State.Log.Add($"{State.Date}: Zins zu Martini bezahlt.");
        }
        else
        {
            household.UnbezahlteZinsen++;
            State.Log.Add($"{State.Date}: Zins nicht bezahlt (Mahnstufe {household.UnbezahlteZinsen}).");
        }
    }
}
