using BecomeACount.Sim.Persistence;

namespace BecomeACount.Sim.Core;

/// <summary>
/// FNV-1a-Prüfsumme (64 Bit) über eine kanonische Folge von Werten. Wird für
/// Determinismus-Tests und später für Multiplayer-Desync-Erkennung verwendet.
/// Reihenfolge der Add-Aufrufe muss stabil sein: Sammlungen immer sortiert hashen.
/// Als <see cref="IStateWriter"/> hasht er Werte, Listenlängen und Verweise; Namen werden ignoriert (ADR 0006).
/// </summary>
public sealed class StateHasher : IStateWriter
{
    private const ulong OffsetBasis = 14695981039346656037UL;
    private const ulong Prime = 1099511628211UL;
    private ulong _hash = OffsetBasis;

    /// <summary>Aktuelle Prüfsumme.</summary>
    public ulong Value => _hash;

    /// <summary>Stabile 64-Bit-Prüfsumme eines Textes (nie string.GetHashCode verwenden).</summary>
    public static ulong Fnv64(string text) => new StateHasher().Add(text).Value;

    /// <summary>Fügt eine Ganzzahl hinzu.</summary>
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

    /// <summary>Fügt eine vorzeichenlose Zahl hinzu.</summary>
    public StateHasher Add(ulong value) => Add(unchecked((long)value));

    /// <summary>Fügt einen Text hinzu (Länge, dann Zeichen).</summary>
    public StateHasher Add(string value)
    {
        Add(value.Length);
        foreach (char c in value) Add(c);
        return this;
    }

    void IStateWriter.BeginObject(string name) { }
    void IStateWriter.EndObject() { }
    void IStateWriter.BeginList(string name, int count) => Add(count);
    void IStateWriter.EndList() { }
    void IStateWriter.Int(string name, long value) => Add(value);
    void IStateWriter.UInt(string name, ulong value) => Add(value);
    void IStateWriter.Bool(string name, bool value) => Add(value ? 1L : 0L);
    void IStateWriter.String(string name, string value) => Add(value);
    void IStateWriter.Ref(string name, RefKind kind, int id) => Add(id);
}
