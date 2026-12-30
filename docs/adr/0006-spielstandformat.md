# ADR 0006: Spielstandformat des Simulationskerns

Datum: 13.12.2026 · Status: angenommen (13.12.2026), präzisiert durch Nachträge vom 13.12.2026 (Umsetzung T13),
15.12.2026 (N9) und 30.12.2026 (N10) ·
Ticket: T02, T13 · Bezug: ADR 0002 (Simulationskern), ADR 0004 (Datenformat),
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
| Id-Zähler (`NextEventId`, `NextOrtId` … `NextRechtId`, `NextCommandSerial`) und Erzeugungszähler (`NextPersonErzeugung`, `NextRechtErzeugung`; Nachtrag N2) | ja | ja | ohne sie vergibt ein geladener Stand andere Ids bzw. Schlüssel |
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

Beispiel aus der Planung; den Stand der Umsetzung (Version 1) zeigt Nachtrag N4.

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
  dauerhaften Schlüssel `<präfix>-*<n>` (z. B. `person-*812`, `n` = Erzeugungsnummer aus einem eigenen Zähler, nicht
  die Id; Nachtrag N2). Der `*` ist nach ADR 0004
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
   im Spielstand verwendetes Inhaltsobjekt im neuen Katalog, wird abgelehnt (L032; offener Punkt, Nachtrag N8). Neue Inhaltsobjekte bekommen den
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
    public static void Write(Simulation sim, SaveMetadata meta, Stream output, bool compress = true,
        bool indented = false);                                   // Nachtrag N1; Katalog aus sim.Catalog
    public static SaveHeader ReadHeader(Stream input);            // nur Kopf, für das Lademenü; wirft SaveException (N1)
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
   Messung und Bewertung nach T13: Nachtrag N6.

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

## Nachträge 13.12.2026 (Umsetzung T13)

Präzisierungen nach Umsetzung und QA-Abnahme der Spielstände (`docs/qa/T13.md`, Abschnitte 4, 6 und 8; Code in
`sim/src/BecomeACount.Sim/Persistence/`, `Simulation.cs`, `World/SimState.cs`, `World/ContentState.cs`). Sie halten
fest, wie der Kern arbeitet. N1 bis N6 ändern keinen Grundsatz dieses ADR; N7 erweitert die Versionsregel aus
Abschnitt 6; N8 ist ein offener Punkt für Stufe 2. `SaveFormat.Version` bleibt 1.

### N1. Schnittstelle von `SaveFormat` und `Simulation`

- **`SaveFormat.Write(Simulation sim, SaveMetadata meta, Stream output, bool compress = true, bool indented = false)`.**
  `indented` ist die in Abschnitt 3 genannte Fehlersuch-Option. Eingerückte Ausgabe ist kein kanonischer Spielstand:
  Tests, Prüfsummen und Byte-Vergleiche verwenden sie nie. Der Leser akzeptiert sie (Leerraum ist für JSON bedeutungslos).
- **Der Katalog kommt aus der Simulation.** `Simulation` hat die Eigenschaft `Catalog` (unveränderlich, nicht im Spielstand)
  und den Konstruktor `new Simulation(SimState state, ContentCatalog? catalog = null)`. `Write` braucht den Katalog für die
  Schlüsseltabellen (String-Id je Inhaltsobjekt); `Read` übergibt den geladenen Katalog an die neue `Simulation`. Das ist
  die „Katalogreferenz“ aus Abschnitt 2, kein veränderlicher Zustand.
  Vorschlag (nicht umgesetzt, kleiner Auftrag an den `sim-programmierer`): Der Konstruktor prüft
  `state.ContentHash == (catalog?.ContentHash ?? 0)` und wirft sonst. Heute fiele ein falsch gepaarter Katalog erst beim
  Speichern (Schlüssel nicht bestimmbar) oder gar nicht auf (gleich lange Listen, falsche Schlüssel).
- **`Write` wirft, statt Teildaten zu schreiben:** `InvalidOperationException` während `Step()` (siehe unten) und wenn
  ein Objekt ohne Erzeugungsnummer keinen Katalogeintrag hat (Zustand nicht speicherbar). Schlüssel und Prüfsumme werden
  vor dem ersten Byte berechnet; bei einem Fehler bleibt `output` unberührt.
