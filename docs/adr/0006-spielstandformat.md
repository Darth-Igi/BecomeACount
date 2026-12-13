# ADR 0006: Spielstandformat des Simulationskerns

Datum: 13.12.2026 · Status: angenommen (13.12.2026) · Ticket: T02 · Bezug: ADR 0002 (Simulationskern), ADR 0004 (Datenformat),
ADR 0005 (.NET 10), Skill `determinismus`

## Kontext

T02 verlangt den Test „Zustand nach 50 Jahren speichern, laden, 50 Jahre weiter – Prüfsumme gleich wie ohne Speichern“.
Der Kern kann weder speichern noch laden, und ADR 0002 legt kein Format fest. Das GDD verlangt freies Speichern und
einen Chronik-Modus mit einem automatisch gesicherten Spielstand. Später kommen Multiplayer (Lockstep, Desync-Erkennung,
Neusynchronisieren eines Mitspielers) und Wiederholungen dazu.

Befunde im Code (Stand 13.12.2026, geprüft):

1. **Die Befehlswarteschlange liegt außerhalb des Zustands.** `Simulation._pending` ist ein Feld von `Simulation`,
   nicht von `SimState`, und geht nicht in `ComputeHash()` ein. Im T02-Harness sind nach 50 Jahren noch Befehle bis
   Jahr 148 eingereiht. Ein Spielstand ohne Warteschlange liefe nach dem Laden anders weiter, und die Prüfsumme würde
   das erst nach dem nächsten fälligen Befehl bemerken.
2. **`SimState.Events`** sind die Ereignisse des zuletzt simulierten Tages. `Step()` leert die Liste zu Beginn; kein
   System liest sie. Sie sind Ausgabe für das Frontend, nicht Eingabe der Simulation. Nicht im Hash, richtigerweise.
   `NextEventId` ist im Hash.
3. **`SimState.Log`** ist eine unbegrenzt wachsende Liste deutscher Fertigtexte (150 Jahre: viele Tausend Zeilen).
   Kein System liest sie, nicht im Hash. Für Englisch (GDD: Deutsch und Englisch zum Start) taugt fertiger Text nicht.
   Die Chronik und das Familienbuch aus dem GDD brauchen dagegen dauerhafte, strukturierte Einträge.
4. **`DeterministicRandom`** hat `State` und `FromState`; ein Zustand vom Typ `ulong` genügt (SplitMix64).
5. **`ComputeHash()` und `Household.AddToHash()`** sind von Hand gepflegte Feldlisten. Ein Spielstandschreiber wäre eine
   zweite Feldliste. Zwei Listen laufen auseinander: Ein Feld, das gespeichert, aber nicht gehasht wird (oder umgekehrt),
   bleibt unbemerkt.
6. **Inhalts-Ids** (ADR 0004, Abschnitt 7) sind `int`, vergeben durch Sortieren aller String-Ids je Typ. Kommt ein Ort
   in `data/` hinzu, verschieben sich die `int`-Ids aller folgenden Orte. Im Spiel entstehende Objekte (geborene Personen)
   bekommen Ids nach der höchsten geladenen Id und kollidieren nach einer Inhaltsänderung mit neuen Inhalts-Ids.
   Ein Spielstand, der nur `int`-Ids enthält, ist damit an genau eine Inhaltsversion gebunden.

Mengengerüst (Schätzung, nicht gemessen): Spätes Spiel nach fünf Generationen mit etwa 20.000 Personen (lebend und tot,
für Stammbaum und Erbansprüche), einigen Tausend Rechten und Orten, Chronik. Rund 500.000 Einzelwerte, als JSON etwa
5 MB, komprimiert etwa 1 MB. Prototyp heute: wenige Hundert Byte.

## Entscheidung

### 1. Eine Feldliste für Hash und Spielstand

Der Zustand beschreibt sich selbst über eine Schreibschnittstelle. `ComputeHash()` und der Spielstandschreiber nutzen
**dieselbe** Methode `SimState.Write(IStateWriter)`; es gibt keine zweite, handgepflegte Feldliste mehr.

- `StateHasher` implementiert `IStateWriter` und ignoriert Namen; er hasht Werte, Listenlängen und Verweise.
- `JsonStateWriter` implementiert `IStateWriter` und schreibt kanonisches JSON.
- Gelesen wird über `IStateReader` (nach Namen, nicht nach Position, damit Migrationen Felder anhängen können).
- Was nicht in `Write` steht, ist weder gespeichert noch gehasht. Ausnahmen stehen ausdrücklich in einer Liste im Code
  (`StateSchema.Ausgenommen`) und werden vom Abdeckungstest (Abschnitt 9) geprüft.

