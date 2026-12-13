using BecomeACount.Sim.World;

namespace BecomeACount.Sim.Commands;

/// <summary>
/// Spielerbefehl. Alles, was der Spieler (oder später ein Mitspieler) tut, läuft über
/// Befehle mit festem Ausführungs-Tick. Das ist die Grundlage für Lockstep-Multiplayer
/// und Wiederholungen (Replays). Befehle sind unveränderliche Records aus Ganzzahlen, Aufzählungen, Texten und Ids;
/// jeder Typ braucht einen Eintrag im <see cref="CommandCodec"/> (ADR 0006).
/// </summary>
public interface ICommand
{
    /// <summary>Tick, in dem der Befehl ausgeführt wird.</summary>
    long ExecuteAtTick { get; }
    /// <summary>Stabile Sortierung bei mehreren Befehlen im selben Tick.</summary>
    int Sequence { get; }
    /// <summary>Führt den Befehl auf dem Zustand aus.</summary>
    void Apply(SimState state);
}

/// <summary>Beispielbefehl: Getreide auf dem Markt verkaufen.</summary>
public sealed record VerkaufeGetreide(long ExecuteAtTick, int Sequence, int HouseholdId, long Scheffel, long PfennigJeScheffel) : ICommand
{
    /// <inheritdoc />
    public void Apply(SimState state)
    {
        var household = state.Households.First(h => h.Id == HouseholdId);
        long menge = Math.Min(Scheffel, household.GetreideScheffel);
        household.GetreideScheffel -= menge;
        household.Pfennig += menge * PfennigJeScheffel;
        state.AddLog($"{state.Date}: {household.Name} verkauft {menge} Scheffel Getreide.");
    }
}

/// <summary>
/// Eingereihter Befehl mit Einreihungsnummer. Die Warteschlange ist nach (Tick, Sequenz, Nummer) sortiert;
/// die Nummer macht „bei gleicher Sequenz gilt die Einreihungsreihenfolge“ ausdrücklich und übersteht Speichern/Laden.
/// </summary>
public sealed record QueuedCommand(long Serial, ICommand Command);
