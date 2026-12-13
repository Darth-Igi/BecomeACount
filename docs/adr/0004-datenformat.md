# ADR 0004: Datenformat für Inhalte (Region, Ort, Haus, Person, Recht) und Loader

Datum: 13.12.2026 · Status: angenommen (13.12.2026), präzisiert durch Nachträge vom 13.12.2026 (Umsetzung T03) ·
Ticket: T03 · Bezug: ADR 0002, ADR 0006, Skills `determinismus`, `historische-quellen`

## Kontext

ADR 0002 legt fest, dass Inhalte als JSON aus `data/` kommen. Für T03 und T09 braucht es ein verbindliches
Format, das

- der `historiker` ohne Programmierkenntnisse schreiben kann (deutsche Schlüssel, Editorprüfung per Schema),
- Herkunft jeder Angabe festhält (`quelle: belegt | ergaenzt`, Nachweise nach der Rangfolge im Skill),
- für einen Ort Lage, Herrschaftsverhältnisse, Rechte, Nachbarorte und Wüstungsstatus abbildet,
- sich ohne Gleitkomma und unabhängig von Datei- oder Eintragsreihenfolge in einen bitgleichen `SimState` überführen lässt,
- Fehler früh, vollständig und verständlich meldet.

Die JSON-Schemas liegen in `data/schema/`. Dieses ADR beschreibt die Regeln, die über ein Schema hinausgehen
(Verweise, Zyklen, Plausibilität, Determinismus), und die C#-Schnittstelle des Loaders.

## Entscheidung

### 1. Dateiablage

```
data/
  schema/                     JSON-Schemas (Format v1), werden vom Loader übersprungen
    common.schema.json        gemeinsame Bausteine: Ids, herkunft, nachweis, jahresangabe, spanne, koordinaten, betrag
    region.schema.json  ort.schema.json  haus.schema.json  person.schema.json  recht.schema.json
  allgemein/                  regionsübergreifend, z. B. haus-reich, Erzbistum Mainz
    haeuser.json
  regionen/<region>/          eine Region je Ordner, Ordnername = Id ohne Präfix (wetterau; Konvention, Nachtrag N5)
    region.json  orte.json  haeuser.json  personen.json  rechte.json
```

- Jede Datei hat dieselbe Hülle:
  ```json
  { "$schema": "../../schema/ort.schema.json", "format": 1, "art": "orte", "eintraege": [ … ] }
  ```
  `art` ∈ `regionen | orte | haeuser | personen | rechte` bestimmt den Typ, nicht der Dateiname. Weitere Dateien
  derselben Art sind erlaubt (z. B. `orte-wuestungen.json`). `startpunkte` und `ereignisse` sind für spätere ADRs reserviert
  (Hülle wird geprüft, Einträge nicht; Nachtrag N6).
- Der Loader liest alle `*.json` unter `data/` außer `data/schema/`. Andere Dateien (README) werden ignoriert.
- UTF-8, Byte-Order-Mark wird toleriert. Keine Kommentare, keine nachgestellten Kommas.
- Schlüssel und Aufzählungswerte deutsch, klein, ASCII (`ergaenzt`, `muehlenbann`); mehrteilige Schlüssel in camelCase
  (`historischWuestAb`). Anzeigetexte (`name`, `beschreibung`, `anmerkung`) dürfen Umlaute enthalten.

### 2. Ids und Verweise

- Id = `<typ>-<name>` in kebab-case, nur `a-z 0-9 -`, höchstens 64 Zeichen. Umlaute umschreiben (`ae oe ue ss`).
  Präfixe: `region-`, `ort-`, `haus-`, `person-`, `recht-`. Beispiele: `ort-gambach`, `haus-falkenstein`,
  `person-philipp-1-falkenstein`, `recht-vogtei-gambach`.
- Ids sind **global** eindeutig (über alle Dateien und Regionen) und **stabil**: einmal vergeben, nie umbenannt
  (Spielstände und Übersetzungen hängen daran). Gleichnamige Orte bekommen einen Zusatz (`ort-holzhausen-wetterau`).
- Verweise sind Felder mit der Ziel-Id als String. Der Präfix legt den erwarteten Typ fest; Felder, die Haus oder Person
  erlauben (`inhaber`, `herr`), akzeptieren beide Präfixe.
- Beziehungen werden nur in einer Richtung eingetragen, wo sie symmetrisch sind: `nachbarorte` und `ehen`. Der Loader
  ergänzt die Gegenrichtung. Doppelte Angabe in beiden Richtungen ist erlaubt.

