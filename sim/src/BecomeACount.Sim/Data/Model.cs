using System.Collections.Immutable;
using BecomeACount.Sim.Core;

namespace BecomeACount.Sim.Data;

// ---- Typisierte Ids (int, 1-basiert, 0 = keiner) ----
/// <summary>Id einer Region (1-basiert, nach Schlüssel sortiert vergeben).</summary>
public readonly record struct RegionId(int Value);
/// <summary>Id eines Ortes.</summary>
public readonly record struct OrtId(int Value);
/// <summary>Id eines Hauses.</summary>
public readonly record struct HausId(int Value);
/// <summary>Id einer Person.</summary>
public readonly record struct PersonId(int Value);
/// <summary>Id eines Rechts.</summary>
public readonly record struct RechtId(int Value);

/// <summary>Art eines Rechtsträgers.</summary>
public enum RechtstraegerArt { Haus = 1, Person = 2 }

/// <summary>Inhaber oder Herr eines Rechts: Haus oder Person.</summary>
public readonly record struct Rechtstraeger(RechtstraegerArt Art, int Value);

// ---- Aufzählungen: feste Zahlenwerte, weil sie in Prüfsumme und Spielstand eingehen ----
/// <summary>Herkunft einer Angabe.</summary>
public enum Quelle { Belegt = 1, Ergaenzt = 2 }
/// <summary>Art eines Nachweises (Rangfolge der Quellen).</summary>
public enum NachweisArt { Edition = 1, Regest = 2, Fachliteratur = 3, Lexikon = 4, Ueberblick = 5, Wikipedia = 6 }
/// <summary>Siedlungs- oder Anlagentyp.</summary>
public enum OrtTyp { Dorf = 1, Weiler = 2, Hof = 3, Muehle = 4, Burg = 5, Stadt = 6, Markt = 7, Kloster = 8, Stift = 9 }
/// <summary>Wüstungsstatus zum Startzeitpunkt.</summary>
public enum SiedlungsZustand { Bewohnt = 1, Teilwuest = 2, Wuest = 3 }
/// <summary>Genauigkeit einer Koordinate.</summary>
public enum GeoGenauigkeit { Ort = 1, Ungefaehr = 2 }
/// <summary>Art eines Hauses.</summary>
public enum HausTyp { Geschlecht = 1, Geistlich = 2, Reich = 3, Stadt = 4 }
/// <summary>Stufe der Standesleiter.</summary>
public enum Stand { Bauer = 1, Meier = 2, Dienstmann = 3, Ritter = 4, Burgmann = 5, Amtmann = 6, Herr = 7, Erbhofamt = 8, Graf = 9, Fuerst = 10 }
/// <summary>Geschlecht einer Person (JSON: m, w).</summary>
public enum Geschlecht { Maennlich = 1, Weiblich = 2 }
/// <summary>Stellung einer Person zum Start.</summary>
public enum Stellung
{
    Oberhaupt = 1, Familie = 2, Geistlicher = 3, Dienstmann = 4, Ritter = 5, Burgmann = 6, Amtmann = 7,
    Vogt = 8, Schultheiss = 9, Meier = 10, Schoeffe = 11, Bauer = 12, Handwerker = 13,
}
/// <summary>Rechtsart.</summary>
public enum RechtArt
{
    Grundherrschaft = 1, Niedergericht = 2, Hochgericht = 3, Vogtei = 4, Zehnt = 5, Muehlenbann = 6, Marktrecht = 7,
    Zoll = 8, Geleit = 9, Wildbann = 10, Forst = 11, Fischerei = 12, Patronat = 13, Burglehen = 14, Burg = 15,
    Landvogtei = 16, Hofamt = 17,
}
/// <summary>Besitzform eines Rechts.</summary>
public enum Besitzform { Eigen = 1, Lehen = 2, Pfand = 3, Pacht = 4, Amt = 5 }
/// <summary>Geldeinheit der Quelle.</summary>
public enum Geldeinheit { Pfennig = 1, Heller = 2, Schilling = 3, Pfund = 4, MarkSilber = 5 }

// ---- Wertetypen ohne Gleitkomma ----
/// <summary>Koordinate in Mikrograd (Grad mal 1.000.000).</summary>
public readonly record struct GeoPunkt(int BreiteMikrograd, int LaengeMikrograd);