Folge: `ComputeHash()` ändert seinen Wert (Listenlängen und Warteschlange kommen dazu). Die Referenzprüfsumme in
`LangzeitDeterminismTests` und `docs/qa/T02.md` wird einmalig neu gesetzt, mit Verweis auf dieses ADR.

### 2. Was gespeichert wird

Der Spielstand enthält den **vollständigen** `SimState`, sonst nichts aus dem Kern. `Simulation` hält außer `State` und
der Katalogreferenz keinen veränderlichen Zustand mehr (Regel, wird im Review geprüft).

| Teil | gespeichert | im Hash | Begründung |
|---|---|---|---|
| `Tick`, `Date` | ja | ja | `Date` ist aus Startjahr und `Tick` ableitbar; beide werden gespeichert, Gleichlauf wird beim Laden geprüft (L040) |
| `Random.State` | ja | ja | ein `ulong`, als 16-stelliger Hex-Text |
| Id-Zähler (`NextEventId`, künftig `NextPersonId` …, `NextCommandSerial`) | ja | ja | ohne sie vergibt ein geladener Stand andere Ids |
| **Befehlswarteschlange** | ja | ja | wird Teil von `SimState` (Abschnitt 4) |
| Partie-Einstellungen (`Seed`, `Startjahr`, Kampagnenlänge, Chronik-Modus, Sterblichkeitsstufe) | ja | ja | sind Spielregeln der Partie; heute nur `Seed` und `Startjahr` |
| Inhaltsbezug (`ContentFormatVersion`, `ContentHash`, geladene Regionen) | ja | `ContentHash` ja | Abschnitt 5 |
| Zustandsobjekte (`Household`, künftig `OrtState`, `HausState`, `PersonState`, `RechtState`) | ja | ja | nach Id sortiert |
| Schlüsseltabellen (String-Id je `int`-Id und Typ) | ja | nein | nur für den Inhaltsabgleich (Abschnitt 5); folgen eindeutig aus Katalog und Objekten |
| Chronik (strukturierte, dauerhafte Einträge) | ja | ja | Spielinhalt für Familienbuch und Endchronik; Umfang ist offene Frage 13 |
| `Events` | **nein** | nein | Ausgabe des letzten Tages, schon an das Frontend gegangen; nach dem Laden leer |
| `Log` (Fertigtexte) | **nein** | nein | wird Debug-Ausgabe mit begrenzter Länge; dauerhafte Inhalte gehen in die Chronik |
| Zwischenspeicher (Indizes, Nachschlagetabellen) | nein | nein | müssen reine Funktionen des gespeicherten Zustands sein und werden beim Laden neu aufgebaut |
| `ContentCatalog` | nein | nur `ContentHash` | wird aus `data/` geladen (ADR 0004, Abschnitt 7) |
| Metadaten des Frontends (Echtzeit-Speicherzeit, Spielzeit in Stunden, Slotname, Vorschaubild) | ja, im Kopf | nein | kein Spielzustand; der Kern liest keine Uhr, das Frontend übergibt sie |

Regeln, die daraus folgen:

- **Kein System liest `Events` oder `Log` als Eingabe.** Muss ein System auf etwas vom Vortag reagieren, steht es im Zustand.
- **Zwischenspeicher** bekommen eine Prüfmethode (`ValidateCaches()`, nur in Tests und Debug), die sie gegen einen
  Neuaufbau vergleicht.
- **Gespeichert wird nur zwischen zwei `Step()`**, nie während eines Tages. Die API erzwingt das (Ausnahme bei Aufruf
  aus einem Befehl oder System heraus).

### 3. Format und Hülle

**Kanonisches JSON (UTF-8), mit gzip komprimiert**, geschrieben und gelesen von Hand mit `Utf8JsonWriter` und
`Utf8JsonReader`/`JsonDocument` aus `System.Text.Json`, komprimiert mit `System.IO.Compression.GZipStream`.
Beides gehört zum .NET-Framework; keine NuGet-Pakete, kein reflexionsbasierter `JsonSerializer`.

Dateiendung `.bacsave`. Der Leser erkennt gzip an den ersten Bytes (`1F 8B`) und liest sonst unkomprimiertes JSON
(für Fehlersuche und Testdateien).