| Typ | Pflichtfelder | Verweise |
|---|---|---|
| Region | `id`, `name`, `stichjahr` | – |
| Ort | `id`, `name`, `region`, `typ`, `lage.koordinaten`, `siedlung.zustand` | `region`, `pfarrei`, `nachbarorte[]` |
| Haus | `id`, `name`, `typ` (`geschlecht` braucht `stand`) | `region`, `stammsitz`, `oberhaupt`, `dienstherr` |
| Person | `id`, `vorname`, `geschlecht`, `geboren` | `haus`, `vater`, `mutter`, `ehen[].partner`, `residenz` |
| Recht | `id`, `art`, `form`, `inhaber`, genau eins von `ort`/`region`; `herr` außer bei `eigen`; `pfandsumme` genau bei `pfand` | `ort`/`region`, `inhaber`, `herr`, `oberrecht` |

Alle Einträge tragen zusätzlich den Herkunftsblock (Abschnitt 3). Felder im Einzelnen: siehe Schemas.

### 3. Herkunft: `quelle`, `nachweis`, `anmerkung`

- Jeder Eintrag hat `quelle: "belegt" | "ergaenzt"`.
- `belegt` verlangt mindestens einen `nachweis`; `ergaenzt` verlangt eine `anmerkung`, warum die Angabe plausibel ist.
- `nachweis`: `{ "art", "titel", "autor"?, "erscheinungsjahr"?, "fundstelle"?, "url"? }`.
  `art` ∈ `edition | regest | fachliteratur | lexikon | ueberblick | wikipedia` entspricht der Rangfolge im Skill
  `historische-quellen`. Ein `belegt`, dessen Nachweise nur `wikipedia` sind, ist ein Fehler.
- Teilangaben mit eigener Herkunft: `spanne` (Schätzwerte) trägt immer ein eigenes `quelle`; `jahresangabe` darf eines tragen.
  So kann ein belegter Ort eine ergänzte Einwohnerzahl haben.
- **Herrschaftsverhältnisse stehen nur in Recht-Einträgen.** Ein Ort hat kein Feld „Herr“; Grundherr, Vogt, Gerichts-
  und Zehntherr eines Ortes ergeben sich aus allen Rechten mit diesem `ort`. Damit gibt es genau eine Stelle, die
  belegt oder ergänzt wird, und die Simulation kann Rechte einzeln übertragen (Pfand, Lehen, Erbe).

### 4. Werte ohne Gleitkomma

| Angabe | JSON | im Kern |
|---|---|---|
| Ganzzahl, Spanne | `{ "min": 80, "max": 140, "quelle": "ergaenzt" }` | `int`; Startwert siehe Abschnitt 7 |
| Jahr | `1239` oder `{ "wert": 1255, "unsicher": true, "fruehestens": 1250, "spaetestens": 1260 }` | `Jahresangabe(int, bool, int?, int?)` |
| Koordinaten | `{ "breite": 50.451234, "laenge": 8.771 }`, höchstens 6 Nachkommastellen | `GeoPunkt(int BreiteMikrograd, int LaengeMikrograd)` |
| Anteil | `"anteil": 500` (Promille, 1–1000, Standard 1000) | `int` Promille |
| Geld | `{ "wert": 300, "einheit": "mark-silber" }` in der Einheit der Quelle | Umrechnung in Pfennig erst im `StartStateBuilder` über Designwert |

Koordinaten liest der Loader mit `JsonElement.GetRawText()` und wandelt den Dezimaltext ziffernweise in Mikrograd um.
`GetDouble`, `GetDecimal` und `double.Parse` sind im Loader verboten; Exponentenschreibweise (`5.04e1`) ist ein Fehler.

### 5. Versionierung

- Jede Datei trägt `"format": 1`. Der Loader kennt genau eine Version (`ContentLoader.FormatVersion`) und lehnt
  andere mit `D002` ab.
- **Additive Änderung** (neues optionales Feld, neuer Aufzählungswert wie eine neue Rechtsart): Version bleibt.
  Schema, Loader und Test ändern sich im selben Commit. Ein alter Loader meldet das neue Feld als `D011` (unbekanntes
  Feld) – gewollt, denn Tippfehler in Schlüsseln sollen nie still ignoriert werden.
- **Brechende Änderung** (Umbenennen, Entfernen, neues Pflichtfeld, geänderte Bedeutung): Version +1, Nachtrag in
  diesem ADR oder neues ADR, Migrationsskript unter `tools/` konvertiert alle Dateien in `data/` im selben Commit.
  Alte Formate werden nicht parallel unterstützt, solange alle Daten im Repository liegen (Mods: neu bewerten).
- Spielstände speichern `FormatVersion` und `ContentHash` (Abschnitt 7) und melden beim Laden eine Abweichung.

### 6. Validierung im Loader

