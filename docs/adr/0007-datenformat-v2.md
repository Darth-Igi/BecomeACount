# ADR 0007: Datenformat v2 – Stichjahr-Datensätze, Glossar, Hofämter, Rechtsstand, historische Angaben

Datum: 15.12.2026 · Status: vorgeschlagen · Ticket: Umsetzung siehe Abschnitt 8 ·
Bezug: ADR 0004 (Datenformat v1, gilt weiter, soweit hier nichts anderes steht), ADR 0006 (Spielstand),
offene Fragen 4, 5, 8, 15, 16, 17 (Antworten des Menschen vom 13. und 15.12.2026), Skill `determinismus`

## Kontext

Der Mensch hat sechs Fragen zum Datenformat beantwortet. Drei davon sind brechende Änderungen nach ADR 0004,
Abschnitt 5 (neues Pflichtfeld, geänderte Bedeutung). Sie werden in **einer** Formatversion gebündelt, damit es nur
eine Migration gibt:

| Frage | Antwort des Menschen | Wirkung auf das Format |
|---|---|---|
| 4 | Startwerte aus Spannen zufällig je Partie | keine; „vorläufig“ entfällt (ADR 0004, Abschnitt 7 angepasst) |
| 8 | mehrere Startjahre je Region, eigener Datensatz je Stichjahr | brechend: `stichjahr` wandert in die Hülle, Ids nur noch je Datensatz eindeutig |
| 16 | Glossar als eigene `art` | additiv: Arten `glossar` und `uebersetzungen` |
| 17 | `hofamt` bekommt Bezug auf ein Haus, Widersprüche gemeinsam klären | additiv: Bezug `haus`, Unterart `amt` |
| 15 | Todesjahre nach dem Stichjahr nicht bindend, im Kompendium richtigstellen | additiv: Feld `historischGestorben`; `historisch*` aus dem `ContentHash` |
| 5 | Reichsministerialen sind `herr`; Häuser oberhalb der Leiter über `typ` bzw. `fuerst` | brechend: Pflichtfeld `rechtsstand` (frei/unfrei) bei Geschlechtern |

## Entscheidung

### 1. Formatversion 2

`ContentLoader.FormatVersion = 2`. Ein Migrationsskript unter `tools/` setzt alle Dateien in `data/` im selben Commit
auf v2 (ADR 0004, Abschnitt 5). Version-1-Dateien lehnt der Loader mit D002 ab. Alle Regeln aus ADR 0004 (Ids,
Herkunft, Werte ohne Gleitkomma, Meldungen, Determinismus) gelten unverändert weiter, soweit unten nichts anderes steht.

### 2. Ein Datensatz je Stichjahr (Frage 8)

**Begriff.** Ein *Stichjahr-Datensatz* beschreibt die Welt zu genau einem Jahr: Regionen, Orte, Häuser, Personen und
Rechte so, wie sie zu diesem Jahr bestanden. Eine Partie lädt genau einen Datensatz; ihr Startjahr ist sein Stichjahr.

**Hülle.** Dateien der Arten `regionen`, `orte`, `haeuser`, `personen`, `rechte` (künftig auch `startpunkte` und
`ereignisse`) tragen das Stichjahr in der Hülle. Dateien der Arten `glossar` und `uebersetzungen` sind *zeitlos* und
tragen keines.

```json
{ "$schema": "../../../schema/ort.schema.json", "format": 2, "stichjahr": 1250, "art": "orte", "eintraege": [ … ] }
```

- Das Feld `stichjahr` im Regionseintrag entfällt; die Hülle ist die einzige Stelle (keine zwei Quellen derselben
  Angabe). `RegionDef.Stichjahr` entfällt, dafür `ContentCatalog.Stichjahr`.
- Wertebereich 1200–1500. Fehlt `stichjahr` bei einer zeitgebundenen Art oder steht es bei einer zeitlosen: **D004**.

**Ablage (Konvention, keine Prüfung, wie ADR 0004 N5):**

```
data/
  schema/
  glossar/                         zeitlos, historiker
    glossar.json                   art glossar (deutscher Grundtext)
  uebersetzungen/<sprache>/        zeitlos, ui-programmierer (Abschnitt 3)
    glossar.json                   art uebersetzungen, sprache en
  allgemein/<stichjahr>/           regionsübergreifend (Reich, Erzbistümer) zum Stichjahr
    haeuser.json  personen.json  rechte.json
  regionen/<region>/<stichjahr>/   eine Region zu einem Stichjahr
    region.json  orte.json  haeuser.json  personen.json  rechte.json
```

