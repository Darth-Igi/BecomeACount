namespace BecomeACount.Sim.World;

/// <summary>Stufen bei unbezahltem Zins nach GDD (Platzhalter; Lehnsentzug und Fehde folgen später).</summary>
public enum Mahnstufe
{
    Keine = 0,
    Mahnung = 1,
    Busse = 2,
    Klage = 3,
}

/// <summary>Designwerte der Mahnstufen. Alle Platzhalter, siehe docs/design/werte.md.</summary>
public static class MahnWerte
{
    /// <summary>Frist in Spieltagen von Mahnung bis Buße.</summary>
    public const int MahnfristTage = 14;
    /// <summary>Frist in Spieltagen von Buße bis Klage.</summary>
    public const int BussefristTage = 30;
    /// <summary>Höhe der Buße in Promille des Jahreszinses.</summary>
    public const int BussePromille = 500;
}