- **`ReadHeader(Stream)` wirft `SaveException`** mit `Code` und `JsonPath` (L001 nicht lesbar oder abgeschnitten, L002
  fremdes `format`, L003 neuere Version, L010 Kopf fehlt oder Feld ungültig). `Read` dagegen wirft nie, sondern liefert
  `SaveLoadResult` mit genau einer Diagnose. Grund für den Unterschied: Das Lademenü listet viele Dateien und zeigt je
  Datei entweder den Kopf oder einen Fehler; eine Ausnahme mit Code genügt dort. `ReadHeader` entpackt höchstens 64 KiB.
  `ReadHeader` prüft **nicht** gegen den Katalog (L020 bis L022). Das Lademenü kann `SaveHeader.ContentHash` selbst mit
  dem geladenen Katalog vergleichen und „passt nicht zu diesen Inhaltsdaten“ anzeigen, ohne den Stand zu laden.
- **`Simulation.IsStepping`** ist während `Step()` wahr (gesetzt in `try`/`finally`). `Write` wirft dann
  `InvalidOperationException`. Damit ist die Regel „gespeichert wird nur zwischen zwei `Step()`“ (Abschnitt 2) erzwungen,
  auch für Befehle und Systeme, die innerhalb von `Step()` laufen. `IsStepping` ist kein Zustand: Es ist zwischen zwei
  Schritten immer falsch und wird nicht gespeichert.

### N2. Erzeugungsnummern und Schlüssel `*n`

- Abschnitt 5 nannte `n` = Id bei der Erzeugung. Umgesetzt ist ein **eigener Erzeugungszähler je Typ**:
  `SimState.NextPersonErzeugung`, `SimState.NextRechtErzeugung` (beginnen bei 1, im Spielstand `naechstePersonErzeugung`,
  `naechsteRechtErzeugung`, im Hash). `PersonState.Erzeugung` und `RechtState.Erzeugung` sind 0 bei Inhaltsobjekten und
  sonst die Erzeugungsnummer; der Schlüssel lautet `person-*{Erzeugung}` bzw. `recht-*{Erzeugung}`.
- Grund: Nach einem Inhaltsabgleich (Stufe 2) verschieben sich die `int`-Ids. Würde `n` aus der Id genommen, bekäme ein
  danach geborenes Kind dieselbe Id wie ein früher geborenes vor dem Abgleich und damit denselben Schlüssel. Der
  Erzeugungszähler hängt nur von der Zahl der im Spiel erzeugten Objekte ab und wird vom Abgleich nie verändert.
- Erzeugt wird nur über **`SimState.ReservePerson()`** und **`SimState.ReserveRecht()`**: Sie liefern Id und
  Erzeugungsnummer zusammen und erhöhen beide Zähler. Ein System, das `NextPersonId` direkt hochzählt, erzeugt ein Objekt
  ohne Schlüssel; das Speichern scheitert dann (N1). Review-Regel: Neue Objekte nur über `Reserve*`.
- Prüfung beim Laden (L040): Erzeugungsnummern ungleich 0 steigen in Id-Reihenfolge streng an und liegen unter dem Zähler.
- **Lücke für künftige Typen:** `HausState` und `OrtState` haben noch keine Erzeugungsnummer (`ComputeKeys` übergibt 0).
  Ein im Spiel entstehendes Haus (Nebenlinie, offene Frage 19) oder ein neuer Ort (Rodung) ist damit heute nicht
  speicherbar. Wer das erste solche System baut, ergänzt `Erzeugung`, `NextHausErzeugung` bzw. `NextOrtErzeugung` und
  `ReserveHaus`/`ReserveOrt` nach demselben Muster (Formatänderung, Version + 1). Die Stammdaten solcher Objekte (Name,
  Typ, Region, Stammhaus), die bei Inhaltsobjekten nur im Katalog stehen, brauchen dann einen Platz im Zustand; das
  regelt ein eigenes ADR (siehe Empfehlung zu offener Frage 19).