Heute also `data/allgemein/1250/haeuser.json` und `data/regionen/wetterau/1250/*.json`. Maßgeblich ist das Feld
`stichjahr` der Hülle, nie der Ordnername.

**Ids.** Ids sind innerhalb eines Datensatzes (einschließlich der zeitlosen Dateien) eindeutig (D030). **Dieselbe Id in
zwei Datensätzen bezeichnet denselben historischen Gegenstand**: `ort-trais` 1250 und 1300 ist dasselbe Dorf,
`person-philipp-2-falkenstein` derselbe Mann. Eine Id darf in einem späteren Datensatz nicht für etwas anderes
verwendet werden. So bleiben Glossar, Kompendium, Übersetzungen und Spielstand-Schlüssel über Startjahre hinweg
gültig. Doppelte Angaben in mehreren Datensätzen (etwa die Koordinaten eines Ortes) sind gewollt; jeder Datensatz ist
für sich vollständig.

**Laden.**

```csharp
public static class ContentLoader
{
    public const int FormatVersion = 2;
    /// <summary>Stichjahre, für die Datensätze vorliegen; liest nur die Hüllen. Aufsteigend sortiert.</summary>
    public static ImmutableArray<int> ListStichjahre(IDataSource source);
    /// <summary>Lädt die zeitlosen Dateien und alle Dateien mit diesem Stichjahr. Andere Stichjahre werden nur auf
    /// gültige Hülle geprüft (D001–D004), ihre Einträge nicht gelesen.</summary>
    public static DataLoadResult Load(IDataSource source, int stichjahr, DataLoadOptions? options = null);
    public static ContentCatalog LoadOrThrow(IDataSource source, int stichjahr, DataLoadOptions? options = null);
    /// <summary>Lädt jeden Datensatz einzeln und prüft sie gegeneinander (Querprüfung, D060/W009). Für Tests und CI.</summary>
    public static DataLoadResult ValidateAll(IDataSource source, DataLoadOptions? options = null);
}
```

- Ein Datensatz, der eine Region nicht enthält, bietet sie zu diesem Startjahr nicht an. Welche Regionen ein Start
  braucht, legt das ADR für `startpunkte` fest; der Startpunkt trägt dann dasselbe Hüllen-Stichjahr.
- **S001** prüft nur noch `StartOptions.Startjahr == catalog.Stichjahr` (Schutz gegen falsch kombinierte Aufrufe).
- **`ContentHash`** umfasst `Stichjahr` und nur den geladenen Datensatz. Ein neuer Datensatz für 1300 ändert die
  Spielstände von 1250 nicht.
- **Querprüfung** (`ValidateAll`, nicht beim normalen Laden): Dieselbe Person in zwei Datensätzen muss gleiches
  `geschlecht`, `vater`, `mutter` und gleichen `geboren.wert` haben (**D060**, Fehler: Geburt und Abstammung hängen
  nicht vom Stichjahr ab). Abweichende Koordinaten oder abweichender Ortstyp derselben Ort-Id sind **W009** (Warnung;
  eine Stadterhebung ist legitim, eine abweichende Lage meist ein vergessener Nachtrag). Steht `historischGestorben`
  im früheren Datensatz, muss `gestorben` im späteren denselben `wert` haben (**W009**).
- Ein Werkzeug `tools/` „Datensatz für neues Stichjahr anlegen“ (kopiert einen Datensatz und setzt die Hülle) ist
  nützlich, aber nicht Teil dieses ADR.

**Spielstand (ADR 0006).** Das Frontend muss vor dem Laden eines Spielstands wissen, welchen Datensatz es laden soll.
Der Kopf bekommt dafür `inhalt.stichjahr` (`SaveHeader.Stichjahr`); Änderung des Spielstandformats, `SaveFormat.Version`
+ 1. Ablauf: `ReadHeader` → `ContentLoader.Load(source, header.Stichjahr)` → `SaveFormat.Read`.

### 3. Glossar und Übersetzungen (Frage 16)

**Art `glossar`** (zeitlos, Grundtext Deutsch, schreibt der `historiker`). Präfix der Ids: `begriff-`.

