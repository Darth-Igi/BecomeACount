using BecomeACount.Sim.World;

namespace BecomeACount.Sim.Commands;

/// <summary>
/// Spielerbefehl. Alles, was der Spieler (oder später ein Mitspieler) tut, läuft über
/// Befehle mit festem Ausführungs-Tick. Das ist die Grundlage für Lockstep-Multiplayer
/// und Wiederholungen (Replays).
/// </summary>
public interface ICommand
{
    /// <summary>Tick, in dem der Befehl ausgeführt wird.</summary>
    long ExecuteAtTick { get; }
    /// <summary>Stabile Sortierung bei mehreren Befehlen im selben Tick.</summary>
    int Sequence { get; }
    void Apply(SimState state);
}

/// <summary>Beispielbefehl: Getreide auf dem Markt verkaufen.</summary>
public sealed record VerkaufeGetreide(long ExecuteAtTick, int Sequence, int HouseholdId, long Scheffel, long PfennigJeScheffel) : ICommand
{
    public void Apply(SimState state)
    {
        var household = state.Households.First(h => h.Id == HouseholdId);
        long menge = Math.Min(Scheffel, household.GetreideScheffel);
        household.GetreideScheffel -= menge;
        household.Pfennig += menge * PfennigJeScheffel;
        state.Log.Add($"{state.Date}: {household.Name} verkauft {menge} Scheffel Getreide.");
    }
}