/// <summary>Schätzwert als ganzzahlige Spanne mit eigener Herkunft.</summary>
public readonly record struct Spanne(int Min, int Max, Quelle Quelle)
{
    /// <summary>
    /// Startwert der Partie: gleichverteilt in [Min, Max] aus einem abgeleiteten Strom, der nur von Seed,
    /// Objekt-Id und Feldname abhängt. Vorläufig nach ADR 0004 (offene Frage 4: Zufall oder Mittelwert).
    /// </summary>
    public int Sample(ulong seed, string objectKey, string fieldName) =>
        Min == Max ? Min : DeterministicRandom.Derive(seed, StateHasher.Fnv64(objectKey), StateHasher.Fnv64(fieldName)).NextInt(Min, Max + 1);
}

/// <summary>Jahresangabe, ggf. unsicher mit Grenzen.</summary>
public readonly record struct Jahresangabe(int Wert, bool Unsicher, int? Fruehestens, int? Spaetestens);
/// <summary>Geldbetrag in der Einheit der Quelle (Umrechnung ist ein Designwert).</summary>
public readonly record struct Betrag(long Wert, Geldeinheit Einheit);
/// <summary>Ein Nachweis für eine Angabe.</summary>
public sealed record Nachweis(NachweisArt Art, string Titel, string? Autor, int? Erscheinungsjahr, string? Fundstelle, string? Url);
/// <summary>Herkunftsblock eines Eintrags.</summary>
public sealed record Herkunft(Quelle Quelle, ImmutableArray<Nachweis> Nachweise, string? Anmerkung);
/// <summary>Historische Schreibweise eines Ortsnamens.</summary>
public sealed record Namensform(string Form, Jahresangabe? Jahr);

// ---- Definitionen (unveränderlich; Key = String-Id aus data/) ----
/// <summary>Region mit Stichjahr und optionalem Kartenrahmen.</summary>
public sealed record RegionDef(RegionId Id, string Key, string Name, int Stichjahr, GeoPunkt? Suedwest, GeoPunkt? Nordost,
    string? Beschreibung, Herkunft Herkunft);

/// <summary>Ort (Siedlung, Burg, Kloster ...). Herrschaftsverhältnisse siehe <see cref="ContentCatalog.RechteAnOrt"/>.</summary>
public sealed record OrtDef(OrtId Id, string Key, string Name, RegionId Region, OrtTyp Typ, GeoPunkt Lage, GeoGenauigkeit LageGenauigkeit,
    SiedlungsZustand Zustand, Jahresangabe? WuestSeit, Jahresangabe? HistorischWuestAb, Jahresangabe? Ersterwaehnung,
    Spanne? Einwohner, Spanne? Hufen, OrtId? Pfarrei, ImmutableArray<OrtId> Nachbarorte,
    ImmutableArray<Namensform> Namensformen, string? Beschreibung, Herkunft Herkunft);

/// <summary>Haus (Geschlecht, geistliche Institution, Reich, Stadt).</summary>
public sealed record HausDef(HausId Id, string Key, string Name, HausTyp Typ, Stand? Stand, RegionId? Region,
    OrtId? Stammsitz, PersonId? Oberhaupt, HausId? Dienstherr, string? Beschreibung, Herkunft Herkunft);

/// <summary>Person (Grunddaten).</summary>
public sealed record PersonDef(PersonId Id, string Key, string Vorname, string? Beiname, HausId? Haus, Geschlecht Geschlecht,
    Jahresangabe Geboren, Jahresangabe? Gestorben, PersonId? Vater, PersonId? Mutter, ImmutableArray<PersonId> Ehepartner,
    Stellung? Stellung, OrtId? Residenz, Herkunft Herkunft);

/// <summary>Besitztitel an einem Recht.</summary>
public sealed record RechtDef(RechtId Id, string Key, RechtArt Art, string? Bezeichnung, OrtId? Ort, RegionId? Region,
    Rechtstraeger Inhaber, Besitzform Form, Rechtstraeger? Herr, RechtId? Oberrecht, int AnteilPromille, Jahresangabe? Seit,
    Betrag? Pfandsumme, string? Beschreibung, Herkunft Herkunft);

/// <summary>
/// Unveränderlicher Katalog aller geladenen Inhalte. Listen sind nach Schlüssel (ordinal) sortiert,
/// Index = Id − 1. Gehört nicht in den Spielstand.
/// </summary>
public sealed class ContentCatalog
{
    private readonly Dictionary<string, int>[] _keys;
    private readonly ImmutableArray<RechtId>[] _rechteAnOrt;