```json
{
  "format": "becomeacount-spielstand",
  "version": 1,
  "kopf": {
    "kernVersion": "0.1.0+55f200d",
    "tick": 18250, "jahr": 1300, "tagImJahr": 1,
    "zustandHash": "34883C0788EEC69D",
    "inhalt": { "formatVersion": 1, "contentHash": "…", "regionen": ["region-wetterau"] },
    "frontend": { "slot": "Spielstand 3", "gespeichertUtc": "2026-12-13T18:04:00Z", "spielzeitSekunden": 41200 }
  },
  "zustand": {
    "partie": { "seed": "000000000000002A", "startjahr": 1250, "chronikModus": false },
    "tick": 18250, "datum": { "jahr": 1300, "tagImJahr": 1 },
    "zufall": "…", "naechsteEreignisId": 812, "naechsteBefehlsnummer": 67,
    "befehle": [ { "typ": "verkaufe-getreide", "nummer": 41, "tick": 18615, "sequenz": 1,
                   "haushalt": 1, "scheffel": 20, "pfennigJeScheffel": 6 } ],
    "haushalte": [ { "id": 1, "name": "Familia des Spielers", "pfennig": 240, "…": "…" } ],
    "schluessel": { "personen": ["person-philipp-1-falkenstein", "…", "person-*812"] },
    "chronik": [ ]
  }
}
```

Regeln für das Schreiben (kanonisch, damit gleiche Zustände gleiche Bytes ergeben):

- Feldreihenfolge = Reihenfolge der Aufrufe in `Write`; Listen nach Id bzw. nach (Tick, Sequenz, Nummer) sortiert.
- Keine Leerzeichen, keine Einrückung (Option `Indented` nur für Fehlersuche, nie für Vergleiche).
- `long`/`int` als JSON-Zahl. `ulong` (Zufallszustand, Seed, Prüfsummen) als 16-stelliger Hex-Text in Großbuchstaben,
  weil viele Werkzeuge JSON-Zahlen über 2^53 verfälschen. Keine Gleitkommazahlen, nirgends.
- Aufzählungen als Zahl mit festem Wert (wie in ADR 0004), Namen in JSON-Schlüsseln deutsch, camelCase, ASCII.
- **Gleiche Bytes gelten nur für das unkomprimierte JSON.** Die gzip-Ausgabe kann sich zwischen .NET-Versionen ändern
  (.NET 9 hat die zlib-Implementierung gewechselt). Vergleiche, Prüfsummen und Tests arbeiten deshalb immer auf dem
  unkomprimierten Text oder auf `ComputeHash()`.
- Die Zeichen-Maskierung von `Utf8JsonWriter` kann sich zwischen .NET-Versionen unterscheiden. Byte-Gleichheit wird
  nur innerhalb eines Builds verlangt; der Hash rechnet über die Zeichen, nicht über die Bytes, und ist davon unberührt.

Der `kopf` steht vorne, damit ein Ladebildschirm ihn mit `Utf8JsonReader` über einen `GZipStream` lesen und danach
abbrechen kann, ohne den ganzen Zustand zu entpacken.

### 4. Befehlswarteschlange wird Zustand

- `SimState.PendingCommands`: Liste, immer sortiert nach (`ExecuteAtTick`, `Sequence`, `Serial`).
- `Serial` ist eine fortlaufende Einreihungsnummer aus `SimState.NextCommandSerial`, vergeben in `Enqueue`. Sie macht die
  heute implizite Regel „bei gleicher Sequenz gilt die Einreihungsreihenfolge“ explizit und übersteht Speichern/Laden.
- `Step()` nimmt die fälligen Befehle vom Anfang der Liste (statt die ganze Liste je Tag mit LINQ zu durchsuchen).
- Jeder Befehlstyp hat einen **stabilen Typschlüssel** (`"verkaufe-getreide"`) und Schreib-/Lesecode in einer Registrierung
  (`CommandCodec`), keine Reflexion. Ein Typschlüssel wird nie umbenannt; Änderungen an Befehlsfeldern sind
  Formatänderungen (Abschnitt 6).
- Befehle bleiben unveränderliche `record`s mit ausschließlich Ganzzahlen, Aufzählungen, Strings und typisierten Ids
  (Skill `determinismus`). Ein Befehl mit Verweis auf ein Live-Objekt ist nicht speicherbar und wird im Review abgelehnt.