### N3. Rechtsträger im Spielstand

Inhaber und Herr eines Rechts sind ein Haus oder eine Person (`Rechtstraeger`, ADR 0004). Geschrieben wird je Träger
zuerst die Art als Zahl, dann der Verweis passend zur Art:

| Feld | Inhalt |
|---|---|
| `inhaberArt` | `RechtstraegerArt` (1 Haus, 2 Person) |
| `inhaber` | `Ref` mit `RefKind.Haus` bzw. `RefKind.Person` je nach `inhaberArt` |
| `herrArt` | 0 = kein Herr (Eigen), sonst wie `inhaberArt` |
| `herr` | `Ref` passend zu `herrArt`; bei `herrArt` 0 muss er 0 sein (sonst L040) |

Die Art steht vor dem Verweis, weil der Leser die `RefKind` erst aus ihr kennt; die Feldreihenfolge ist damit bindend.
Es gibt bewusst **keine** `RefKind` „Rechtsträger“: Jeder Verweis bleibt eindeutig Haus oder Person und kann im
Inhaltsabgleich (Stufe 2) über die Schlüsseltabelle des richtigen Typs umgeschlüsselt werden.

### N4. Beispiel-JSON (Stand Version 1)

Gekürzt, eingerückt nur zur Lesbarkeit. Feldnamen und Reihenfolge wie in `SimState.Write`; die Schlüsseltabellen stehen
am Ende von `zustand`.

```json
{
  "format": "becomeacount-spielstand",
  "version": 1,
  "kopf": {
    "kernVersion": "0.1.0+cc10b31",
    "tick": 18250, "jahr": 1300, "tagImJahr": 1,
    "zustandHash": "AAEA04BA05274737",
    "inhalt": { "formatVersion": 1, "contentHash": "…", "regionen": ["region-wetterau"] },
    "frontend": { "slot": "Spielstand 3", "gespeichertUtc": "2026-12-13T18:04:00Z", "spielzeitSekunden": 41200 }
  },
  "zustand": {
    "partie": { "seed": "000000000000002A", "startjahr": 1250, "contentHash": "…", "heimatort": 31 },
    "tick": 18250, "datum": { "jahr": 1300, "tagImJahr": 1 },
    "zufall": "…",
    "naechsteEreignisId": 812, "naechsteBefehlsnummer": 67,
    "naechsteOrtId": 48, "naechsteHausId": 19, "naechstePersonId": 214, "naechsteRechtId": 96,
    "naechstePersonErzeugung": 42, "naechsteRechtErzeugung": 3,
    "befehle": [ { "nummer": 41, "typ": "verkaufe-getreide", "tick": 18615, "sequenz": 1,
                   "haushalt": 1, "scheffel": 20, "pfennigJeScheffel": 6 } ],
    "haushalte": [ { "id": 1, "name": "Familia des Spielers", "pfennig": 240, "…": "…" } ],
    "orte": [ { "id": 1, "einwohner": 112, "hufen": 24, "zustand": 1 } ],
    "haeuser": [ { "id": 1, "oberhaupt": 7, "stand": 7 } ],
    "personen": [
      { "id": 7, "erzeugung": 0, "geschlecht": 1, "geboren": 1228, "lebensstand": 2, "gestorben": 0,
        "haus": 1, "vater": 0, "mutter": 0, "residenz": 3, "stellung": 1, "ehepartner": [8] },
      { "id": 213, "erzeugung": 41, "geschlecht": 2, "geboren": 1299, "lebensstand": 2, "gestorben": 0,
        "haus": 4, "vater": 180, "mutter": 181, "residenz": 31, "stellung": 0, "ehepartner": [] } ],
    "rechte": [ { "id": 12, "erzeugung": 0, "inhaberArt": 1, "inhaber": 4, "herrArt": 1, "herr": 2,
                  "form": 2, "anteilPromille": 1000, "pfandsummePfennig": 0, "aktiv": true } ],
    "chronik": [ { "id": 1, "tick": 0, "typ": 1, "wert": 0 } ],
    "schluessel": {
      "orte": ["ort-…", "…"], "haeuser": ["haus-…", "…"],
      "personen": ["person-…", "…", "person-*41"], "rechte": ["recht-…", "…", "recht-*2"] }
  }
}
```