Der Loader validiert selbst in C# (keine JSON-Schema-Bibliothek in `sim/src/`). Die Schemas dienen dem Schreiben
(Editorprüfung über `$schema`) und optional einer CI-Prüfung. Er sammelt **alle** Befunde (bis `MaxDiagnostics`),
bricht nicht beim ersten ab und liefert bei mindestens einem Fehler **keinen** Katalog (keine Teilladung).

Ablauf in festen Phasen; jede Phase läuft nur, wenn die vorige keine Fehler hatte, die sie unmöglich machen:

1. **Dateien**: auflisten, nach Pfad ordinal sortieren, parsen (`JsonDocument`, `MaxDepth = 32`).
2. **Struktur** je Eintrag: Pflichtfelder, Typen, Aufzählungen, Id-Muster, Präfix passt zu `art`, unbekannte Felder,
   doppelte Schlüssel in einem Objekt (`JsonDocument` erlaubt sie still, der Loader muss sie selbst erkennen).
3. **Herkunft**: Regeln aus Abschnitt 3.
4. **Id-Index**: doppelte Ids über alle Dateien.
5. **Verweise**: Ziel existiert und hat den erwarteten Typ; Selbstverweise; Zyklen.
6. **Konsistenz und Plausibilität**.

| Code | Stufe | Prüfung |
|---|---|---|
| D001 | Fehler | Datei nicht lesbar oder kein gültiges JSON (mit Zeile/Position aus `JsonException`) |
| D002 | Fehler | Hülle: `format` fehlt oder ≠ unterstützte Version |
| D003 | Fehler | Hülle: `art` fehlt oder unbekannt, `eintraege` fehlt oder leer |
| D010 | Fehler | Pflichtfeld fehlt |
| D011 | Fehler | unbekanntes Feld |
| D012 | Fehler | falscher Typ, Wert außerhalb des Bereichs, ungültiger Aufzählungswert |
| D013 | Fehler | Id verletzt Muster oder Präfix passt nicht zur Dateiart |
| D014 | Fehler | Spanne `min > max`; Jahresangabe `fruehestens > wert` oder `wert > spaetestens` |
| D015 | Fehler | Koordinate mit Exponent, mehr als 6 Nachkommastellen oder außerhalb der Region (`ausdehnung`) |
| D016 | Fehler | doppelter Schlüssel im selben Objekt |
| D017 | Fehler | Feld nicht erlaubt in diesem Zusammenhang (`herr` bei `eigen`, `stand` bei `typ` ≠ `geschlecht`, `ort` und `region` zugleich) |
| D020 | Fehler | `quelle` fehlt oder ungültig |
| D021 | Fehler | `belegt` ohne `nachweis` |
| D022 | Fehler | `ergaenzt` ohne `anmerkung` (bei `spanne`: nur Warnung W001) |
| D023 | Fehler | `belegt` nur mit Nachweisen der Art `wikipedia` |
| D030 | Fehler | doppelte Id (beide Fundstellen werden genannt) |
| D040 | Fehler | Verweis auf unbekannte Id (mit Vorschlag der ähnlichsten vorhandenen Id) |
| D041 | Fehler | Verweis auf falschen Typ |
| D042 | Fehler | Selbstverweis (`nachbarorte`, `vater`, `ehen`, `dienstherr`, `oberrecht`) |
| D043 | Fehler | Zyklus: Abstammung, `dienstherr`-Kette, `oberrecht`-Kette (Zyklus wird als Id-Folge gemeldet) |
| D050 | Fehler | `oberhaupt` gehört nicht zum Haus |
| D051 | Fehler | `vater` nicht männlich, `mutter` nicht weiblich |
| D052 | Fehler | `gestorben` vor `geboren`; Elternteil nicht vor dem Kind geboren |
| D053 | Fehler | Summe `anteil` je (`art`, Bezug) über 1000 Promille; gezählt werden nur Rechte, die kein anderes Recht als `oberrecht` nennt (Nachtrag N1) |
| D054 | Fehler | `oberrecht` hat andere `art` oder anderen Bezug, oder sein `inhaber` ≠ `herr` |
| D055 | Fehler | `stammsitz` eines Hauses liegt nicht in dessen `region` |
| W001 | Warnung | `spanne` mit `ergaenzt` ohne `anmerkung` |
| W002 | Warnung | Nachweis ohne `url` und ohne `fundstelle` |
| W003 | Warnung | Ort ohne Nachbarorte; Haus `geschlecht` ohne Personen |
| W004 | Warnung | möglicher Anachronismus in Anzeigetexten (Liste aus Skill `historische-quellen`, z. B. „Reichsgraf“, „Garnerben“) |

Prüfungen, die vom Startzeitpunkt abhängen, macht der `StartStateBuilder` (Abschnitt 7):

