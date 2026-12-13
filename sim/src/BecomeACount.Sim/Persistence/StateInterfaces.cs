namespace BecomeACount.Sim.Persistence;

/// <summary>Art eines Verweises auf ein Zustandsobjekt (ADR 0006, Abschnitt 7). Rechtsträger werden je nach Art als Haus oder Person geschrieben.</summary>
public enum RefKind { Region = 1, Ort = 2, Haus = 3, Person = 4, Recht = 5, Haushalt = 6 }

/// <summary>
/// Senke für die kanonische Beschreibung des Zustands. Implementiert von <see cref="Core.StateHasher"/> und
/// <see cref="JsonStateWriter"/>. In Listen werden die Namen ignoriert; Elemente sind Objekte oder einzelne Werte.
/// </summary>
public interface IStateWriter
{
    /// <summary>Beginnt ein Unterobjekt.</summary>
    void BeginObject(string name);
    /// <summary>Beendet das Unterobjekt.</summary>
    void EndObject();
    /// <summary>Beginnt eine Liste; <paramref name="count"/> geht in den Hash ein.</summary>
    void BeginList(string name, int count);
    /// <summary>Beendet die Liste.</summary>
    void EndList();
    /// <summary>Ganzzahl.</summary>
    void Int(string name, long value);
    /// <summary>Vorzeichenlose 64-Bit-Zahl (JSON: 16-stelliger Hex-Text).</summary>
    void UInt(string name, ulong value);
    /// <summary>Wahrheitswert.</summary>
    void Bool(string name, bool value);
    /// <summary>Text.</summary>
    void String(string name, string value);
    /// <summary>Verweis auf ein Objekt; 0 = keiner.</summary>
    void Ref(string name, RefKind kind, int id);
}

/// <summary>
/// Liest nach Namen. Fehlende Pflichtfelder, unbekannte Felder und falsche Typen sind Fehler (L010).
/// Bei Elementen einer Liste aus Einzelwerten ist der Name leer.
/// </summary>
public interface IStateReader
{
    /// <summary>Unterobjekt.</summary>
    IStateReader Object(string name);
    /// <summary>Listenelemente in Dateireihenfolge.</summary>
    IReadOnlyList<IStateReader> List(string name);
    /// <summary>Ganzzahl.</summary>
    long Int(string name);
    /// <summary>Vorzeichenlose Zahl aus Hex-Text.</summary>
    ulong UInt(string name);
    /// <summary>Wahrheitswert.</summary>
    bool Bool(string name);
    /// <summary>Text.</summary>
    string String(string name);
    /// <summary>Verweis (ggf. umgeschlüsselte int-Id).</summary>
    int Ref(string name, RefKind kind);
}

/// <summary>Fehler beim Lesen oder Schreiben eines Spielstands mit L-Code (ADR 0006).</summary>
public sealed class SaveException : Exception
{
    /// <summary>Code (L001 ...).</summary>
    public string Code { get; }
    /// <summary>Pfad im JSON, soweit bekannt.</summary>
    public string JsonPath { get; }

    /// <summary>Neuer Fehler.</summary>
    public SaveException(string code, string jsonPath, string message) : base(message)
    {
        Code = code;
        JsonPath = jsonPath;
    }
}

/// <summary>Hilfen für Aufzählungen und Ganzzahlen über die Schreib- und Leseschnittstelle.</summary>
public static class StateIoExtensions
{
    private static long EnumValue<T>(T value) where T : struct, Enum =>
        System.Runtime.CompilerServices.Unsafe.SizeOf<T>() == 4 ? System.Runtime.CompilerServices.Unsafe.As<T, int>(ref value) : Convert.ToInt64(value);

    /// <summary>Schreibt eine Aufzählung als Zahl mit festem Wert.</summary>
    public static void Enum<T>(this IStateWriter w, string name, T value) where T : struct, Enum
    {
        (w as IAufzaehlungsSenke)?.Aufzaehlung(typeof(T));
        w.Int(name, EnumValue(value));
    }

    /// <summary>Schreibt eine optionale Aufzählung (null = 0).</summary>
    public static void Enum<T>(this IStateWriter w, string name, T? value) where T : struct, Enum
    {
        (w as IAufzaehlungsSenke)?.Aufzaehlung(typeof(T));
        w.Int(name, value is { } v ? EnumValue(v) : 0);
    }

