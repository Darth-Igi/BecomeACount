using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;

namespace BecomeACount.Sim.World;

// Zustandsobjekte aus Inhaltsdaten (ADR 0004, Abschnitt 7). Jedes Objekt trägt dieselbe int-Id wie sein Eintrag im
// ContentCatalog (Index in der Liste = Id - 1). Statische Angaben (Name, Koordinaten, Rechtsart ...) stehen nur im
// Katalog; hier liegt, was sich im Spiel ändern kann. Die Feldlisten (AddToHash) wandern mit ADR 0006 / T13 nach
// Write(IStateWriter). Verweise sind Katalog-Ids; im Spiel entstehende Objekte bekommen Ids aus den Zählern in SimState.

/// <summary>Veränderlicher Zustand eines Ortes.</summary>
public sealed class OrtState
{
    /// <summary>Id wie im Katalog.</summary>
    public required OrtId Id { get; init; }
    /// <summary>Einwohnerzahl (Startwert aus der Spanne, vorläufig gleichverteilt gezogen, offene Frage 4).</summary>
    public int Einwohner { get; set; }
    /// <summary>Hufenzahl (Startwert aus der Spanne).</summary>
    public int Hufen { get; set; }
    /// <summary>Siedlungszustand (Bewohnt, Teilwüst, Wüst).</summary>
    public SiedlungsZustand Zustand { get; set; }

    internal void AddToHash(StateHasher h) => h.Add(Id.Value).Add(Einwohner).Add(Hufen).Add((long)Zustand);
}

/// <summary>Veränderlicher Zustand eines Hauses.</summary>
public sealed class HausState
{
    /// <summary>Id wie im Katalog.</summary>
    public required HausId Id { get; init; }
    /// <summary>Aktuelles Oberhaupt (0 = keines).</summary>
    public PersonId Oberhaupt { get; set; }
    /// <summary>Aktueller Stand auf der Standesleiter (null bei Häusern ohne Stand).</summary>
    public Stand? Stand { get; set; }

    internal void AddToHash(StateHasher h) => h.Add(Id.Value).Add(Oberhaupt.Value).Add(Stand is { } s ? (long)s : 0);
}

/// <summary>Lebensstand einer Person zum aktuellen Spielzeitpunkt (Werte ab 1, ADR 0004 N9).</summary>
public enum Lebensstand
{
    /// <summary>Noch nicht geboren (Geburtsjahr nach dem Startjahr).</summary>
    Ungeboren = 1,
    /// <summary>Lebt.</summary>
    Lebt = 2,
    /// <summary>Tot (Todesjahr höchstens das Startjahr bzw. im Spiel eingetreten).</summary>
    Tot = 3,
}

/// <summary>
/// Person (geladen oder im Spiel geboren). Jahresangaben werden mit ihrem Wert übernommen; Unsicherheitsgrenzen
/// bleiben im Katalog (vorläufig, ADR 0004).
/// </summary>
public sealed class PersonState
{
    /// <summary>Id wie im Katalog bzw. aus <see cref="SimState.NextPersonId"/>.</summary>
    public required PersonId Id { get; init; }
    /// <summary>Geschlecht.</summary>
    public Geschlecht Geschlecht { get; init; }
    /// <summary>Geburtsjahr.</summary>
    public int Geboren { get; init; }
    /// <summary>Lebensstand; maßgeblich für „lebt / tot / ungeboren“.</summary>
    public Lebensstand Lebensstand { get; set; } = Lebensstand.Lebt;
    /// <summary>Todesjahr; nur bei <see cref="Lebensstand.Tot"/> gesetzt, sonst 0 (kein historisches Todesjahr in der Zukunft).</summary>
    public int Gestorben { get; set; }
    /// <summary>Haus (0 = keines).</summary>
    public HausId Haus { get; set; }
    /// <summary>Vater (0 = unbekannt).</summary>
    public PersonId Vater { get; init; }
    /// <summary>Mutter (0 = unbekannt).</summary>
    public PersonId Mutter { get; init; }
    /// <summary>Residenz (0 = keine).</summary>
    public OrtId Residenz { get; set; }
    /// <summary>Stellung (null = keine Angabe).</summary>
    public Stellung? Stellung { get; set; }
    /// <summary>Ehepartner, nach Id sortiert.</summary>
    public List<PersonId> Ehepartner { get; } = new();

    internal void AddToHash(StateHasher h)
    {
        h.Add(Id.Value).Add((long)Geschlecht).Add(Geboren).Add((long)Lebensstand).Add(Gestorben).Add(Haus.Value).Add(Vater.Value).Add(Mutter.Value)
            .Add(Residenz.Value).Add(Stellung is { } s ? (long)s : 0).Add(Ehepartner.Count);
        foreach (var e in Ehepartner) h.Add(e.Value);
    }
}

/// <summary>Besitztitel zum Spielstart oder später (Inhaber, Herr, Anteil können wechseln).</summary>
public sealed class RechtState
{
    /// <summary>Id wie im Katalog bzw. aus <see cref="SimState.NextRechtId"/>.</summary>
    public required RechtId Id { get; init; }
    /// <summary>Inhaber.</summary>
    public Rechtstraeger Inhaber { get; set; }
    /// <summary>Herr (Lehns-, Pfand-, Amtsherr); null bei Eigen.</summary>
    public Rechtstraeger? Herr { get; set; }
    /// <summary>Besitzform.</summary>
    public Besitzform Form { get; set; }
    /// <summary>Anteil in Promille (1 bis 1000).</summary>
    public int AnteilPromille { get; set; }
    /// <summary>Pfandsumme in Pfennig (0 = kein Pfand), umgerechnet mit <see cref="StartWerte"/>.</summary>
    public long PfandsummePfennig { get; set; }
    /// <summary>Ist das Recht schon in Kraft? Falsch bei <c>seit</c> nach dem Startjahr (S004).</summary>
    public bool Aktiv { get; set; }

    internal void AddToHash(StateHasher h) =>
        h.Add(Id.Value).Add((long)Inhaber.Art).Add(Inhaber.Value).Add(Herr is { } r ? (long)r.Art : 0).Add(Herr?.Value ?? 0)
            .Add((long)Form).Add(AnteilPromille).Add(PfandsummePfennig).Add(Aktiv ? 1 : 0);
}