| Code | Stufe | Prüfung |
|---|---|---|
| S001 | Fehler | Startjahr ≠ `stichjahr` einer geladenen Region (Format v1: ein Stichjahr je Region) |
| S002 | Fehler | `oberhaupt` eines Hauses ist zum Startjahr nicht geboren oder schon tot |
| S003 | Fehler | `inhaber` oder `herr` eines Rechts ist eine zum Startjahr tote Person |
| S004 | Warnung | Recht mit `seit` nach dem Startjahr |

### 7. Deterministische Übernahme in den Zustand

Zwei Stufen mit klarer Trennung:

1. **`ContentCatalog`** (Ergebnis des Loaders): unveränderliche Definitionen (`OrtDef`, `HausDef` …) mit allen Angaben
   einschließlich Herkunft. Wird nie verändert, gehört nicht in den Spielstand, darf vom Frontend gelesen werden
   (Nachweise, Beschreibungen, Namensformen für Tooltips und Chronik).
2. **`SimState`** (Ergebnis des `StartStateBuilder`): veränderlicher Zustand (Rechtsinhaber, lebende Personen,
   Einwohner, Stand der Häuser …), vollständig in `ComputeHash()`.

Regeln für Determinismus:

- **Int-Ids**: Je Typ werden alle String-Ids mit `string.CompareOrdinal` sortiert und fortlaufend ab 1 nummeriert
  (`OrtId(1)` …). 0 heißt „keiner“. Die Nummerierung hängt damit nur von der Menge der Ids ab, nie von Datei-,
  Eintrags- oder Verzeichnisreihenfolge des Betriebssystems. Listen im Katalog und im Zustand sind nach Id sortiert,
  Index = Id − 1 (O(1)-Zugriff ohne `Dictionary`).
- **Im Spiel neu entstehende Objekte** (geborene Personen, neue Rechte) bekommen Ids aus Zählern im Zustand
  (`NextPersonId` …), die nach der höchsten geladenen Id beginnen. Zähler sind Teil von `ComputeHash()`.
- **Verweislisten** (`Nachbarorte`, Ehen, Rechte je Ort) werden nach dem Symmetrisieren nach Id sortiert und
  dedupliziert, bevor sie in den Katalog gehen.
- **Kein `Dictionary`-Iterieren** im Loader für Ergebnisse oder Meldungen. Nachschlagen per Dictionary ist erlaubt,
  Ausgabe nur über sortierte Listen. Meldungen sind nach (Datei ordinal, JSON-Pfad, Code, Text) sortiert; Vergleich
  der JSON-Pfade siehe Nachtrag N3.
- **Spannen → Startwert**: gleichverteilt in `[min, max]` über einen abgeleiteten Zufallsstrom
  `DeterministicRandom.Derive(seed, Fnv64(stringId), Fnv64(feldname))`. Der Strom hängt nur von Seed, Objekt-Id und
  Feld ab: Ein neu hinzugefügter Ort verschiebt nicht die Startwerte aller anderen. Der Haupt-Zufallsstrom
  `state.Random` wird beim Aufbau nicht verbraucht. (Ob gezogen oder der Mittelwert genommen wird: offene Frage 4 in `docs/design/offene-fragen.md`.)
- **`ContentHash`**: FNV-1a 64 (`StateHasher`) über die kanonische Form aller simulationsrelevanten Felder des
  Katalogs, Typen in fester Reihenfolge (Region, Ort, Haus, Person, Recht), je Typ nach Id, Felder in Deklarations-
  reihenfolge. Nicht enthalten sind beschreibende Texte und Herkunft (`beschreibung`, `anmerkung`, `nachweis`,
  `namensformen`), damit Quellenkorrekturen keine Spielstände und Wiederholungen ungültig machen. Namen
  (`name`, `vorname`, `beiname`, `bezeichnung`) und die String-Ids **sind** enthalten (Nachtrag N7). `SimState` führt
  `ContentHash` als Feld und nimmt ihn in `ComputeHash()` auf, weil die Simulation statische Angaben (Koordinaten,
  Ortstyp, Rechtsart) direkt aus dem Katalog liest.
- **Pflichttest**: Dieselben Daten in vertauschter Datei- und Eintragsreihenfolge ergeben denselben `ContentHash`
  und nach `StartStateBuilder` dieselbe `ComputeHash()`.

### 8. Fehlermeldungen

Eine Meldung ist ein `DataDiagnostic` mit Code, Stufe, Datei (relativ zu `data/`, `/` als Trenner), JSON-Pfad,
betroffener Id und Text auf Deutsch. Der Text nennt, was erwartet war, was gefunden wurde, und wenn möglich einen
Vorschlag. Darstellung als eine Zeile:

