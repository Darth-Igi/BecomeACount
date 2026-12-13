using BecomeACount.Sim.Core;

namespace BecomeACount.Sim.Events;

/// <summary>Art eines Kernereignisses, das das Frontend abholen kann.</summary>
public enum SimEventType
{
    /// <summary>Neues Jahr beginnt (1. Januar).</summary>
    Neujahr = 1,
    /// <summary>Eine neue Jahreszeit beginnt; Wert = Jahreszeit als Zahl.</summary>
    JahreszeitBeginn = 2,
    /// <summary>Walpurgis (1. Mai) ist erreicht.</summary>
    TerminWalpurgis = 3,
    /// <summary>Michaelis (29. September) ist erreicht.</summary>
    TerminMichaelis = 4,
    /// <summary>Martini (11. November) ist erreicht.</summary>
    TerminMartini = 5,
    /// <summary>Ernte eines Haushalts eingefahren; Wert = Scheffel.</summary>
    ErnteEingefahren = 10,
    /// <summary>Zins eines Haushalts ist fällig; Wert = Pfennig.</summary>
    ZinsterminFaellig = 11,
    /// <summary>Zins pünktlich bezahlt; Wert = Pfennig.</summary>
    ZinsBezahlt = 12,
    /// <summary>Mahnung ausgesprochen; Wert = offene Schuld.</summary>
    Mahnung = 13,
    /// <summary>Buße verhängt; Wert = offene Schuld inklusive Buße.</summary>
    Busse = 14,
    /// <summary>Klage vor Gericht erhoben; Wert = offene Schuld.</summary>
    Klage = 15,
    /// <summary>Offene Schuld nachträglich beglichen; Wert = Pfennig.</summary>
    ZinsNachgezahlt = 16,
}

/// <summary>
/// Ein Ereignis des Kerns. Unveränderlich, engine-unabhängig. <see cref="Id"/> ist fortlaufend
/// und stabil; <see cref="HouseholdId"/> ist 0 bei Ereignissen ohne Haushalt.
/// </summary>
public readonly record struct SimEvent(long Id, long Tick, GameDate Date, SimEventType Type, int HouseholdId, long Value);
