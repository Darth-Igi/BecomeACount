using System.Text.Json;

namespace BecomeACount.Sim.Persistence;

/// <summary>
/// Schreibt die kanonische Beschreibung des Zustands als JSON (ADR 0006). Feldreihenfolge = Reihenfolge der Aufrufe.
/// Arbeitet innerhalb eines bereits geöffneten JSON-Objekts. Keine Gleitkommazahlen.
/// </summary>
public sealed class JsonStateWriter : IStateWriter
{
    private readonly Utf8JsonWriter _w;
    private readonly Stack<bool> _inList = new();

    /// <summary>Neuer Schreiber; <paramref name="writer"/> steht in einem geöffneten Objekt.</summary>
    public JsonStateWriter(Utf8JsonWriter writer)
    {
        _w = writer;
        _inList.Push(false);
    }

    private void Name(string name)
    {
        if (!_inList.Peek()) _w.WritePropertyName(name);
    }

    /// <inheritdoc />
    public void BeginObject(string name) { Name(name); _w.WriteStartObject(); _inList.Push(false); }
    /// <inheritdoc />
    public void EndObject() { _w.WriteEndObject(); _inList.Pop(); }
    /// <inheritdoc />
    public void BeginList(string name, int count) { Name(name); _w.WriteStartArray(); _inList.Push(true); }
    /// <inheritdoc />
    public void EndList() { _w.WriteEndArray(); _inList.Pop(); }
    /// <inheritdoc />
    public void Int(string name, long value) { Name(name); _w.WriteNumberValue(value); }
    /// <inheritdoc />
    public void UInt(string name, ulong value) { Name(name); _w.WriteStringValue(HexText(value)); }
    /// <inheritdoc />
    public void Bool(string name, bool value) { Name(name); _w.WriteBooleanValue(value); }
    /// <inheritdoc />
    public void String(string name, string value) { Name(name); _w.WriteStringValue(value); }
    /// <inheritdoc />
    public void Ref(string name, RefKind kind, int id) { Name(name); _w.WriteNumberValue(id); }

    /// <summary>16-stelliger Hex-Text in Großbuchstaben (unabhängig von der Kultur).</summary>
    public static string HexText(ulong value) => value.ToString("X16", System.Globalization.CultureInfo.InvariantCulture);
}