```
regionen/wetterau/rechte.json $.eintraege[4].herr [D040] recht-vogtei-gambach: Verweis auf unbekannte Id "haus-muenzenburg" (erwartet haus-* oder person-*). Meinten Sie "haus-muenzenberg"?
regionen/wetterau/orte.json $.eintraege[0] [D021] ort-gambach: quelle ist "belegt", aber nachweis fehlt. Nachweis ergänzen oder quelle auf "ergaenzt" mit anmerkung setzen.
regionen/wetterau/haeuser.json $.eintraege[2].id [D030] Id "haus-hanau" doppelt, zuerst in allgemein/haeuser.json $.eintraege[1].id.
```

Zeilennummern liefert `JsonDocument` nach dem Parsen nicht; der JSON-Pfad genügt. Nur Syntaxfehler (D001) tragen
Zeile und Position. `DataLoadException.Message` enthält die ersten 20 Meldungen und die Gesamtzahl.

### 9. C#-Schnittstelle (Skizze, Umsetzung durch `sim-programmierer`)

Ort: `sim/src/BecomeACount.Sim/Data/`, Namensraum `BecomeACount.Sim.Data`. Nur `System.Text.Json` aus dem
.NET-8-Framework, keine NuGet-Pakete, keine Godot-Abhängigkeit.