    internal ContentCatalog(ImmutableArray<RegionDef> regionen, ImmutableArray<OrtDef> orte, ImmutableArray<HausDef> haeuser,
        ImmutableArray<PersonDef> personen, ImmutableArray<RechtDef> rechte)
    {
        Regionen = regionen; Orte = orte; Haeuser = haeuser; Personen = personen; Rechte = rechte;
        _keys = new Dictionary<string, int>[5];
        for (int i = 0; i < 5; i++) _keys[i] = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var d in regionen) _keys[0][d.Key] = d.Id.Value;
        foreach (var d in orte) _keys[1][d.Key] = d.Id.Value;
        foreach (var d in haeuser) _keys[2][d.Key] = d.Id.Value;
        foreach (var d in personen) _keys[3][d.Key] = d.Id.Value;
        foreach (var d in rechte) _keys[4][d.Key] = d.Id.Value;

        var perOrt = new List<RechtId>[orte.Length];
        foreach (var r in rechte)
            if (r.Ort is { } o) (perOrt[o.Value - 1] ??= new List<RechtId>()).Add(r.Id);   // Rechte sind nach Id sortiert
        _rechteAnOrt = perOrt.Select(l => l is null ? ImmutableArray<RechtId>.Empty : l.ToImmutableArray()).ToArray();
        ContentHash = ContentHasher.Compute(this);
    }

    /// <summary>Prüfsumme über alle simulationsrelevanten Felder (ohne Anzeigetexte und Herkunft).</summary>
    public ulong ContentHash { get; }
    /// <summary>Regionen, Index = Id − 1.</summary>
    public ImmutableArray<RegionDef> Regionen { get; }
    /// <summary>Orte, Index = Id − 1.</summary>
    public ImmutableArray<OrtDef> Orte { get; }
    /// <summary>Häuser, Index = Id − 1.</summary>
    public ImmutableArray<HausDef> Haeuser { get; }
    /// <summary>Personen, Index = Id − 1.</summary>
    public ImmutableArray<PersonDef> Personen { get; }
    /// <summary>Rechte, Index = Id − 1.</summary>
    public ImmutableArray<RechtDef> Rechte { get; }

    /// <summary>Region zur Id.</summary>
    public RegionDef Region(RegionId id) => Regionen[id.Value - 1];
    /// <summary>Ort zur Id.</summary>
    public OrtDef Ort(OrtId id) => Orte[id.Value - 1];
    /// <summary>Haus zur Id.</summary>
    public HausDef Haus(HausId id) => Haeuser[id.Value - 1];
    /// <summary>Person zur Id.</summary>
    public PersonDef Person(PersonId id) => Personen[id.Value - 1];
    /// <summary>Recht zur Id.</summary>
    public RechtDef Recht(RechtId id) => Rechte[id.Value - 1];

    /// <summary>Herrschaftsverhältnisse eines Ortes: alle Rechte mit diesem Ort, nach Id sortiert.</summary>
    public ImmutableArray<RechtId> RechteAnOrt(OrtId id) => _rechteAnOrt[id.Value - 1];

    /// <summary>Region per Schlüssel suchen (für Befehle, Tests, Spielstände).</summary>
    public bool TryGetRegion(string key, out RegionId id) { bool ok = _keys[0].TryGetValue(key, out int v); id = new(v); return ok; }
    /// <summary>Ort per Schlüssel suchen.</summary>
    public bool TryGetOrt(string key, out OrtId id) { bool ok = _keys[1].TryGetValue(key, out int v); id = new(v); return ok; }
    /// <summary>Haus per Schlüssel suchen.</summary>
    public bool TryGetHaus(string key, out HausId id) { bool ok = _keys[2].TryGetValue(key, out int v); id = new(v); return ok; }
    /// <summary>Person per Schlüssel suchen.</summary>
    public bool TryGetPerson(string key, out PersonId id) { bool ok = _keys[3].TryGetValue(key, out int v); id = new(v); return ok; }
    /// <summary>Recht per Schlüssel suchen.</summary>
    public bool TryGetRecht(string key, out RechtId id) { bool ok = _keys[4].TryGetValue(key, out int v); id = new(v); return ok; }
}