- Ausgeführte Befehle werden nicht im Spielstand aufbewahrt. Ein Befehlsprotokoll für Wiederholungen ist ein eigenes
  Format (spätere ADR) und nutzt denselben `CommandCodec`.

### 5. Inhaltsdaten werden referenziert, nicht mitgespeichert

Der Spielstand enthält **keine** Inhaltsdaten, sondern `ContentFormatVersion`, `ContentHash` und die Liste der geladenen
Regionen. Beim Laden übergibt das Frontend den aktuell geladenen `ContentCatalog`.

Damit ein Spielstand nicht von der `int`-Nummerierung abhängt (Befund 6), gilt:

- Zustandsobjekte speichern Verweise als `int`-Id (kompakt, schnell). Zusätzlich steht je Typ eine **Schlüsseltabelle**
  im Spielstand: `schluessel.<typ>[i]` ist die String-Id des Objekts mit `int`-Id `i + 1`.
- Inhaltsobjekte haben ihre String-Id aus `data/`. **Im Spiel entstandene Objekte** bekommen bei der Erzeugung einen
  dauerhaften Schlüssel `<präfix>-*<n>` (z. B. `person-*812`, `n` = Id bei der Erzeugung). Der `*` ist nach ADR 0004
  in Daten-Ids verboten; Kollisionen sind ausgeschlossen. Der Schlüssel bleibt auch dann gleich, wenn sich die `int`-Id
  später durch einen Inhaltsabgleich ändert.
- Verweise schreibt der Zustand über `IStateWriter.Ref(name, RefKind, id)`, nie als nackte Zahl. So kennt der Leser
  jede Verweisstelle und kann sie umschlüsseln.

Ablauf beim Laden:

1. **`ContentHash` gleich**: `int`-Ids werden unverändert übernommen. Die Schlüsseltabelle wird gegen den Katalog
   geprüft (L031). Das ist der einzige Weg, auf dem bitgleiches Weiterlaufen garantiert ist.
2. **`ContentHash` verschieden** (Stufe 1, jetzt): Laden wird mit L021 abgelehnt. Die Meldung nennt beide Hashes und
   die Inhaltsformatversion. Für Entwickler gibt es keine Umgehung; Tests erzeugen ihre Spielstände mit festen Daten.
3. **`ContentHash` verschieden** (Stufe 2, vor dem ersten externen Spieltest, abhängig von offener Frage 12):
   Inhaltsabgleich über die Schlüssel. Inhaltsobjekte bekommen die `int`-Ids des neuen Katalogs, im Spiel entstandene
   Objekte die Ids dahinter in der Reihenfolge ihrer Erzeugungsnummer; alle Verweise werden umgeschlüsselt. Fehlt ein
   im Spielstand verwendetes Inhaltsobjekt im neuen Katalog, wird abgelehnt (L032). Neue Inhaltsobjekte bekommen den
   Startzustand nach den Regeln des `StartStateBuilder`. Der Spielstand vermerkt den Abgleich im Kopf
   (`inhaltsabgleiche`); bitgleiches Weiterlaufen gegenüber der alten Version gibt es dann per Definition nicht.

`ContentHash` umfasst nach ADR 0004 keine Herkunft und keine Beschreibungen. Quellenkorrekturen des `historiker`
machen Spielstände deshalb nicht ungültig; geänderte Koordinaten, Rechte, Namen oder neue Orte schon.

### 6. Versionsfeld und Migration

- `version` (ganzzahlig, beginnt bei 1) ist die **Spielstandformatversion**. Sie steht in `SaveFormat.Version`.
- **Jede Änderung an der Feldstruktur von `Write`** (neues Feld, neues Zustandsobjekt, geänderter Befehl, Umbenennung)
  erhöht die Version und bringt eine Migration mit. Anders als bei den Inhaltsdaten (ADR 0004) gibt es keine „additiven
  Änderungen ohne Versionssprung“: Spielstände liegen beim Spieler, nicht im Repository, und können nicht im selben
  Commit konvertiert werden.
- Wächter: Ein Test berechnet einen **Strukturfingerabdruck** (Hash über Feldnamen, Typen und Verschachtelung eines
  Beispielzustands, ohne Werte) und vergleicht ihn mit dem Wert, der neben `SaveFormat.Version` hinterlegt ist. Ändert
  sich die Struktur ohne Versionssprung, schlägt der Test fehl.
