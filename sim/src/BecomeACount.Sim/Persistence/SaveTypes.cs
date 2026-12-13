using System.Collections.Immutable;

namespace BecomeACount.Sim.Persistence;

/// <summary>Angaben des Frontends zum Spielstand (Slotname, Speicherzeit, Spielzeit). Kein Spielzustand, nicht im Hash.</summary>
public sealed record SaveMetadata(string Slot, string SavedUtcIso8601, long PlaytimeSeconds);

/// <summary>Kopf eines Spielstands: genug für das Lademenü, ohne den Zustand zu lesen.</summary>
public sealed record SaveHeader(int Version, string KernVersion, long Tick, int Jahr, int TagImJahr,
    ulong ZustandHash, int ContentFormatVersion, ulong ContentHash, ImmutableArray<string> Regionen, SaveMetadata Frontend);

/// <summary>Meldung beim Laden: L-Code, Pfad im JSON, Text.</summary>
public sealed record SaveDiagnostic(string Code, string JsonPath, string Message);

/// <summary>Ergebnis des Ladens. Bei jedem Fehler ist <see cref="Simulation"/> null (keine Teilladung).</summary>
public sealed class SaveLoadResult
{
    /// <summary>Neues Ergebnis.</summary>
    public SaveLoadResult(Simulation? simulation, SaveHeader? header, IReadOnlyList<SaveDiagnostic> diagnostics)
    {
        Simulation = simulation;
        Header = header;
        Diagnostics = diagnostics;
    }

    /// <summary>Geladene Simulation; null bei jedem Fehler.</summary>
    public Simulation? Simulation { get; }
    /// <summary>Kopf, soweit er gelesen werden konnte.</summary>
    public SaveHeader? Header { get; }
    /// <summary>Meldungen (bei Erfolg leer).</summary>
    public IReadOnlyList<SaveDiagnostic> Diagnostics { get; }
    /// <summary>Wurde geladen?</summary>
    public bool Success => Simulation is not null;
}