```json
{ "$schema": "../schema/glossar.schema.json", "format": 2, "art": "glossar", "eintraege": [ {
    "id": "begriff-ministeriale",
    "begriff": "Ministeriale",
    "formen": ["Ministerialen", "Ministerialer", "Dienstmann", "Dienstmannen"],
    "kategorie": "stand",
    "kurz": "Unfreier Dienstmann eines Herrn, der Burgen, Ämter und Lehen erhält.",
    "text": "…",
    "fuer": ["stand:dienstmann", "rechtsstand:unfrei"],
    "siehe": ["begriff-lehen", "begriff-dienstrecht"],
    "fassung": 1,
    "quelle": "belegt", "nachweis": [ { "art": "lexikon", "titel": "…" } ] } ] }
```

| Feld | Pflicht | Bedeutung |
|---|---|---|
| `id` | ja | `begriff-<name>` |
| `begriff` | ja | Stichwort, wie es im Glossar steht (Kurztext) |
| `formen` | nein | weitere Schreibweisen und Beugungen, an denen das Frontend den Begriff in Texten erkennt und verlinkt |
| `kategorie` | ja | `stand`, `recht`, `besitz`, `gericht`, `kirche`, `geld`, `mass`, `krieg`, `wirtschaft`, `alltag` (additiv erweiterbar) |
| `kurz` | ja | ein bis zwei Sätze für Tooltip und Ratgeber, höchstens 240 Zeichen |
| `text` | ja | ausführliche Erklärung, Keim des späteren Kompendiums (GDD) |
| `fuer` | nein | Aufzählungswerte des Kerns, die auf diesen Eintrag verlinken: `<aufzaehlung>:<json-wert>` mit `aufzaehlung` ∈ `stand`, `rechtsstand`, `rechtsart`, `besitzform`, `ortstyp`, `stellung`, `hofamt`, `geldeinheit` |
| `siehe` | nein | Verweise auf andere `begriff-*` |
| `fassung` | ja | ganze Zahl ≥ 1; der `historiker` erhöht sie, wenn sich der Inhalt ändert (nicht bei Tippfehlern) |
| Herkunft | ja | `quelle`, `nachweis`, `anmerkung` wie ADR 0004, Abschnitt 3 |

Prüfungen: Struktur und Herkunft wie bei allen Arten; `siehe` → D040/D041/D042; `fuer` mit unbekannter Aufzählung
oder unbekanntem Wert → D012; derselbe `fuer`-Wert in zwei Einträgen → **D057** (das Frontend braucht einen
eindeutigen Eintrag je Aufzählungswert); W004 (Anachronismen) gilt auch hier. Das Glossar verweist **nicht** auf Orte,
Häuser, Personen oder Rechte, weil diese je Stichjahr verschieden sein können und das Glossar zeitlos ist.

**Art `uebersetzungen`** (zeitlos, schreibt der `ui-programmierer`). Die Hülle trägt `sprache` (`en`; weitere Sprachen
additiv; fehlt oder ungültig: **D005**). Ein Eintrag übersetzt die Anzeigefelder eines Ziels:

```json
{ "format": 2, "art": "uebersetzungen", "sprache": "en", "eintraege": [ {
    "ziel": "begriff-ministeriale", "fassung": 1,
    "begriff": "Ministeriale", "formen": ["ministeriales", "ministerialis"],
    "kurz": "Unfree retainer of a lord who receives castles, offices and fiefs.", "text": "…" } ] }
```

- `ziel` ist Pflicht und muss existieren (D040). In Format 2 sind nur `begriff-*` erlaubt (D041); die Art ist
  bewusst allgemein benannt, damit später Anzeigetexte anderer Arten (Beschreibungen von Orten) ohne neue Art folgen
  können (ADR 0004, Folgen: „Übersetzungen von Anzeigetexten“).
- Erlaubte Felder je Zieltyp: für `begriff-*` genau `begriff`, `formen`, `kurz`, `text` (+ optional `anmerkung` als
  Arbeitsnotiz). Keine Herkunft: Eine Übersetzung behauptet nichts Neues, die Herkunft steht im Grundtext.
- Fachbegriffe bleiben im Englischen im Original (GDD, Abschnitt Sprache); `begriff` darf gleich dem deutschen sein.
- Zwei Einträge mit gleichem `ziel` in derselben Sprache: **D031** (Fehler).
- **W005**: Glossareintrag ohne Übersetzung in einer Sprache, für die mindestens eine `uebersetzungen`-Datei existiert.
  **W006**: Übersetzung mit `fassung` kleiner als die des Grundtexts (veraltet). `fassung` größer als im Grundtext:
  D012. Damit blockiert ein neuer Begriff des `historiker` nie den Build, und veraltete Übersetzungen fallen auf.