- Migrationen sind reine Funktionen `JsonObject → JsonObject` von Version *v* nach *v + 1* (`System.Text.Json.Nodes`),
  laufen vor dem Einlesen in der Reihenfolge der Versionen und **werden nie gelöscht**. Eine Migration darf keinen
  Zufall verbrauchen und keine Uhr lesen; neue Felder bekommen feste Vorgabewerte oder Werte, die aus dem gespeicherten
  Zustand abgeleitet sind.
- Ein Spielstand mit **höherer** Version als der Build kennt, wird abgelehnt (L003), nie teilweise geladen.
- Bis zum ersten externen Spieltest darf die Version ohne Migration springen (es gibt keine Spielstände von Spielern);
  ab dann ist die Migration Pflicht. Der Zeitpunkt wird im Backlog als Meilenstein vermerkt.
- `kopf.kernVersion` (Assembly-Version samt Commit) ist nur Information. Spielregeln stecken im Code: Ein alter
  Spielstand läuft nach einem Regel-Update mit den neuen Regeln weiter. Wiederholungen und Multiplayer verlangen
  dagegen dieselbe `kernVersion` (eigene ADR).

### 7. Ort der Serialisierung und Schnittstelle

Alles im Kern, Namensraum `BecomeACount.Sim.Persistence`, Ordner `sim/src/BecomeACount.Sim/Persistence/`, ohne
Godot-Abhängigkeit. Der Kern arbeitet auf `Stream`s; Dateien, Pfade (`user://`), Slots, Sicherungskopien und
Autosave macht das Frontend.

```csharp
namespace BecomeACount.Sim.Persistence;

public enum RefKind { Region = 1, Ort = 2, Haus = 3, Person = 4, Recht = 5, Haushalt = 6 }

/// <summary>Senke für die kanonische Beschreibung des Zustands. Implementiert von StateHasher und JsonStateWriter.</summary>
public interface IStateWriter
{
    void BeginObject(string name);
    void EndObject();
    void BeginList(string name, int count);   // count geht in den Hash ein
    void EndList();
    void Int(string name, long value);
    void UInt(string name, ulong value);      // JSON: Hex-Text
    void Bool(string name, bool value);
    void String(string name, string value);
    void Ref(string name, RefKind kind, int id);  // 0 = keiner
}

/// <summary>Liest nach Namen. Fehlende Pflichtfelder und unbekannte Felder sind Fehler (L010).</summary>
public interface IStateReader
{
    IStateReader Object(string name);
    IReadOnlyList<IStateReader> List(string name);
    long Int(string name);
    ulong UInt(string name);
    bool Bool(string name);
    string String(string name);
    int Ref(string name, RefKind kind);       // liefert die (ggf. umgeschlüsselte) int-Id
}

// In SimState und jedem Zustandsobjekt:
//   public void Write(IStateWriter w);
//   public static SimState Read(IStateReader r, ContentCatalog? catalog);
//   public ulong ComputeHash() { var h = new StateHasher(); Write(h); return h.Value; }

public sealed record SaveMetadata(string Slot, string SavedUtcIso8601, long PlaytimeSeconds); // vom Frontend, nicht im Hash

public sealed record SaveHeader(int Version, string KernVersion, long Tick, int Jahr, int TagImJahr,
    ulong ZustandHash, int ContentFormatVersion, ulong ContentHash, ImmutableArray<string> Regionen, SaveMetadata Frontend);

public sealed record SaveDiagnostic(string Code, string JsonPath, string Message);

public sealed class SaveLoadResult
{
    public Simulation? Simulation { get; }              // null bei jedem Fehler, keine Teilladung
    public SaveHeader? Header { get; }
    public IReadOnlyList<SaveDiagnostic> Diagnostics { get; }
    public bool Success => Simulation is not null;
}

public static class SaveFormat
{
    public const int Version = 1;
    public static void Write(Simulation sim, SaveMetadata meta, Stream output, bool compress = true);
    public static SaveHeader ReadHeader(Stream input);            // nur Kopf, für das Lademenü
    public static SaveLoadResult Read(Stream input, ContentCatalog? catalog);  // catalog null nur für den Prototyp ohne Inhalte
}
```

`CommandCodec` (Registrierung Typschlüssel ↔ Schreib-/Lesecode je Befehlstyp) liegt in `BecomeACount.Sim.Commands`.

Meldungen beim Laden (Präfix `L`, neben `D` für den Loader und `S` für den `StartStateBuilder`):