Abweichungen vom Planungsbeispiel in Abschnitt 3:

- `partie.chronikModus` gibt es **noch nicht** im Zustand. Kampagnenlänge, Chronik-Modus und Sterblichkeitsstufe kommen
  mit den Systemen, die sie lesen (jeweils Formatänderung, Version + 1). Heute enthält `partie` Seed, Startjahr,
  `contentHash` und `heimatort`.
- Neu: `naechsteOrtId` … `naechsteRechtId`, die Erzeugungszähler (N2), `orte`, `haeuser`, `personen`, `rechte`.
- `chronik` ist der Platzhalter `ChronikEintrag(Id, Tick, Typ, Wert)` aus Umsetzungsliste Nr. 5. Das Eintragsformat aus
  `docs/design/chronik.md` (Art, Kreis, Wichtigkeit, Bezüge, Werte) ersetzt ihn nach Entscheidung von offener Frage 13;
  das ist eine Formatänderung, vor dem ersten externen Spieltest ohne Migration erlaubt.
- `schluessel` enthält vier Tabellen (`orte`, `haeuser`, `personen`, `rechte`). Haushalte (Prototyp) haben keine
  Schlüsseltabelle; ihre Ids stammen nicht aus dem Katalog.

### N5. Zusätzliche Prüfungen und Grenzen beim Laden

- **Kopf gegen Zustand** (L040): `kopf.inhalt.contentHash` muss gleich `zustand.partie.contentHash` sein, Tick und
  Datum im Kopf gleich denen im Zustand. Sonst könnte ein bearbeiteter Kopf im Lademenü etwas anderes zeigen, als geladen wird.
- **`SaveFormat.MaxJsonBytes`** begrenzt die entpackte Größe (Schutz vor gzip-Bomben, L001). Festgelegt: **64 MiB**
  (umgesetzt von 256 MiB, Änderung läuft beim `sim-programmierer`; Designwert in `docs/design/werte.md`). Begründung:
  Ein Stand mit 20.000 Personen hat 4 MB JSON (N6), 64 MiB lassen das Sechzehnfache Luft. Weil der `MemoryStream`
  beim Wachsen verdoppelt, liegt die Spitze des Arbeitsspeichers bei einer Bombe etwa beim Zweieinhalbfachen der Grenze
  (QA maß bei 256 MiB eine Spitze von 628 MiB); bei 64 MiB sind es etwa 160 MiB. Wächst der echte Spielstand über ein
  Viertel der Grenze, wird sie angehoben (Messung in `docs/qa/`).
- **`Log`** ist auf `SimState.LogMaxZeilen` (1000) begrenzt (Umsetzungsliste Nr. 5) und steht in `StateSchema.Ausgenommen`.

### N6. Gemessene Leistung und Bewertung

Messung `docs/qa/T13.md`, Abschnitt 6: 20.004 Personen, 3.005 Rechte, 2.000 Chronik-Einträge (Mengengerüst dieses ADR).
Rechner: Ryzen 7 5800X3D, also **oberhalb** der Mittelklasse, auf die das Projekt zielt.

| Messung | Release | Budget | Bewertung |
|---|---|---|---|
| JSON roh / gzip | 4.079 KiB / 481 KiB | Datei unter 2 MB | eingehalten (Schätzung 5 MB / 1 MB lag zu hoch) |
| Schreiben (roh bzw. mit gzip) | etwa 60 ms bzw. 62–66 ms | unter 50 ms | um etwa 20 % überschritten |
| Laden (gzip) | etwa 160 ms | unter 150 ms | um etwa 7 % überschritten |
| `ComputeHash()` | 5–9 ms | – | unkritisch |

Bewertung:

- Die Überschreitung ist gering, aber auf Mittelklasse-Rechnern ist mit dem 1,5- bis 2-fachen zu rechnen (Schreiben
  etwa 100 ms, Laden etwa 250–300 ms). Release ist nicht schneller als Debug; die Zeit liegt in Framework-Code
  (JSON, gzip, Allokation), nicht in unserer Logik.