**Zusammenarbeit:** Der `historiker` schreibt nur `data/glossar/`, der `ui-programmierer` nur
`data/uebersetzungen/`. Keine Datei hat zwei Besitzer (CLAUDE.md, „Zwei Agenten bearbeiten nie gleichzeitig dieselbe
Datei“). Die W005/W006-Liste aus `dotnet test sim` bzw. einem Lauf des Loaders ist die Arbeitsliste des
`ui-programmierer`. Oberflächentexte (Knöpfe, Menüs) bleiben in `game/ui/i18n/`; das Glossar ist Inhalt, kein
Oberflächentext. Die Besitzregel für `data/uebersetzungen/` muss der Lead in CLAUDE.md eintragen.

**Kern und Hash:** `ContentCatalog.Glossar` (`ImmutableArray<BegriffDef>`, nach Key sortiert) und
`ContentCatalog.Uebersetzung(string sprache, string ziel)` für das Frontend. Glossar und Übersetzungen gehen **nicht**
in den `ContentHash` und nicht in den Zustand; kein System liest sie. Eine Glossarkorrektur berührt keinen Spielstand.

### 4. Hofämter: Bezug auf ein Haus (Frage 17)

**Bezug.** Ein Recht hat genau **einen** Bezug: `ort`, `region` oder `haus` (bisher genau eines von `ort`/`region`).
Welcher Bezug erlaubt ist, legt eine Tabelle je Rechtsart im Loader fest:

| `art` | erlaubter Bezug |
|---|---|
| `hofamt` | nur `haus` |
| alle anderen | `ort` oder `region` wie bisher |

Bezug fehlt: D010. Mehr als ein Bezug oder unerlaubter Bezug: D017. Ziel von `haus` ist ein Haus mit `typ`
`reich`, `geistlich` oder `geschlecht`, nicht `stadt` (D041). Beispiele: Reichstruchsess → `haus-reich`; Mainzer
Truchsess → Haus des Erzbistums Mainz; Truchsess am Hof der Herren von Münzenberg → `haus-muenzenberg`.

**Unterart `amt`.** Pflicht bei `hofamt`, verboten sonst (D010 bzw. D017): `truchsess | marschall | kaemmerer |
schenk` (die vier Hofämter an Königs- und Fürstenhöfen; weitere Werte additiv, `historiker` prüft die Liste).

Begründung: Ohne Unterart verletzen zwei verschiedene Ämter am selben Hof die Anteilsregel D053, die je (`art`, Bezug)
summiert: Philipp I. von Falkenstein als Reichstruchsess (1000 Promille) und ein anderer Reichskämmerer (1000) ergäben
2000 Promille an `haus-reich`. Der Schlüssel von **D053 und D056** wird deshalb (`art`, `amt`, Bezug); **D054**
verlangt zusätzlich gleiches `amt` zwischen Recht und `oberrecht`. Eine eigene Rechtsart je Amt wurde verworfen:
Die vier Ämter haben dieselbe Spiellogik, und neue Rechtsarten sind Code- und Datenänderungen (ADR 0004).

**Form.** Ein auf Widerruf verliehenes Hofamt hat `form: amt`, ein erbliches (Erbhofamt) `form: lehen`. Ein Erbamt,
das ein Herr als Lehen eines Inhabers des Erzamts hält (Reichserbämter als Afterlehen der Kurfürsten, nach 1250
ausgebildet), ist mit `oberrecht` abbildbar; D054 passt ohne Änderung, weil `herr` (der Kurfürst) und Bezug (das Reich)
verschieden sein dürfen.

**Geprüfte Regeln auf Widersprüche:**