| Code | Prüfung |
|---|---|
| L001 | Datei nicht lesbar, kein gzip und kein JSON, abgeschnitten |
| L002 | `format` fehlt oder ist nicht `becomeacount-spielstand` |
| L003 | `version` höher als `SaveFormat.Version` (Spielstand aus neuerem Build) |
| L004 | Migration fehlgeschlagen (mit Version) |
| L010 | Pflichtfeld fehlt, unbekanntes Feld, falscher Typ, Hex-Text ungültig |
| L020 | `ContentFormatVersion` ungleich der des Loaders |
| L021 | `ContentHash` ungleich (Stufe 1) |
| L022 | gespeicherte Region nicht im Katalog |
| L030 | unbekannter Befehlstyp |
| L031 | Verweis auf unbekannte Id; Schlüsseltabelle passt nicht zum Katalog |
| L032 | Inhaltsobjekt fehlt im neuen Katalog (Stufe 2) |
| L040 | Konsistenz: `datum` passt nicht zu `tick`; Liste nicht nach Id sortiert; Zähler kleiner als höchste vergebene Id; Befehl in der Vergangenheit |
| L050 | `ComputeHash()` nach dem Laden ≠ `kopf.zustandHash` (beschädigt, von Hand bearbeitet oder Schreiber und Leser laufen auseinander) |

### 8. Determinismus-Garantie

Für jeden Zustand `s` zwischen zwei `Step()`, gleichen Katalog und gleichen Build gilt:

1. `Load(Save(s)).ComputeHash() == s.ComputeHash()` (L050 prüft das bei jedem Laden).
2. `Save(Load(Save(s)))` ergibt dieselben unkomprimierten Bytes wie `Save(s)`.
3. *n* weitere Tage nach dem Laden ergeben dieselbe Prüfsumme wie *n* weitere Tage ohne Speichern, für jedes *n*.

(3) folgt aus (1) nur, wenn wirklich alles, was die Zukunft beeinflusst, in `Write` steht. Das sichern die Regel
„`Simulation` hat keinen eigenen Zustand“, der Abdeckungstest und der Mehrpunkt-Test (Abschnitt 9).

### 9. Teststrategie

Tests in `sim/tests/BecomeACount.Sim.Tests/` (`qa-tester`, Ausnahme Punkt 1: mit dem `sim-programmierer` zusammen).

1. **T02-Roundtrip**: Harness aus `LangzeitDeterminismTests` (Befehle über 150 Jahre eingereiht), 50 Jahre simulieren,
   in einen `MemoryStream` speichern, in eine neue `Simulation` laden, 50 Jahre weiter. Prüfsumme gleich wie 100 Jahre
   ohne Speichern. Zusätzlich direkt nach dem Laden: gleicher Hash; Warteschlange nicht leer (sonst prüft der Test die
   Warteschlange nicht).
2. **Mehrpunkt-Roundtrip**: 150 Jahre, an vielen Stellen speichern und laden (jedes Jahr an einem wechselnden Tag,
   gezielt an Martini, Michaelis, während einer laufenden Mahnfrist und im Tick eines fälligen Befehls). Endprüfsumme
   gleich dem Lauf ohne Speichern. Fängt Zustand, der nur in Zwischenspeichern oder in `Simulation` lebt.
3. **Kanonische Bytes**: `Save(Load(Save(s)))` gleich `Save(s)`, unkomprimiert.
4. **Abdeckung**: Per Reflexion (nur im Test erlaubt) alle öffentlichen Eigenschaften von `SimState` und den
   Zustandsklassen ermitteln; jede muss in der Feldliste von `Write` vorkommen oder in `StateSchema.Ausgenommen` stehen.
   Ergänzend ein Mutationstest: jedes `long`-Feld eines Beispielzustands um 1 ändern, Hash muss sich ändern.
5. **Strukturfingerabdruck** gegen `SaveFormat.Version` (Abschnitt 6).
6. **Negativfälle**, je Code mindestens einer: abgeschnittene Datei, fremdes `format`, höhere `version`, falscher
   `ContentHash`, unbekannter Befehlstyp, von Hand geänderter Wert (L050), unsortierte Liste, `datum` passt nicht zu `tick`.
7. **Migrationskorpus** (ab dem ersten externen Spieltest): Je veröffentlichter Version ein echter Spielstand unter
   `sim/tests/BecomeACount.Sim.Tests/Fixtures/Spielstaende/v<N>/`. Jeder lädt über die Migrationskette ohne Fehler und
   läuft 10 Jahre weiter, ohne Ausnahme und ohne verletzte Invarianten.
