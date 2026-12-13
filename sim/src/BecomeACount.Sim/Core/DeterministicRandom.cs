namespace BecomeACount.Sim.Core;

/// <summary>
/// Deterministischer Zufallsgenerator (SplitMix64). Liefert auf jedem Rechner und
/// jeder Plattform dieselbe Folge. Nie System.Random oder Guid.NewGuid() in der
/// Simulation verwenden.
/// </summary>
public sealed class DeterministicRandom
{
    private ulong _state;

    public DeterministicRandom(ulong seed) => _state = seed;

    /// <summary>Aktueller Zustand, für Spielstände und Prüfsummen.</summary>
    public ulong State => _state;

    public static DeterministicRandom FromState(ulong state) => new(state);

    /// <summary>
    /// Unabhängiger Strom aus Seed und zwei Schlüsseln (SplitMix64-Mischung). Verbraucht keinen anderen Strom;
    /// der Strom hängt nur von den drei Werten ab (ADR 0004, Abschnitt 7).
    /// </summary>
    public static DeterministicRandom Derive(ulong seed, ulong key1, ulong key2)
    {
        unchecked
        {
            ulong z = Mix(seed + 0x9E3779B97F4A7C15UL);
            z = Mix((z ^ key1) + 0x9E3779B97F4A7C15UL);
            z = Mix((z ^ key2) + 0x9E3779B97F4A7C15UL);
            return new DeterministicRandom(z);
        }
    }

    private static ulong Mix(ulong z)
    {
        unchecked
        {
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    public ulong NextULong()
    {
        unchecked
        {
            _state += 0x9E3779B97F4A7C15UL;
            ulong z = _state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    /// <summary>Ganzzahl im Bereich [minInclusive, maxExclusive), ohne Modulo-Verzerrung.</summary>
    public int NextInt(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive)
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));
        ulong range = (ulong)((long)maxExclusive - minInclusive);
        ulong limit = ulong.MaxValue - (ulong.MaxValue % range);
        ulong value;
        do { value = NextULong(); } while (value >= limit);
        return (int)((long)minInclusive + (long)(value % range));
    }

    /// <summary>Wahr mit Wahrscheinlichkeit promille/1000. Wahrscheinlichkeiten immer in Promille angeben.</summary>
    public bool ChancePromille(int promille) => NextInt(0, 1000) < promille;
}