```csharp
namespace BecomeACount.Sim.Data;

// ---- Quelle der Dateien: Dateisystem, Speicher (Tests) oder Godot res:// (Implementierung im Frontend) ----
public interface IDataSource
{
    /// <summary>Alle Dateipfade relativ zu data/, mit '/' getrennt. Reihenfolge beliebig, der Loader sortiert.</summary>
    IReadOnlyList<string> ListFiles();
    ReadOnlyMemory<byte> ReadFile(string relativePath);
}

public sealed class FileSystemDataSource(string dataRoot) : IDataSource { /* … */ }
public sealed class InMemoryDataSource(IReadOnlyDictionary<string, string> files) : IDataSource { /* … */ }

// ---- Meldungen ----
public enum DiagnosticSeverity { Fehler, Warnung }

public sealed record DataDiagnostic(
    string Code, DiagnosticSeverity Severity, string File, string JsonPath, string? EntryId, string Message)
{
    public override string ToString() => $"{File} {JsonPath} [{Code}] {(EntryId is null ? "" : EntryId + ": ")}{Message}";
}

public sealed class DataLoadException(IReadOnlyList<DataDiagnostic> diagnostics) : Exception
{
    public IReadOnlyList<DataDiagnostic> Diagnostics { get; } = diagnostics;
}

// ---- Loader ----
public sealed record DataLoadOptions(int MaxDiagnostics = 500, bool WarningsAsErrors = false);

public sealed class DataLoadResult
{
    public ContentCatalog? Catalog { get; }                  // null, sobald ein Fehler vorliegt
    public IReadOnlyList<DataDiagnostic> Diagnostics { get; } // sortiert, Fehler und Warnungen
    public bool Success => Catalog is not null;
}

public static class ContentLoader
{
    public const int FormatVersion = 1;
    public static DataLoadResult Load(IDataSource source, DataLoadOptions? options = null);
    /// <summary>Wie Load, wirft DataLoadException bei Fehlern.</summary>
    public static ContentCatalog LoadOrThrow(IDataSource source, DataLoadOptions? options = null);
}

// ---- Typisierte Ids (int, 1-basiert, 0 = keiner) ----
public readonly record struct RegionId(int Value);
public readonly record struct OrtId(int Value);
public readonly record struct HausId(int Value);
public readonly record struct PersonId(int Value);
public readonly record struct RechtId(int Value);
/// <summary>Inhaber/Herr eines Rechts: Haus oder Person.</summary>
public readonly record struct Rechtstraeger(RechtstraegerArt Art, int Value);
public enum RechtstraegerArt { Haus = 1, Person = 2 }

// ---- Wertetypen ohne Gleitkomma ----
public enum Quelle { Belegt = 1, Ergaenzt = 2 }
public readonly record struct GeoPunkt(int BreiteMikrograd, int LaengeMikrograd);
public readonly record struct Spanne(int Min, int Max, Quelle Quelle);
public readonly record struct Jahresangabe(int Wert, bool Unsicher, int? Fruehestens, int? Spaetestens);
public readonly record struct Betrag(long Wert, Geldeinheit Einheit);
public sealed record Nachweis(NachweisArt Art, string Titel, string? Autor, int? Erscheinungsjahr, string? Fundstelle, string? Url);
public sealed record Herkunft(Quelle Quelle, ImmutableArray<Nachweis> Nachweise, string? Anmerkung);

// ---- Definitionen (unveränderlich; Key = String-Id aus data/) ----
public sealed record RegionDef(RegionId Id, string Key, string Name, int Stichjahr, Herkunft Herkunft /* … */);
public sealed record OrtDef(OrtId Id, string Key, string Name, RegionId Region, OrtTyp Typ, GeoPunkt Lage,
    SiedlungsZustand Zustand, Jahresangabe? WuestSeit, Jahresangabe? HistorischWuestAb, Jahresangabe? Ersterwaehnung,
    Spanne? Einwohner, Spanne? Hufen, OrtId? Pfarrei, ImmutableArray<OrtId> Nachbarorte, Herkunft Herkunft /* … */);
public sealed record HausDef(HausId Id, string Key, string Name, HausTyp Typ, Stand? Stand, RegionId? Region,
    OrtId? Stammsitz, PersonId? Oberhaupt, HausId? Dienstherr, Herkunft Herkunft /* … */);
public sealed record PersonDef(PersonId Id, string Key, string Vorname, string? Beiname, HausId? Haus, Geschlecht Geschlecht,
    Jahresangabe Geboren, Jahresangabe? Gestorben, PersonId? Vater, PersonId? Mutter, ImmutableArray<PersonId> Ehepartner,
    Stellung? Stellung, OrtId? Residenz, Herkunft Herkunft);
public sealed record RechtDef(RechtId Id, string Key, RechtArt Art, OrtId? Ort, RegionId? Region, Rechtstraeger Inhaber,
    Besitzform Form, Rechtstraeger? Herr, RechtId? Oberrecht, int AnteilPromille, Jahresangabe? Seit, Betrag? Pfandsumme,
    Herkunft Herkunft);

public sealed class ContentCatalog
{
    public ulong ContentHash { get; }
    public ImmutableArray<RegionDef> Regionen { get; }   // Index = Id - 1, sortiert nach Key (ordinal)
    public ImmutableArray<OrtDef> Orte { get; }
    public ImmutableArray<HausDef> Haeuser { get; }
    public ImmutableArray<PersonDef> Personen { get; }
    public ImmutableArray<RechtDef> Rechte { get; }

    public OrtDef Ort(OrtId id);                          // analog Region, Haus, Person, Recht
    public ImmutableArray<RechtId> RechteAnOrt(OrtId id); // Herrschaftsverhältnisse eines Ortes, nach Id sortiert
    public bool TryGetOrt(string key, out OrtId id);      // analog für alle Typen; für Befehle, Tests, Spielstände
}

// ---- Startzustand ----
public sealed record StartOptions(ulong Seed, int Startjahr);

public sealed class StartBuildResult
{
    public SimState? State { get; }
    public IReadOnlyList<DataDiagnostic> Diagnostics { get; }   // S-Codes
}

public static class StartStateBuilder
{
    public static StartBuildResult Build(ContentCatalog catalog, StartOptions options);
}

// ---- Ergänzung in BecomeACount.Sim.Core (neu) ----
public sealed class DeterministicRandom   // neue statische Methode in der bestehenden Klasse
{
    /// <summary>Unabhängiger Strom aus Seed und Schlüsseln (SplitMix64-Mischung), verbraucht keinen anderen Strom.</summary>
    public static DeterministicRandom Derive(ulong seed, ulong key1, ulong key2);
}
// Fnv64(string) = StateHasher über den String (nie string.GetHashCode()).
```

Aufzählungen (`OrtTyp`, `HausTyp`, `Stand`, `Stellung`, `RechtArt`, `Besitzform`, `Geldeinheit`, `NachweisArt`,
`SiedlungsZustand`, `Geschlecht`) haben feste, explizite Zahlenwerte ab 1, weil sie in Prüfsumme und Spielstand eingehen.
Die Zuordnung JSON-Wert ↔ Enum steht in einer Tabelle im Loader, nicht in `Enum.Parse` (kulturunabhängig, prüfbar).

`SimState` erhält (Umsetzung `sim-programmierer`, nach T01): `ContentHash`, Listen der Zustandsobjekte
(`OrtState`, `HausState`, `PersonState`, `RechtState`) mit denselben Ids wie im Katalog, Id-Zähler, alles in `ComputeHash()`.
Geladene Personen werden mit ihren Grunddaten in `PersonState` kopiert, damit geborene und geladene Personen gleich
behandelt werden. Der Platzhalter `Household` bleibt bis zur Ablösung durch einen eigenen Auftrag bestehen.

## Folgen