8. **Leistung**: Spielstand nach 150 Jahren schreiben und lesen, Zeit und Größe in `docs/qa/` dokumentieren.
   Vorläufiges Budget für den späten Zustand (Mengengerüst oben): Schreiben in den Speicher unter 50 ms, Laden unter
   150 ms, Datei unter 2 MB. Bei Überschreitung zuerst messen, dann über einen binären `IStateWriter` entscheiden.

### 10. Frontend (zur Einordnung, Umsetzung später)

- Speichern nur zwischen zwei `Step()`. Der Kern schreibt synchron in einen `MemoryStream` (schnell);
  Komprimieren und Schreiben auf die Platte darf das Frontend in einem Hintergrund-Task machen, weil der Puffer
  dann nicht mehr vom Zustand abhängt.
- Atomar schreiben: temporäre Datei, alte Datei als `.bak` behalten, umbenennen. Beim Laden bei L001 auf `.bak` ausweichen
  und den Spieler informieren.
- Ablage unter `user://saves/` (Godot, je Benutzer), nie neben der ausführbaren Datei.
- Autosave in eigene, rotierende Dateien (Vorschlag: drei, an jedem Neujahr), nie in einen Slot des Spielers.
- Chronik-Modus: genau ein Spielstand je Partie, automatisch gesichert (GDD); Laden eines älteren Standes ist gesperrt.
  Ein Schutz gegen Kopieren der Datei ist nicht vorgesehen (offene Frage 14).

## Betrachtete Alternativen

**Format**

| Option | Für | Gegen | Ergebnis |
|---|---|---|---|
| Kanonisches JSON + gzip, handgeschrieben | lesbar und vergleichbar (Fehlersuche bei Desyncs: zwei Stände per Diff vergleichen), Migration auf `JsonObject` einfach, Framework-Bordmittel, Größe nach gzip vertretbar | etwa 3–5 × größer als binär vor der Kompression, langsamer zu parsen | **gewählt** |
| Eigenes Binärformat (`BinaryWriter`) | klein, schnell | nicht lesbar, Migration nur mit Versionsweichen im Lesecode, Fehler schwer zu finden | später möglich als zweiter `IStateWriter` (z. B. für Multiplayer-Neusynchronisierung), ohne Änderung an `SimState` |
| MessagePack, Protobuf (NuGet) | klein, schnell, Schemas | Fremdabhängigkeit im Kern (ADR 0004: keine NuGet-Pakete), Codegenerierung, Determinismus der Bibliothek müsste geprüft werden | abgelehnt |
| `JsonSerializer` per Reflexion über `SimState` | wenig Code | Feldreihenfolge nicht vertraglich zugesichert, polymorphe Befehle brauchen Attribute, zweite Feldliste neben dem Hash, `required`/`init` und private Felder umständlich | abgelehnt |
| Kein Zustand, nur Seed + Befehlsprotokoll (Event Sourcing) | winzig, ideal für Wiederholungen | Laden heißt alle Tage neu simulieren (bei 0,5 ms je Tag rund 27 s für 150 Jahre), jedes Regel-Update macht alte Stände unbrauchbar | als Spielstand abgelehnt; bleibt die Grundlage für Wiederholungen |

**Inhaltsdaten**

| Option | Ergebnis |
|---|---|
| Referenz über `ContentHash` + Schlüsseltabellen (Abgleich in Stufe 2) | **gewählt**: kleine Spielstände, Quellenkorrekturen ohne Wirkung, Inhaltsupdates später möglich |
| Simulationsrelevanten Katalog in den Spielstand kopieren | jeder Stand läuft mit „seiner“ Welt bitgleich weiter, aber Datenkorrekturen erreichen laufende Partien nie, und das Frontend müsste zwei Kataloge (Anzeige aktuell, Regeln alt) zusammenführen. Abgelehnt, bei offener Frage 12 neu bewerten |
| Nur `int`-Ids, keine Schlüssel | abgelehnt (Befund 6) |

**Befehlswarteschlange**

| Option | Ergebnis |
|---|---|
| In `SimState`, gespeichert und gehasht | **gewählt** |
| In `Simulation`, gespeichert, nicht gehasht | abgelehnt: Desyncs durch abweichende Warteschlangen fielen im Multiplayer erst Tage später auf |