- **Laden** ist unkritisch für das Spielgefühl (Ladebildschirm), **Schreiben** nicht: Das Schreiben des Zustands läuft
  synchron zwischen zwei `Step()` und hält das Spiel an. Bei Autosave zu Neujahr wären 100 ms ein sichtbarer Ruck.
- Das Budget bleibt **unverändert** (50 ms / 150 ms, Release, Mengengerüst); der Leistungstest behält den Faktor 3 gegen
  Flackern. Die Überschreitung wird angenommen, bis folgende Maßnahmen umgesetzt sind (eigenes Ticket, in dieser
  Reihenfolge, je mit Messung):
  1. Frontend: `Write(..., compress: false)` in einen `MemoryStream` auf dem Hauptthread, gzip und Schreiben auf die
     Platte im Hintergrund (wie Abschnitt 10). Das nimmt gzip aus der Pause.
  2. `Read`: das JSON nur einmal parsen. Heute parst `PeekVersion` das ganze Dokument, danach `JsonDocument.Parse` ein
     zweites Mal (bei Migration ein drittes). Die Version wie in `ReadHeader` mit `Utf8JsonReader` aus dem Anfang lesen;
     `MemoryStream.ToArray` durch `TryGetBuffer` ersetzen.
  3. `Write`: Puffer des `Utf8JsonWriter` vorab bemessen (Größe des letzten Standes), Schlüsseltabellen ohne
     Zwischenlisten schreiben.
  4. Erst wenn das nicht reicht: binärer `IStateWriter` (Alternative aus Abschnitt „Format“), JSON bleibt für Fehlersuche.

### N7. Neue Aufzählungswerte sind Formatänderungen (Chronik, Regel 10)

`docs/design/chronik.md`, Regel 10, schlägt vor, dass jede neue `ChronikArt` oder `ChronikRolle` die Formatversion
erhöht. **Bestätigt und verallgemeinert:**

- **Jeder neue Wert einer Aufzählung, die im Spielstand steht** (alle über `IStateWriter.Enum` geschriebenen, z. B.
  `Stand`, `Lebensstand`, `Besitzform`, `RechtstraegerArt`, künftig `ChronikArt`, `ChronikRolle`, und `RefKind`), ist
  eine Änderung des Spielstandformats: `SaveFormat.Version` + 1.
- Die Migration dazu ist die **Identität** (`node => node`). Sie ist trotzdem Pflicht (ab dem ersten externen
  Spieltest), weil die Kette lückenlos sein muss.
- Zahlenwerte werden **nie** neu vergeben oder entfernt. Ein nicht mehr erzeugter Wert bleibt definiert (als veraltet
  kommentiert), damit alte Spielstände lesbar bleiben.
- Aufzählungen werden mit `IStateReader.Enum`/`EnumOrNull` gelesen, nie als nackte Zahl. Der Leser lehnt nicht
  definierte Werte mit L010 ab. Der Chronik-Platzhalter schreibt `typ` heute als `int`; das endgültige Format schreibt
  `art` und `rolle` als Aufzählung.

Begründung:

- Ohne Versionssprung lädt ein älterer Build einen neueren Stand bis zum ersten unbekannten Wert und meldet dann L010
  „Wert nicht definiert“ – eine irreführende Meldung („beschädigt“), wo L003 („aus neuerem Build“) richtig wäre. Mit
  Versionssprung lehnt er sauber und vor dem Lesen ab.
- Überspringen unbekannter Chronik-Einträge (vorwärtskompatibel) ist ausgeschlossen: Die Chronik ist im Hash, ein
  gekürzter Zustand ergäbe L050, und Teilladen verbietet Abschnitt 7.
- Kosten: eine Zeile in `Migrations` je neuer Art. Versionen sind ganze Zahlen; viele Sprünge schaden nicht.

Alternative betrachtet: eigene Unterversion nur für Aufzählungen (`chronikVersion`). Abgelehnt: zwei Versionsnummern
für eine Datei, ohne Gewinn, weil jede Unterversion wieder Ablehnung oder Migration bräuchte.

