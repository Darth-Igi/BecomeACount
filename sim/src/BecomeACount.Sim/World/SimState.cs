using BecomeACount.Sim.Core;
using BecomeACount.Sim.Events;

namespace BecomeACount.Sim.World;

/// <summary>
/// Platzhalter-Haushalt für den Prototyp. Alle Mengen sind Ganzzahlen:
/// Geld in Pfennig, Getreide in Scheffel, Land in Morgen.
/// </summary>
public sealed class Household
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public long Pfennig { get; set; }
    public long GetreideScheffel { get; set; }
    public int Morgen { get; set; }
    public int Koepfe { get; set; }
    /// <summary>Zins an den Herrn zu Martini, in Pfennig.</summary>
    public long ZinsPfennig { get; set; }
    public int UnbezahlteZinsen { get; set; }
    /// <summary>Aktuelle Mahnstufe des offenen Zinses.</summary>
    public Mahnstufe Mahnstufe { get; set; }
    /// <summary>Offene Schuld in Pfennig (Zins samt Bußen).</summary>
    public long SchuldPfennig { get; set; }
    /// <summary>Tick, an dem die aktuelle Frist endet; 0 wenn keine läuft.</summary>
    public long FristEndeTick { get; set; }

    public void AddToHash(StateHasher h) =>
        h.Add(Id).Add(Name).Add(Pfennig).Add(GetreideScheffel).Add(Morgen).Add(Koepfe).Add(ZinsPfennig).Add(UnbezahlteZinsen)
            .Add((long)Mahnstufe).Add(SchuldPfennig).Add(FristEndeTick);
}

/// <summary>Gesamter Simulationszustand. Muss vollständig serialisierbar und hashbar sein.</summary>
public sealed class SimState
{
    public required GameDate Date { get; set; }
    public required DeterministicRandom Random { get; init; }
    public long Tick { get; set; }
    /// <summary>Haushalte, immer nach Id sortiert halten.</summary>
    public List<Household> Households { get; } = new();
    public List<string> Log { get; } = new();
    /// <summary>Ereignisse des zuletzt simulierten Tages (wird zu Beginn jedes Schritts geleert).</summary>
    public List<SimEvent> Events { get; } = new();
    /// <summary>Nächste fortlaufende Ereignis-Id.</summary>
    public long NextEventId { get; set; } = 1;
    /// <summary>Prüfsumme des geladenen Inhaltskatalogs (0 = keine Inhaltsdaten); siehe ADR 0004.</summary>
    public ulong ContentHash { get; set; }

    /// <summary>Ereignis für den aktuellen Tag anlegen.</summary>
    public void Emit(SimEventType type, int householdId = 0, long value = 0) =>
        Events.Add(new SimEvent(NextEventId++, Tick, Date, type, householdId, value));

    public ulong ComputeHash()
    {
        var h = new StateHasher();
        h.Add(Tick).Add(Date.Year).Add(Date.DayOfYear).Add(Random.State).Add(NextEventId);
        if (ContentHash != 0) h.Add(ContentHash);   // nur mit geladenen Inhaltsdaten, damit ältere Referenzsummen gültig bleiben
        foreach (var household in Households.OrderBy(x => x.Id))
            household.AddToHash(h);
        return h.Value;
    }
}