**Hash und Spielstand**

| Option | Ergebnis |
|---|---|
| Eine Feldliste (`Write`) für beide | **gewählt**; einmaliger Wechsel der Referenzprüfsumme |
| Getrennte Listen, Gleichlauf nur per Test | abgelehnt: der Test kann nur prüfen, dass Felder vorkommen, nicht dass beide Listen dasselbe meinen |

## Folgen

- `ComputeHash()` liefert neue Werte; die Referenzprüfsumme in `LangzeitDeterminismTests` und `docs/qa/T02.md` wird
  einmal neu gesetzt (Grund: ADR 0006). Danach gilt wieder: Änderung nur bei bewusster Regeländerung.
- Die Skill-Regel „Neue Zustandsfelder in `ComputeHash()` aufnehmen“ wird zu „Neue Zustandsfelder in `Write`/`Read`
  aufnehmen und `SaveFormat.Version` erhöhen“.
- `Simulation` darf keinen eigenen Zustand mehr halten; Systeme mit internen Zwischenspeichern (künftig KI-Häuser,
  Wegesuche) bauen diese aus dem Zustand auf und haben `ValidateCaches()`.
- `Log` verliert seine Rolle als Spielinhalt. Tests, die heute auf `Log`-Texte prüfen (`CalendarTests`), prüfen künftig
  Ereignisse oder Chronik-Einträge.
- Neue Befehlstypen brauchen einen Typschlüssel und Codec-Einträge; das prüft der Review.
- Der Loader aus ADR 0004 muss je Typ die String-Id zu einer `int`-Id liefern (vorhanden: `Key` in den `*Def` und
  `TryGet*`). Die Id-Regel aus ADR 0004 (nur `a-z 0-9 -`) schließt `*` aus; dabei bleibt es.
- Ein Spielstand ist bis zur Stufe 2 an die exakten Inhaltsdaten gebunden. Während der Entwicklung, in der sich
  `data/` täglich ändert, sind Spielstände deshalb kurzlebig. Das ist gewollt, bis offene Frage 12 beantwortet ist.

## Umsetzungsliste

Reihenfolge: nach dem laufenden Loader-Auftrag (ADR 0004), damit nicht zwei Aufträge gleichzeitig `SimState` ändern.

| Nr. | Arbeit | zuständig |
|---|---|---|
| 1 | Befehlswarteschlange nach `SimState` (`PendingCommands`, `NextCommandSerial`, `Serial`), `Step()` nimmt vom Listenanfang | `sim-programmierer` |
| 2 | `IStateWriter`/`IStateReader`, `StateHasher : IStateWriter`, `SimState.Write/Read`, `Household.Write/Read`, `ComputeHash()` über `Write`, `StateSchema.Ausgenommen` | `sim-programmierer` |
| 3 | `CommandCodec` mit `VerkaufeGetreide` | `sim-programmierer` |
| 4 | `BecomeACount.Sim.Persistence`: `SaveFormat`, `JsonStateWriter`, JSON-Leser, Kopf, gzip-Erkennung, L-Codes, Stufe 1 des Inhaltsbezugs | `sim-programmierer` |
| 5 | `Log` als begrenzte Debug-Ausgabe; Platzhalter `Chronik` (leer) im Zustand, Ausgestaltung nach offener Frage 13 | `sim-programmierer` |
| 6 | Tests 1–6 und 8 aus Abschnitt 9; Referenzprüfsumme neu setzen; `docs/qa/T02.md` nachführen | `qa-tester` (Test 1 mit `sim-programmierer`) |
| 7 | Skill `determinismus` und Review-Checkliste anpassen (Folgen, zweiter Punkt) | Lead |
| 8 | Ticket „Speichern/Laden im Frontend“ (Abschnitt 10) schneiden | Lead → `godot-programmierer`, Lademenü `ui-programmierer` |
| 9 | Stufe 2 Inhaltsabgleich und Migrationskorpus, Meilenstein „erster externer Spieltest“ im Backlog | `sim-programmierer`, `qa-tester`; Entscheidung offene Frage 12 |
| 10 | Wiederholungsformat (Seed, Startoptionen, `ContentHash`, `kernVersion`, Befehlsprotokoll) | eigenes ADR, `sim-architekt`, vor dem Multiplayer |

Abnahme: `dotnet test sim` grün einschließlich T02-Roundtrip und Mehrpunkt-Roundtrip; Leistungswerte dokumentiert.