- Der `historiker` liefert Daten für T09 in diesem Format; `$schema` in jeder Datei gibt ihm Prüfung im Editor.
- Die Loader-Implementierung ist ein eigener Auftrag an den `sim-programmierer` (nach T01). Pflichttests: je Code
  D0xx/S0xx mindestens ein Negativfall über `InMemoryDataSource`; Wetterau-Beispieldaten laden ohne Fehler;
  Reihenfolge-Unabhängigkeit (Abschnitt 7); Schema-Gleichlauf: ein Test liest die `enum`-Listen aus `data/schema/`
  und vergleicht sie mit den Zuordnungstabellen des Loaders, damit Schema und Code nicht auseinanderlaufen.
- Schema-Prüfung in CI (z. B. Python `jsonschema` über alle Dateien) ist optional; der Lead entscheidet über das Werkzeug.
  Die Schemas sind mit Draft 2020-12 und Positiv-/Negativbeispielen geprüft.
- Das Godot-Frontend braucht eine `IDataSource` für `res://data/` und muss `data/` in den Export aufnehmen.
- Pflichten an Rechten (Lehnsdienst, Zins, Burghut), Startpunkte, Ereignisse und Übersetzungen von Anzeigetexten
  sind nicht Teil von Format v1 und folgen als additive Erweiterung bzw. eigenes ADR.
- Rechtsarten sind eine feste Aufzählung, weil jede Art Spiellogik braucht; eine neue Art ist eine Code- und Datenänderung.
- Mehrere Startjahre je Region sind in v1 nicht vorgesehen (S001); siehe offene Frage 8.

## Nachträge 13.12.2026 (Umsetzung T03)

Präzisierungen nach Umsetzung und QA-Abnahme des Loaders (`docs/qa/T03.md`, Abschnitt 4). Sie halten fest, wie
der Loader in `sim/src/BecomeACount.Sim/Data/` arbeitet, und ändern keinen Grundsatz dieses ADR. Format bleibt v1.

### N1. D053 und Afterlehen-Ketten

- Die Anteilssumme je (`art`, Bezug) wird nur über Rechte gebildet, die **kein anderes Recht als `oberrecht` nennt**
  (Blattrechte einer `oberrecht`-Kette). Grund: Lehnsherr und Lehnsmann (bzw. Afterlehnsmann) halten dieselbe Sache
  zugleich, auf verschiedenen Stufen. Würden beide gezählt, läge jede Lehnskette mit vollem Anteil bei 2000 Promille.
- Folge: Der `anteil` eines Rechts, das als `oberrecht` genannt wird, geht in **keine** Prüfung ein. Zwei Lücken:
  1. Oberrecht A (1000) mit Afterlehen B (300), daneben ein freies Recht C (700): Blattsumme B + C = 1000, gültig.
     Dass A und C zusammen 1700 Promille der obersten Ebene halten, bleibt unbemerkt. Ebenso wird der Teil, den
     A selbst behält (700), nicht gezählt.
  2. Oberrecht A (500) mit Afterlehen B (800): Der Lehnsmann hält mehr, als sein Herr verleihen kann.
- Bewertung: Das ist ein echter Prüfungsmangel, aber heute ohne Wirkung, weil die Wetterau-Daten keine
  `oberrecht`-Ketten enthalten (Lehen sind dort über `form: lehen` und `herr` beschrieben, z. B.
  `recht-grundherrschaft-trais`). Er wird wirksam, sobald der `historiker` Afterlehen als eigene Rechte einträgt
  oder die Simulation Rechte teilt und weiterverleiht.
- **Vorschlag (nicht umgesetzt, eigener Auftrag an den `sim-programmierer` vor den ersten Daten mit `oberrecht`)**:
  D053 auf die oberste Ebene umstellen und eine Kettenregel ergänzen. Beides zusammen deckt alle Ebenen ab:
  - D053 neu: Summe `anteil` je (`art`, Bezug) über alle Rechte **ohne** `oberrecht` (Wurzelrechte) höchstens 1000.
  - D056 neu (Fehler): Summe `anteil` der Rechte, die dasselbe `oberrecht` nennen, höchstens `anteil` dieses Oberrechts.
  Bis dahin gilt die Blattregel oben. Die Umstellung ist eine Verschärfung der Prüfung ohne Formatänderung (Version
  bleibt 1); sie kann bestehende Daten nur dann ablehnen, wenn diese tatsächlich überbucht sind.

### N2. `ehen[].seit`

`ehen[].seit` ist eine `jahresangabe` und wird vollständig geprüft (D012, D014), aber in Format v1 **nicht** in den
Katalog übernommen: `PersonDef.Ehepartner` enthält nur die Partner-Ids. Es geht damit auch nicht in den `ContentHash`
ein. Braucht die Simulation das Ehedatum (Erbfolge, Wittum), wird `PersonDef` um ein Feld erweitert; das ist eine
additive Änderung ohne neue Formatversion, ändert aber den `ContentHash` aller Daten mit Ehedatum.

