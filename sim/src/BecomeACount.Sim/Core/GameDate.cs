namespace BecomeACount.Sim.Core;

public enum Season { Fruehling, Sommer, Herbst, Winter }

/// <summary>
/// Spieldatum. Ein Simulationsschritt (Tick) ist ein Spieltag. Das Jahr hat vereinfacht
/// 365 Tage ohne Schaltjahre. Wie viele Echtzeit-Sekunden ein Tag dauert, entscheidet das
/// Frontend (Konzept: 1 Spieljahr = 12 Minuten), nicht die Simulation.
/// </summary>
public readonly record struct GameDate(int Year, int DayOfYear)
{
    public const int DaysPerYear = 365;
    private static readonly int[] MonthLengths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    /// <summary>Martini, 11. November: wichtigster Zinstermin.</summary>
    public static readonly int Martini = FromMonthDay(11, 11);
    /// <summary>Michaelis, 29. September: Ende der Ernte, Abgabentermin.</summary>
    public static readonly int Michaelis = FromMonthDay(9, 29);
    /// <summary>Walpurgis, 1. Mai: Frühjahrstermin.</summary>
    public static readonly int Walpurgis = FromMonthDay(5, 1);

    public static GameDate Start(int year) => new(year, 1);

    public GameDate NextDay() => DayOfYear >= DaysPerYear ? new GameDate(Year + 1, 1) : new GameDate(Year, DayOfYear + 1);

    /// <summary>Tag im Jahr (1..365) aus Monat und Tag.</summary>
    public static int FromMonthDay(int month, int day)
    {
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        if (day < 1 || day > MonthLengths[month - 1]) throw new ArgumentOutOfRangeException(nameof(day));
        int sum = 0;
        for (int m = 0; m < month - 1; m++) sum += MonthLengths[m];
        return sum + day;
    }

    public (int Month, int Day) ToMonthDay()
    {
        int remaining = DayOfYear;
        for (int m = 0; m < 12; m++)
        {
            if (remaining <= MonthLengths[m]) return (m + 1, remaining);
            remaining -= MonthLengths[m];
        }
        throw new InvalidOperationException("Ungültiger Tag im Jahr");
    }

    /// <summary>Meteorologische Jahreszeiten: Frühling ab März, Sommer ab Juni, Herbst ab September, Winter ab Dezember.</summary>
    public Season Season
    {
        get
        {
            int month = ToMonthDay().Month;
            return month switch
            {
                >= 3 and <= 5 => Season.Fruehling,
                >= 6 and <= 8 => Season.Sommer,
                >= 9 and <= 11 => Season.Herbst,
                _ => Season.Winter,
            };
        }
    }

    public override string ToString()
    {
        var (month, day) = ToMonthDay();
        return $"{day:00}.{month:00}.{Year}";
    }
}