| Regel | Ergebnis |
|---|---|
| Schema „genau eines von `ort`/`region`“ (ADR 0004, Abschnitt 2; `recht.schema.json`) | wird zu „genau einer von `ort`/`region`/`haus`“; kein Widerspruch, Verallgemeinerung |
| D053/D056 Anteilssumme je (`art`, Bezug) | **Widerspruch** bei mehreren Ämtern am selben Hof; gelöst durch `amt` (oben) |
| D054 `oberrecht` gleiche Art und gleicher Bezug, `inhaber` = `herr` | passt; zusätzlich gleiches `amt` |
| `herr` Pflicht außer bei `eigen` | passt: Herr eines Hofamts ist der Hof oder der Inhaber des übergeordneten Amts |
| D055, `RechteAnOrt` | unberührt; neu `ContentCatalog.RechteAnHaus(HausId)` (Hofämter eines Hofes, nach Id) |
| Rechte im Spiel erzeugt (`RechtState`) | `RechtState` führt heute keinen Bezug; der Bezug im Spiel entstandener Rechte (einschließlich `haus` und `amt`) ist Teil von T18 („Im Spiel entstehende Objekte“) |
| Standesstufe 8 „Erbhofamt“ (GDD) | Format liefert die Angabe (Hofamt in Form `lehen`); die Bedingung der Stufe legt der `game-designer` fest |

Bewusst **nicht** entschieden (neue offene Frage, trägt der Lead in `docs/design/offene-fragen.md` ein): ob weitere Rechtsarten ohne Ort einen Haus-Bezug bekommen,
etwa die Schutzvogtei über ein Kloster mit Streubesitz (`vogtei` mit Bezug `haus-fulda` statt eines Ortes). Die
Tabelle oben ist dafür die einzige Stelle; eine Erweiterung ist additiv.

### 5. Historische Angaben nach dem Stichjahr (Frage 15)

Grundsatz (ADR 0004 N9, T15): Ein Datensatz beschreibt den Stand zum Stichjahr; ab Spielstart entwickelt sich die
Welt frei. Was danach historisch geschah, ist **Kompendium-Wissen**: Es darf in den Daten stehen, kommt aber nie in
den Zustand.

1. **Felder mit dem Präfix `historisch`** sind Kompendium-Angaben. Vorbild ist das bestehende Feld
   `siedlung.historischWuestAb` (Ort). Neu: **`historischGestorben`** (Person, `jahresangabe`).
   - `gestorben` gilt nur für Tode bis einschließlich Stichjahr. `gestorben.wert > stichjahr`: **D019** („in
     `historischGestorben` eintragen“). `historischGestorben.wert ≤ stichjahr`: D019 („in `gestorben` eintragen“).
     Beide zugleich: D017. `historischGestorben` vor `geboren`: D052.
   - Das Todesjahr Ulrichs II. von Münzenberg (1255) steht damit als `historischGestorben` im Datensatz 1250 und als
     `gestorben` in einem späteren Datensatz. Die Notlösung „gestorben bewusst nicht gesetzt“ in `anmerkung` entfällt.
2. **Katalog:** `PersonDef.HistorischGestorben`, `OrtDef.HistorischWuestAb`. Beide gehen **nicht** in den
   `ContentHash` (Änderung gegenüber v1 für `historischWuestAb`): Eine Korrektur historischer Zukunft berührt keinen
   Spielstand. Kein System liest ein `historisch*`-Feld; nur Frontend (Kompendium, Tooltip „historisch:“) darf es
   anzeigen. Das ist die Review-Regel aus dem Skill `determinismus`, hier auf Feldebene festgelegt.
3. **Noch nicht Geborene und spätere Rechte gehören nicht in den Datensatz.** Eine Person mit `geboren > stichjahr`
   und ein Recht mit `seit > stichjahr` würden im Zustand `Ungeboren` bzw. inaktiv bleiben, weil kein System sie aus
   dem Jahr heraus wirksam macht (T15); sie sind totes Gewicht. Der Loader kennt jetzt das Stichjahr und meldet beides
   als **W007** (Warnung); S004 entfällt dafür. Beispiel: Hanaus Mainzer Truchsessenamt 1269 gehört nicht in den
   Datensatz 1250, sondern in einen späteren oder ins Kompendium.
4. **Größere historische Abläufe** (Münzenberger Erbfall 1255, Anteilskäufe Falkensteins 1256/1272/1286, Pest 1349)
   sind Kompendium-Einträge, keine Ereignisse (Antwort auf Frage 10). Ihr Format legt das ADR zum Kompendium fest (GDD:
   „optional, später“). Bis dahin hält der `historiker` sie in `docs/historie/` fest. Es wird **keine** Art reserviert:
   Reservierte Arten sind eine Ausnahme von „Tippfehler nie still ignorieren“ (ADR 0004 N6) und sollen nicht ohne Bedarf
   wachsen.

