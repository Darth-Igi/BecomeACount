using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Persistence;

namespace BecomeACount.Sim.World;

// Zustandsobjekte aus Inhaltsdaten (ADR 0004, Abschnitt 7). Jedes Objekt trägt dieselbe int-Id wie sein Eintrag im
// ContentCatalog (Index in der Liste = Id - 1). Statische Angaben (Name, Koordinaten, Rechtsart ...) stehen nur im
// Katalog; hier liegt, was sich im Spiel ändern kann. Die Feldliste steht in Write(IStateWriter) und dient Hash und
// Spielstand zugleich (ADR 0006). Verweise sind Katalog-Ids; im Spiel entstehende Objekte bekommen Ids aus den Zählern
// in SimState und eine Erzeugungsnummer (Schlüssel "person-*n", "recht-*n").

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

    /// <summary>Schreibt die Felder (Hash und Spielstand).</summary>
    public void Write(IStateWriter w)
    {
        w.Int("id", Id.Value);
        w.Int("einwohner", Einwohner);
        w.Int("hufen", Hufen);
        w.Enum("zustand", Zustand);
    }

    /// <summary>Liest die Felder.</summary>
    public static OrtState Read(IStateReader r) => new()
    {
        Id = new OrtId(r.Int32("id")),
        Einwohner = r.Int32("einwohner"),
        Hufen = r.Int32("hufen"),
        Zustand = r.Enum<SiedlungsZustand>("zustand"),
    };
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

    /// <summary>Schreibt die Felder (Hash und Spielstand).</summary>
    public void Write(IStateWriter w)
    {
        w.Int("id", Id.Value);
        w.Ref("oberhaupt", RefKind.Person, Oberhaupt.Value);
        w.Enum("stand", Stand);
    }

    /// <summary>Liest die Felder.</summary>
    public static HausState Read(IStateReader r) => new()
    {
        Id = new HausId(r.Int32("id")),
        Oberhaupt = new PersonId(r.Ref("oberhaupt", RefKind.Person)),
        Stand = r.EnumOrNull<Stand>("stand"),
    };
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
    /// <summary>
    /// Erzeugungsnummer bei im Spiel entstandenen Personen (aus <see cref="SimState.NextPersonErzeugung"/>), sonst 0.
    /// Daraus folgt der dauerhafte Schlüssel <c>person-*n</c> (ADR 0006, Abschnitt 5), unabhängig von der int-Id.
    /// </summary>
    public int Erzeugung { get; init; }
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

    /// <summary>Schreibt die Felder (Hash und Spielstand).</summary>
    public void Write(IStateWriter w)
    {
        w.Int("id", Id.Value);
        w.Int("erzeugung", Erzeugung);
        w.Enum("geschlecht", Geschlecht);
        w.Int("geboren", Geboren);
        w.Enum("lebensstand", Lebensstand);
        w.Int("gestorben", Gestorben);
        w.Ref("haus", RefKind.Haus, Haus.Value);
        w.Ref("vater", RefKind.Person, Vater.Value);
        w.Ref("mutter", RefKind.Person, Mutter.Value);
        w.Ref("residenz", RefKind.Ort, Residenz.Value);
        w.Enum("stellung", Stellung);
        w.BeginList("ehepartner", Ehepartner.Count);
        foreach (var e in Ehepartner) w.Ref("", RefKind.Person, e.Value);
        w.EndList();
    }

    /// <summary>Liest die Felder.</summary>
    public static PersonState Read(IStateReader r)
    {
        var p = new PersonState
        {
            Id = new PersonId(r.Int32("id")),
            Erzeugung = r.Int32("erzeugung"),
            Geschlecht = r.Enum<Geschlecht>("geschlecht"),
            Geboren = r.Int32("geboren"),
            Lebensstand = r.Enum<Lebensstand>("lebensstand"),
            Gestorben = r.Int32("gestorben"),
            Haus = new HausId(r.Ref("haus", RefKind.Haus)),
            Vater = new PersonId(r.Ref("vater", RefKind.Person)),
            Mutter = new PersonId(r.Ref("mutter", RefKind.Person)),
            Residenz = new OrtId(r.Ref("residenz", RefKind.Ort)),
            Stellung = r.EnumOrNull<Stellung>("stellung"),
        };
        foreach (var e in r.List("ehepartner")) p.Ehepartner.Add(new PersonId(e.Ref("", RefKind.Person)));
        return p;
    }
}

/// <summary>Besitztitel zum Spielstart oder später (Inhaber, Herr, Anteil können wechseln).</summary>
public sealed class RechtState
{
    /// <summary>Id wie im Katalog bzw. aus <see cref="SimState.NextRechtId"/>.</summary>
    public required RechtId Id { get; init; }
    /// <summary>Erzeugungsnummer bei im Spiel entstandenen Rechten (Schlüssel <c>recht-*n</c>), sonst 0.</summary>
    public int Erzeugung { get; init; }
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

    /// <summary>Verweisart eines Rechtsträgers: Haus oder Person.</summary>
    public static RefKind KindOf(RechtstraegerArt art) => art == RechtstraegerArt.Person ? RefKind.Person : RefKind.Haus;

    /// <summary>Schreibt die Felder (Hash und Spielstand). Rechtsträger: Art als Zahl, dann Verweis passend zur Art.</summary>
    public void Write(IStateWriter w)
    {
        w.Int("id", Id.Value);
        w.Int("erzeugung", Erzeugung);
        w.Enum("inhaberArt", Inhaber.Art);
        w.Ref("inhaber", KindOf(Inhaber.Art), Inhaber.Value);
        w.Enum("herrArt", Herr?.Art);
        w.Ref("herr", Herr is { } h ? KindOf(h.Art) : RefKind.Haus, Herr?.Value ?? 0);
        w.Enum("form", Form);
        w.Int("anteilPromille", AnteilPromille);
        w.Int("pfandsummePfennig", PfandsummePfennig);
        w.Bool("aktiv", Aktiv);
    }

    /// <summary>Liest die Felder.</summary>
    public static RechtState Read(IStateReader r)
    {
        var id = new RechtId(r.Int32("id"));
        int erzeugung = r.Int32("erzeugung");
        var inhaberArt = r.Enum<RechtstraegerArt>("inhaberArt");
        int inhaber = r.Ref("inhaber", KindOf(inhaberArt));
        var herrArt = r.EnumOrNull<RechtstraegerArt>("herrArt");
        int herr = r.Ref("herr", herrArt is { } a ? KindOf(a) : RefKind.Haus);
        if (herrArt is null && herr != 0)
            throw new SaveException("L040", "herr", $"Recht {id.Value}: herr {herr} ohne herrArt.");
        return new RechtState
        {
            Id = id,
            Erzeugung = erzeugung,
            Inhaber = new Rechtstraeger(inhaberArt, inhaber),
            Herr = herrArt is { } ha ? new Rechtstraeger(ha, herr) : null,
            Form = r.Enum<Besitzform>("form"),
            AnteilPromille = r.Int32("anteilPromille"),
            PfandsummePfennig = r.Int("pfandsummePfennig"),
            Aktiv = r.Bool("aktiv"),
        };
    }
}