### N3. Sortierung der Meldungen (QA-Punkte 3 und 4)

„Dokumentreihenfolge“ (Abschnitt 7) ist ohne Positionsangaben aus `JsonDocument` nicht bestimmbar, insbesondere nicht
die Reihenfolge der Felder in einem Objekt. Verbindlich ist daher die Ordnung nach

1. Datei (relativer Pfad, ordinal),
2. JSON-Pfad, gliedweise verglichen: Listenindizes numerisch (`[2]` vor `[10]`), Feldnamen ordinal, ein kürzerer
   Pfad vor seinen Verlängerungen (`$.eintraege[0]` vor `$.eintraege[0].id`),
3. Code (ordinal),
4. Meldungstext (ordinal), damit die Ordnung total ist.

Die Ordnung hängt nur vom Inhalt der Meldungen ab, nicht von Datei- oder Eintragsreihenfolge und nicht von der
Kultur (QA-Test unter `tr-TR`, `de-DE`, `ar-SA`, `sv-SE`). Wird bei mehr als `MaxDiagnostics` Meldungen gekürzt,
bleiben zuerst Fehler, mit dem Rest Warnungen erhalten; die Ausgabe bleibt in obiger Ordnung. So verdrängen Warnungen
aus früheren Dateien keine Fehler aus späteren.

### N5. Ordnername der Region ist Konvention

„Ordnername = Id ohne Präfix“ ist eine **Konvention** für die Ablage, keine Prüfung. Es gibt keinen Warnungscode.
Begründung:

- Der Loader bestimmt den Typ eines Eintrags aus `art` und die Zugehörigkeit eines Ortes aus seinem Feld `region`,
  nie aus Pfaden (Abschnitt 1). Eine Pfadprüfung wäre die einzige Regel, die vom Ablageort abhängt, und müsste für
  jede `IDataSource` (Dateisystem, `res://`, später Mods) gleich funktionieren.
- Der wahrscheinliche Fehlerfall, ein kopierter Regionsordner mit unveränderten Ids, wird bereits durch D030 (doppelte
  Id) gemeldet. Ein abweichender Ordnername allein hat keine Wirkung auf Katalog, Hash oder Spiel.
- Die echten Daten halten die Konvention ein (`regionen/wetterau`, `region-wetterau`). Prüfung bei Durchsicht durch
  den `historiker` bzw. im Review.

### N6. Reservierte Arten `startpunkte` und `ereignisse`

Dateien mit `art` `startpunkte` oder `ereignisse` durchlaufen die Hüllenprüfung (`format` → D002; `art`,
`eintraege` vorhanden, Liste, nicht leer → D003; doppelte Schlüssel → D016; gültiges JSON → D001). Ihre Einträge
werden bis zur Formatfestlegung im jeweiligen ADR **nicht** gelesen und nicht geprüft; sie erzeugen keine Meldungen
und gehen weder in den Katalog noch in den `ContentHash` ein. Das ist eine bewusste, auf diese zwei Arten begrenzte
Ausnahme vom Grundsatz „Tippfehler nie still ignorieren“. Das ADR, das eine der Arten festlegt, macht ihre Prüfung
zur Pflicht (Struktur, Herkunft, Verweise wie in Abschnitt 6).

### N7. `ContentHash` umfasst Namen

In den `ContentHash` gehen neben allen simulationsrelevanten Werten auch die String-Ids (`Key`) und die Namen ein:
`name` (Region, Ort, Haus), `vorname` und `beiname` (Person), `bezeichnung` (Recht). Nicht enthalten bleiben
`beschreibung`, `anmerkung`, `nachweis`, `namensformen` und alle `quelle`-Angaben.

Grund: Der Kern erzeugt Chronik- und Ereignistexte mit diesen Namen; Wiederholungen und Chronik sollen nach einer
Namensänderung nicht stillschweigend andere Texte zeigen. Die Wahl ist bewusst streng; ob Namen später aus dem Hash
herausgenommen werden, entscheidet sich mit Stufe 2 von ADR 0006. Folge nach ADR 0006, Abschnitt 5:
Eine Namenskorrektur (auch eine reine Schreibweise) ändert den `ContentHash` und macht bestehende Spielstände bis zur
Stufe 2 des Inhaltsabgleichs unladbar (L021). Das ist mit der Antwort auf offene Frage 12 (13.12.2026: bis zum ersten
externen Spieltest Ablehnung, danach Abgleich über die String-Ids) so akzeptiert. Korrekturen, die keinen Spielstand
berühren sollen, gehören in `namensformen` oder `anmerkung`.