### 6. Rechtsstand neben der Standesstufe (Frage 5)

**Befund.** Die Standesleiter (GDD) mischt zwei Dinge: eine erreichte Stufe (Besitz, Ämter, Burg, Konnubium) und die
persönliche Rechtsstellung. Die Daten 1250 enthalten schon heute alle Kombinationen:

| Haus | Stufe | rechtlich |
|---|---|---|
| Münzenberg, Falkenstein (Reichsministerialen) | `herr` | unfrei (Dienstherr Reich) |
| Hanau, Eppstein, Isenburg | `herr` | frei (edelfrei) |
| Trais (Münzenberger Ministerialen) | `ritter` | unfrei (Dienstherr Münzenberg) |

Das GDD knüpft Regeln an die Rechtsstellung, nicht an die Stufe: „Heirat nur mit Erlaubnis des Herrn“ (unfrei),
Startrolle „unfreier Ministerialer“, Konnubium mit Grafenhäusern (Stufe 8) und Ebenbürtigkeit. Adelheid von
Münzenberg ist im edelfreien Haus Hanau verheiratet und bleibt bis zur Freilassung 1273 Reichsministerialin: Die
Rechtsstellung ist **persönlich**, nicht Eigenschaft des Hauses. Die Antwort „Reichsministerialen sind `herr`“ ist
deshalb nur mit einem getrennten Rechtsstand widerspruchsfrei.

**Entscheidung.**

- `Stand` bleibt die Stufe der Leiter (Haus, unverändert). Häuser oberhalb der Leiter: `typ` `reich`/`geistlich`
  ohne Stand, weltliche Fürsten `stand: fuerst` (Antwort des Menschen, bestätigt).
- Neu **`rechtsstand`**: `frei | unfrei`. Edelfreiheit ist keine dritte Stufe, sondern ergibt sich aus `frei` und
  einer Stufe ab `herr`; ein freier Bauer ist `frei` und `bauer`. Zwei Werte genügen; weitere wären additiv.
- **Haus** (Daten): `rechtsstand` Pflicht bei `typ: geschlecht` (D010), verboten sonst (D017). Er ist der Standardwert
  für die Personen des Hauses. `dienstherr` ist der Herr der Unfreien (Dienstherr der Ministerialen, Leibherr der
  Hörigen); `dienstherr` bei `frei`: D017; `unfrei` ohne `dienstherr`: **W008** (Herr unbekannt, erlaubt).
- **Person** (Daten): `rechtsstand` optional, überschreibt den Wert des Hauses (Adelheid: `unfrei` im Haus Hanau).
  Personen ohne Haus brauchen ihn (D010).
- **Zustand:** `PersonState.Rechtsstand` (Aufzählung `Rechtsstand { Frei = 1, Unfrei = 2 }`, nach ADR 0006 N7 mit
  festen Werten). Der Rechtsstand eines Hauses wird im Zustand **nicht** gespeichert, sondern ist der seines
  Oberhaupts (eine Quelle der Wahrheit; Freilassung, Ergebung und Heirat wirken auf Personen). `HausState.Stand` bleibt.
- **Nicht** Teil dieses ADR (Spielregeln, `game-designer`): Vererbung bei ungleicher Ehe („Kind folgt der ärgeren
  Hand“ oder Regel des Dienstherrn), Freilassung als Handlung oder Ereignis, ob Stufe 9 (Graf, Sieg) `frei`
  voraussetzt, ob der Bauer-Start frei oder hörig ist.

**Migration v1 → v2:** `rechtsstand` wird für jedes Geschlecht aus `dienstherr` vorbelegt (vorhanden → `unfrei`,
sonst `frei`); der `historiker` prüft die Werte im selben Auftrag (Frage 5 liegt ohnehin bei ihm). Personen ohne Haus
(heute zwei) setzt er von Hand.

### 7. Startwerte aus Spannen (Frage 4)

Endgültig: gleichverteilt je Partie aus dem abgeleiteten Strom (ADR 0004, Abschnitt 7; dort ist „vorläufig“
gestrichen). Gleicher Seed ergibt gleiche Startwerte; die Spanne bleibt im Katalog und darf angezeigt werden.

## Folgen

- Alle Dateien in `data/` ändern Ort und Hülle; der `ContentHash` aller Daten ändert sich einmalig. Spielstände mit
  Daten werden unladbar (L021); das ist vor dem ersten externen Spieltest akzeptiert (Frage 12). Die T02-Referenz ohne
  Daten bleibt unberührt; Prüfsummen von Tests mit Wetterau-Daten werden neu gesetzt.