**Wächter:** Der Strukturfingerabdruck (Abschnitt 6) sieht neue Aufzählungswerte heute nicht, weil sie den Feldtyp
nicht ändern. Auftrag an `sim-programmierer`/`qa-tester`: Der Fingerabdruck umfasst zusätzlich Name und alle definierten
Zahlenwerte jeder Aufzählung, die im Zustand geschrieben wird (Liste `StateSchema.Aufzaehlungen` im Kern, der Test prüft
per Reflexion, dass jede über `Enum` geschriebene Aufzählung darin steht). Dann erzwingt der `StrukturWaechterTests`
den Versionssprung wie bei neuen Feldern. Ergänzung des Skills `determinismus` (Muster „Neue Zustandsfelder“): neue
Aufzählungswerte gleichstellen (Lead).

### N8. Offener Punkt für Stufe 2: L032 bei entfernten Inhaltseinträgen

Abschnitt 5 lehnt in Stufe 2 ab, wenn ein „im Spielstand verwendetes“ Inhaltsobjekt im neuen Katalog fehlt (L032).
Nach der Umsetzung ist **jedes** Inhaltsobjekt der Typen Ort, Haus, Person und Recht verwendet, weil der Zustand für
jedes ein Zustandsobjekt führt (Index = Id − 1). Folge: Entfernt der `historiker` nach dem ersten externen Spieltest
einen einzigen Eintrag aus `data/` (Doppelung zusammengelegt, Person als unhistorisch erkannt, Recht falsch zugeordnet),
wird **jeder** Spielstand mit L032 abgelehnt. Das widerspricht dem Zweck von Stufe 2 (offene Frage 12, Antwort b).

Optionen, vor Umsetzung von Stufe 2 zu entscheiden (Umsetzungsliste Nr. 9):

| Option | Wirkung |
|---|---|
| a. L032 streng wie beschlossen | einfach; jede Entfernung bricht alle Stände |
| b. Ersatzliste in `data/`: entfernte Id → Ersatz-Id (`ersetztDurch`), gepflegt vom `historiker` | Doppelungen und Umbenennungen werden umgeschlüsselt; echte Entfernungen bleiben ein Problem |
| c. „Unbenutzt“ eng fassen: Ein entferntes Objekt ist nur dann ein Fehler, wenn ein anderes Zustandsobjekt, ein Befehl oder die Chronik darauf verweist oder sein Zustand vom Startzustand abweicht; sonst fällt es still weg | die meisten Korrekturen (ungenutzte Orte, Personen entfernter Häuser) gehen durch |
| d. Ids werden nach dem ersten externen Spieltest nie gelöscht, nur stillgelegt (`entfernt: true` in `data/`, Loader nimmt den Eintrag nicht ins Spiel, aber in die Schlüsselauflösung) | robust, aber Altlasten in `data/` und eine Ausnahme in ADR 0004 |

Vorläufige Empfehlung: b und c zusammen; d nur, falls sich zeigt, dass entfernte, aber verwiesene Objekte häufig sind.
Zusammenhang: Offene Frage 20 (Personen nie entfernen) und `chronik.md` Regel 8 vergrößern die Menge der verwiesenen
Objekte, weil auch Verstorbene und Chronik-Bezüge auf Inhaltsobjekte zeigen. Die Entscheidung wird als Nachtrag zu
diesem ADR festgehalten, wenn Stufe 2 geschnitten wird.

## Nachtrag 15.12.2026

### N9. Personen werden nie aus dem Zustand entfernt (offene Frage 20)

Entschieden (Antwort des Menschen auf Frage 20): Verstorbene Personen bleiben im Zustand, auch die entfernter Häuser.
Kein System löscht ein `PersonState`. Gründe:

1. Das Mengengerüst (Kontext) rechnet die Toten schon ein; gemessen ergeben 20.000 Personen 481 KiB Datei, im Budget
   von 2 MB (N6). Die Zeitüberschreitung beim Schreiben liegt im JSON-Framework und wird über die Maßnahmen in N6
   behoben, nicht über weniger Personen.
