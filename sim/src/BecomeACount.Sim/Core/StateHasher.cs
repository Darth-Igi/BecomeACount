namespace BecomeACount.Sim.Core;

/// <summary>
/// FNV-1a-Prüfsumme (64 Bit) über eine kanonische Folge von Werten. Wird für
/// Determinismus-Tests und später für Multiplayer-Desync-Erkennung verwendet.
/// Reihenfolge der Add-Aufrufe muss stabil sein: Sammlungen immer sortiert hashen.
/// </summary>
public sealed class StateHasher
{
    private const ulong OffsetBasis = 14695981039346656037UL;
    private const ulong Prime = 1099511628211UL;
    private ulong _hash = OffsetBasis;

    public ulong Value => _hash;

    /// <summary>Stabile 64-Bit-Prüfsumme eines Textes (nie string.GetHashCode verwenden).</summary>
    public static ulong Fnv64(string text) => new StateHasher().Add(text).Value;

    public StateHasher Add(long value)
    {
        unchecked
        {
            ulong v = (ulong)value;
            for (int i = 0; i < 8; i++)
            {
                _hash ^= (byte)(v >> (i * 8));
                _hash *= Prime;
            }
        }
        return this;
    }

    public StateHasher Add(ulong value) => Add(unchecked((long)value));

    public StateHasher Add(string value)
    {
        Add(value.Length);
        foreach (char c in value) Add(c);
        return this;
    }
}