- Schemas: `common` (Hülle mit `stichjahr`, `sprache`; Id-Muster `begriff-`), `region` (ohne `stichjahr`), `haus`
  (`rechtsstand`), `person` (`rechtsstand`, `historischGestorben`), `recht` (`haus`, `amt`, Bezugsregel), neu
  `glossar.schema.json` und `uebersetzungen.schema.json`. Der Schema-Gleichlauf-Test (ADR 0004, Folgen) deckt die neuen
  Aufzählungen ab (`Hofamt`, `Rechtsstand`, `kategorie`, `sprache`).
- Neue Codes: D004, D005, D019, D031, D057, D060, W005–W009. S004 entfällt (wird W007), S001 vereinfacht.
- Neue Aufzählungen mit festen Werten ab 1: `Hofamt { Truchsess = 1, Marschall = 2, Kaemmerer = 3, Schenk = 4 }`,
  `Rechtsstand { Frei = 1, Unfrei = 2 }`, `GlossarKategorie`. `Rechtsstand` steht im Zustand (ADR 0006 N7:
  Fingerabdruck, Version).
- Der Lead trägt in CLAUDE.md die Besitzregel für `data/uebersetzungen/` (ui-programmierer) und `data/glossar/`
  (historiker) ein und gibt dem `historiker` den Agentenauftrag „`data/glossar.json`“ auf `data/glossar/glossar.json`
  um.
- Das Godot-Frontend lädt Daten künftig mit Stichjahr; die `IDataSource` für `res://` ist davon nicht betroffen.

## Betrachtete Alternativen

| Alternative | Verworfen, weil |
|---|---|
| Frage 8: ein Datensatz mit `seit`/`bis` je Angabe, Startzustand gefiltert | vom Menschen abgelehnt; zudem jede Angabe zeitabhängig, Filterlogik in Loader und Builder, und jede Ergänzung für 1300 ändert den `ContentHash` der Partien von 1250 |
| Frage 8: Stichjahr aus dem Ordnernamen | widerspricht ADR 0004 N5 (Loader liest nichts aus Pfaden) |
| Frage 8: Ids mit Jahr (`ort-trais-1250`) | zerreißt Glossar-, Kompendium- und Spielstandbezüge zwischen Startjahren |
| Frage 16: englischer Text im selben Eintrag wie der deutsche | zwei Agenten in einer Datei; jede Übersetzung wäre eine Änderung am Quellendatensatz |
| Frage 16: Glossar in den CSV-Übersetzungen von `game/ui/i18n/` | keine Herkunft, keine Prüfung durch den Loader, lange Texte in CSV, Inhalt im Frontend statt in `data/` |
| Frage 17: eigene Rechtsart je Hofamt | gleiche Spiellogik viermal; Rechtsarten sind Code |
| Frage 15: `gestorben` beliebig, Builder schneidet ab | Bedeutung des Feldes hinge vom Stichjahr ab; Korrektur der Zukunft änderte den `ContentHash`; Systeme könnten `PersonDef.Gestorben` versehentlich lesen |
| Frage 5: Rechtsstand nur aus `dienstherr` ableiten | Adelheid (unfrei im freien Haus) und Hörige ohne bekannten Herrn sind nicht abbildbar; die Angabe hätte keine eigene Herkunft |
| Frage 5: Rechtsstand je Haus im Zustand | Freilassung, Heirat und Vererbung wirken auf Personen; zwei Quellen derselben Angabe |

## 8. Umsetzung (Ticketvorschläge an den Lead)

| Nr. | Inhalt | Agent |
|---|---|---|
| a | Loader und Schemas Format 2 (Abschnitte 2–6), Migrationsskript, Daten umziehen | `sim-programmierer` (Code, Skript), `historiker` (Prüfung `rechtsstand`, Umtrag `historischGestorben`) |
| b | `PersonState.Rechtsstand`, Spielstandkopf `stichjahr`, `SaveFormat.Version` + 1 | `sim-programmierer` |
| c | Glossar-Grundtext | `historiker` (nach a) |
| d | englische Übersetzungen des Glossars | `ui-programmierer` (nach c) |
| e | Bezug und `amt` für im Spiel entstandene Rechte | in T18 |