2. Erbrecht, Stammbaum, Ebenbürtigkeit und Ehehindernisse folgen den Ketten `vater`/`mutter`/`ehepartner` über Tote
   hinweg (Erbtochter, Ganerbschaft, Kinder erster Ehe, Rückfall von Mannlehen). Eine gelöschte Person unterbricht sie.
3. Personen-Ids sind lückenlos (Index = Id − 1, L040). Löschen bräuchte Lücken oder Nachschlagetabellen.
4. Chronik (`docs/design/chronik.md`, Regel 8) und Inhaltsabgleich (N8) werden einfacher, wenn nichts verschwindet.

Die Menge wird an der Quelle begrenzt: Entfernte, vereinfacht simulierte Häuser (GDD) erzeugen nur erbrelevante
Personen (Oberhaupt, Ehepartner, erbfähige Kinder) als `PersonState`. Nach dem ersten 150-Jahre-Lauf mit echten
Systemen wird gemessen (T19); erst bei mehr als dem Doppelten des Mengengerüsts folgt ein neues ADR (etwa eine
verdichtete Archivform unter gleicher Id). Keine Änderung an Format oder `SaveFormat.Version`.

## Nachtrag 30.12.2026 (Frage 36, Annahme ADR 0007)

### N10. Anteile als Bruch im Zustand, Stichjahr im Kopf

Rechenregeln, Grenzen und Ertragsverteilung: ADR 0007, Abschnitt 8. Hier steht nur, was Spielstand und Hash betrifft.

- **Feld.** `RechtState.Anteil` (`Bruch`) ersetzt `AnteilPromille`. Geschrieben werden an derselben Stelle zwei
  Ganzzahlen, `anteilZaehler` und `anteilNenner`, statt `anteilPromille`. Beide gehen in den Hash ein.
- **Kanonische Form.** Gespeichert wird nur gekürzt; sonst hätten gleiche Zustände verschiedene Prüfsummen. `Read` kürzt
  nicht stillschweigend, sondern lehnt ab: `1 ≤ zaehler ≤ nenner ≤ Bruch.NennerMax` und größter gemeinsamer Teiler 1,
  sonst **L040**. `Write` weist ein nicht gesetztes `default(Bruch)` (0/0) ab.
- **Keine Verschmelzung, keine Löschung.** `Rechte` ist lückenlos nach Id (Index = Id − 1). Eine Teilung verkleinert den
  vorhandenen Titel und legt die übrigen über `ReserveRecht()` an; ein Kauf ändert den Inhaber eines Titels. Zwei Titel
  desselben Inhabers bleiben zwei Titel. Ob ein Titel erlöschen kann und wie er dann im Zustand steht, regelt T18 (`Aktiv`
  bedeutet heute nur „`seit` erreicht“).
- **Kopf.** `kopf.inhalt.stichjahr` (`SaveHeader.Stichjahr`, ADR 0007, Abschnitt 2) kommt im selben Schritt dazu. Es muss
  gleich `zustand.partie.startjahr` sein, sonst L040; ohne Inhaltsdaten (`contentHash` 0) steht dort 0.
- **Version.** Zusammen **ein** Sprung von `SaveFormat.Version` und ein neuer `StructureFingerprint`. Kommt vorher ein
  anderer Sprung (T25), zählt dieser darauf weiter.
- **Migration.** Vor dem ersten externen Spieltest keine (Abschnitt 6); alte Stände scheitern ohnehin an der
  Inhaltsformatversion (L020). Die Umrechnung wäre exakt möglich (`p/1000`, gekürzt), das Stichjahr ist das Startjahr.
- **Prüfsummen.** Die T02-Referenz läuft ohne Inhaltsdaten und damit mit leerer Rechteliste; sie ändert sich durch den
  Bruch nicht. Prüfsummen von Tests mit Wetterau-Daten werden neu gesetzt.
- **Pflichttests.** Rundlauf mit 1/6; ungekürzter Bruch, 0/1, 7/6 und zu großer Nenner ergeben L040; der Hash-Test ändert
  Zähler und Nenner einzeln; sechsmal 1/6 besteht die Summenprüfung.

Das Beispiel in N4 (`"anteilPromille": 1000`) zeigt Version 1 und bleibt unverändert.
