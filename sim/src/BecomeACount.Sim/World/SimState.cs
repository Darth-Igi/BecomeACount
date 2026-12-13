using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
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


    // ---- Zustand aus Inhaltsdaten (StartStateBuilder, ADR 0004); beim Prototyp-Start leer und nicht im Hash ----
    /// <summary>Seed der Partie (Partie-Einstellung, ADR 0006).</summary>
    public ulong Seed { get; set; }
    /// <summary>Startjahr der Partie.</summary>
    public int Startjahr { get; set; }
    /// <summary>Heimatort der Familia (0 = keiner).</summary>
    public OrtId Heimatort { get; set; }
    /// <summary>Orte, Index = Id - 1, nach Id sortiert.</summary>
    public List<OrtState> Orte { get; } = new();
    /// <summary>Häuser, Index = Id - 1.</summary>
    public List<HausState> Haeuser { get; } = new();
    /// <summary>Personen (lebend und tot), Index = Id - 1; geborene Personen werden angehängt.</summary>
    public List<PersonState> Personen { get; } = new();
    /// <summary>Rechte, Index = Id - 1; neue Rechte werden angehängt.</summary>
    public List<RechtState> Rechte { get; } = new();
    /// <summary>Nächste freie Orts-Id.</summary>
    public int NextOrtId { get; set; } = 1;
    /// <summary>Nächste freie Haus-Id.</summary>
    public int NextHausId { get; set; } = 1;
    /// <summary>Nächste freie Personen-Id (für Geburten).</summary>
    public int NextPersonId { get; set; } = 1;
    /// <summary>Nächste freie Rechts-Id.</summary>
    public int NextRechtId { get; set; } = 1;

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
        if (ContentHash != 0) AddContentStateToHash(h);   // Prototyp ohne Daten: Summe unverändert (T02-Referenz)
        return h.Value;
    }

    /// <summary>Zustand aus Inhaltsdaten: Partie, Zähler, dann je Typ Anzahl und Objekte nach Id (Listen sind sortiert).</summary>
    private void AddContentStateToHash(StateHasher h)
    {
        h.Add(Seed).Add(Startjahr).Add(Heimatort.Value).Add(NextOrtId).Add(NextHausId).Add(NextPersonId).Add(NextRechtId);
        h.Add(Orte.Count); foreach (var x in Orte.OrderBy(x => x.Id.Value)) x.AddToHash(h);
        h.Add(Haeuser.Count); foreach (var x in Haeuser.OrderBy(x => x.Id.Value)) x.AddToHash(h);
        h.Add(Personen.Count); foreach (var x in Personen.OrderBy(x => x.Id.Value)) x.AddToHash(h);
        h.Add(Rechte.Count); foreach (var x in Rechte.OrderBy(x => x.Id.Value)) x.AddToHash(h);
    }
}