    /// <summary>Liest eine Ganzzahl im Bereich von int; sonst L010.</summary>
    public static int Int32(this IStateReader r, string name)
    {
        long v = r.Int(name);
        if (v < int.MinValue || v > int.MaxValue) throw new SaveException("L010", name, $"Wert {v} von \"{name}\" liegt außerhalb des Bereichs von int.");
        return (int)v;
    }

    /// <summary>Liest eine Aufzählung; ein nicht definierter Wert ist L010.</summary>
    public static T Enum<T>(this IStateReader r, string name) where T : struct, Enum
    {
        long v = r.Int(name);
        if (v < int.MinValue || v > int.MaxValue || !System.Enum.IsDefined(typeof(T), (int)v))
            throw new SaveException("L010", name, $"Wert {v} ist für {typeof(T).Name} nicht definiert (Feld \"{name}\").");
        return (T)System.Enum.ToObject(typeof(T), (int)v);
    }

    /// <summary>Liest eine optionale Aufzählung (0 = null).</summary>
    public static T? EnumOrNull<T>(this IStateReader r, string name) where T : struct, Enum
    {
        long v = r.Int(name);
        if (v == 0) return null;
        if (v < int.MinValue || v > int.MaxValue || !System.Enum.IsDefined(typeof(T), (int)v))
            throw new SaveException("L010", name, $"Wert {v} ist für {typeof(T).Name} nicht definiert (Feld \"{name}\").");
        return (T)System.Enum.ToObject(typeof(T), (int)v);
    }
}

/// <summary>
/// Zustandsteile, die bewusst weder gespeichert noch gehasht werden (ADR 0006, Abschnitt 2). Der Abdeckungstest prüft,
/// dass jede öffentliche Eigenschaft der Zustandsklassen entweder in <c>Write</c> vorkommt oder hier steht.
/// </summary>
public static class StateSchema
{
    /// <summary>Schlüssel "Typ.Eigenschaft", Wert = Begründung.</summary>
    public static readonly IReadOnlyDictionary<string, string> Ausgenommen = new SortedDictionary<string, string>(StringComparer.Ordinal)
    {
        ["SimState.Events"] = "Ausgabe des letzten Tages, schon an das Frontend gegangen; nach dem Laden leer",
        ["SimState.Log"] = "begrenzte Debug-Ausgabe, kein Spielinhalt; dauerhafte Inhalte gehören in die Chronik",
    };

    /// <summary>
    /// Alle Aufzählungen, die über <c>Write</c> als Zahl gespeichert werden (ADR 0006, N7), dazu <see cref="RefKind"/> (steckt in der
    /// Zahl der Verweise). Namen und Zahlenwerte gehen in den Strukturfingerabdruck ein; der Test <c>StrukturWaechterTests</c>
    /// prüft die Liste auf Vollständigkeit. Wer in <c>Write</c> eine neue Aufzählung schreibt, trägt sie hier ein.
    /// </summary>
    public static readonly IReadOnlyList<Type> Aufzaehlungen = new[]
    {
        typeof(Data.Besitzform), typeof(Data.Geschlecht), typeof(Data.RechtstraegerArt), typeof(Data.SiedlungsZustand),
        typeof(Data.Stand), typeof(Data.Stellung), typeof(World.Mahnstufe), typeof(RefKind), typeof(World.Lebensstand),
    };

    /// <summary>Kanonische Beschreibung aller Aufzählungswerte: je Typ (nach Name sortiert) die Paare Name=Zahl (nach Zahl, dann Name sortiert).</summary>
    public static IEnumerable<string> AufzaehlungsEintraege()
    {
        foreach (var t in Aufzaehlungen.OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            yield return "E:" + t.Name;
            var namen = System.Enum.GetNames(t)
                .Select(n => (Name: n, Wert: Convert.ToInt64(System.Enum.Parse(t, n))))
                .OrderBy(x => x.Wert).ThenBy(x => x.Name, StringComparer.Ordinal);
            foreach (var (name, wert) in namen) yield return $"{name}={wert}";
        }
    }
}

/// <summary>Optionale Zusatzschnittstelle eines Schreibers: meldet die Typen der geschriebenen Aufzählungen (für den Strukturwächter).</summary>
public interface IAufzaehlungsSenke
{
    /// <summary>Eine Aufzählung vom Typ <paramref name="type"/> wurde geschrieben.</summary>
    void Aufzaehlung(Type type);
}
