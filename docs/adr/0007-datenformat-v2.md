# ADR 0007: Datenformat v2 – Stichjahr-Datensätze, Glossar, Hofämter, Anteile als Bruch, historische Angaben, Rechtsstand

Datum: 15.12.2026, überarbeitet 30.12.2026 · Status: **angenommen (30.12.2026, Frage 26) mit Ausnahme von Abschnitt 6
(Rechtsstand), der offen ist** · Ticket: Umsetzung siehe Abschnitt 9 ·
Bezug: ADR 0004 (Datenformat v1, gilt weiter, soweit hier nichts anderes steht; Nachtrag N14), ADR 0006 (Spielstand;
Nachtrag N10), offene Fragen 4, 5, 8, 15, 16, 17 (Antworten vom 13. und 15.12.2026), 24 (19.12.2026), 25, 26, 36
(30.12.2026), Skill `determinismus`

## Geltung: was angenommen ist und was nicht

| Teil | Status | Grundlage |
|---|---|---|
| Abschnitte 1, 2, 3, 5, 7 | **angenommen** | Frage 26 |
| Abschnitt 4, Hofämter mit Feld `amt` (Lösung für D053) | **angenommen**; Werteliste nach Befund des `historiker`; W012 statt D053 bei Mehrfachbesetzung ist Vorschlag des `sim-architekt` vom 30.12.2026 | Fragen 26, 29 |
| Abschnitt 4, Bezug `haus` für weitere Rechte | **Grundsatz angenommen**; die Auswahl (`vogtei`) ist Ausarbeitung des `sim-architekt` vom 30.12.2026 | Frage 25 |
| Abschnitt 4, Rechtsart `schirm`; Empfehlungen zu Vormundschaft und Geldrente | **Vorschlag, nicht entschieden** | Frage 52 |
| Abschnitt 8, Anteile als Bruch | **Grundsatz angenommen**; Schreibweise und Grenzen sind Ausarbeitung des `sim-architekt` vom 30.12.2026 | Frage 36 |
| Abschnitt 6, Rechtsstand: Trennung von der Stufe, Angabe an der Person, `dienstherr` an der Person | **Richtung entschieden** | Fragen 23, 24 |
| Abschnitt 6, Werteliste, `zensual`, `titel`, Wirkung auf Stufe 9 | **offen, nicht umsetzen** | Fragen 40, 41, 42, 43, 47 |

Die Annahme zu Frage 26 schließt die im Entwurf vom 15.12. stehende Werteliste `frei | unfrei` **nicht** ein: Ihr
widerspricht die Antwort zu Frage 24. Vom offenen Teil hängen außerdem ab: `PersonState.Rechtsstand`, die Codes W008,
W011 und S006 und die Glossar-Aufzählung `rechtsstand` in `fuer`. Alles Übrige ist davon unabhängig (Abschnitt 9).

## Kontext

Der Mensch hat mehrere Fragen zum Datenformat beantwortet. Zwei Antworten (8 und 36) sind brechende Änderungen nach
ADR 0004, Abschnitt 5. Sie werden mit den additiven in **einer** Formatversion gebündelt, damit es nur eine Migration
gibt:

| Frage | Antwort des Menschen | Wirkung auf das Format |
|---|---|---|
| 4 | Startwerte aus Spannen zufällig je Partie | keine; „vorläufig“ entfällt (ADR 0004, Abschnitt 7 angepasst) |
| 8 | mehrere Startjahre je Region, eigener Datensatz je Stichjahr | brechend: `stichjahr` wandert in die Hülle, Ids nur noch je Datensatz eindeutig |
| 16 | Glossar als eigene `art` | additiv: Arten `glossar` und `uebersetzungen` |
| 17 | `hofamt` bekommt Bezug auf ein Haus, Widersprüche gemeinsam klären | additiv: Bezug `haus`, Unterart `amt` |
| 15 | Todesjahre nach dem Stichjahr nicht bindend, im Kompendium richtigstellen | additiv: Feld `historischGestorben`; `historisch*` aus dem `ContentHash` |
| 25 | weitere Rechte mit Bezug `haus` vorsehen | additiv: Tabelle der erlaubten Bezüge, zunächst `vogtei` |
| 36 | Anteile als Bruch statt Promille | brechend: `anteil` ist ein Bruch |
| 5, 24 | Reichsministerialen sind `herr`; Rechtsstand getrennt von der Stufe, Werte nach Vorschlag des `historiker` | **offen** (Abschnitt 6); so geschnitten, dass es additiv nachgezogen werden kann |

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
    "fuer": ["stand:dienstmann"],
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
| `fuer` | nein | Aufzählungswerte des Kerns, die auf diesen Eintrag verlinken: `<aufzaehlung>:<json-wert>` mit `aufzaehlung` ∈ `stand`, `rechtsart`, `besitzform`, `ortstyp`, `stellung`, `hofamt`, `geldeinheit`; `rechtsstand` kommt additiv mit Abschnitt 6 dazu |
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

### 4. Rechte mit Bezug auf ein Haus: Hofämter und Klostervogtei (Fragen 17, 25, 52)

**Bezug.** Ein Recht hat genau **einen** Bezug: `ort`, `region` oder `haus` (bisher genau eines von `ort`/`region`).
`haus` heißt: Das Recht besteht gegenüber dem Haus als Ganzem (seinem Hof, seinen Leuten, seinem Besitz), nicht an
einem bestimmten Ort. Welcher Bezug erlaubt ist, legt **eine Tabelle je Rechtsart** im Loader fest:

| `art` | `ort` | `region` | `haus` | erlaubter `typ` des Bezugshauses |
|---|---|---|---|---|
| `hofamt` | nein | nein | **ja, einziger Bezug** | `reich`, `geistlich`, `geschlecht` |
| `vogtei` | ja | ja | **ja** | `geistlich` |
| alle übrigen 15 Arten | ja | ja | nein | – |

Beispiele: Reichstruchsess → `haus-reich`; Mainzer Truchsess → Haus des Erzbistums Mainz; Truchsess am Hof der Herren
von Münzenberg → `haus-muenzenberg`; Vogtei über ein Kloster mit Streubesitz → dessen Haus, etwa
`haus-fulda`. Fulda ist hier **nur Formatbeispiel**, kein Datensatz: Die Fuldaer Vogtei lag nach dem `historiker` nicht bei
Wetterauer Herren.

**Nicht jedes Kloster hat einen Vogt.** Zisterzienser beanspruchten Vogtfreiheit; eine Kirchenvogtei über Arnsburg wäre
falsch (`docs/historie/aufstieg-und-hausrechte.md`, Abschnitt 2.3). Der Loader kennt den Orden nicht und prüft das nicht; es
ist eine Regel für den `historiker`. Für solche Klöster ist `schirm` vorgeschlagen (unten).

**Warum von den vorhandenen Arten nur `vogtei` dazukommt.** Geprüft wurden alle 17 Werte von `RechtArt`. Eine Art bekommt den Bezug `haus` nur,
wenn (1) das Recht sich seinem Wesen nach auf eine Institution richtet, (2) der Bezug auf einen Ort oder eine Region die
Sache falsch oder nur in vielen Einzelrechten abbilden würde und (3) es Spiellogik dafür geben wird.

| Rechtsart | Ergebnis |
|---|---|
| `vogtei` | **ja.** Die Kirchenvogtei gilt der Institution. Als Ortsrecht müsste sie je Klosterdorf einzeln angelegt werden |
| `hochgericht`, `niedergericht` | nein. Das Gericht hängt am Ort oder Gebiet. Bei Klöstern **mit** Vogt übt dieser es für das ganze Haus aus (in `vogtei` enthalten); bei vogtfreien Klöstern bleibt es beim Ortsrecht |
| `patronat` | nein. Es haftet an einer Kirche, und die steht an einem Ort (auch Klöster und Stifte sind Orte) |
| `landvogtei` | nein. Bezug ist der Amtssprengel (`region`), nicht das Reich als Haus |
| `grundherrschaft`, `zehnt`, `muehlenbann`, `marktrecht`, `burg`, `burglehen`, `forst`, `wildbann`, `fischerei` | nein. Haften an Boden, Anlage oder Gebiet |
| `zoll`, `geleit` | nein. Haften an Straße, Ort oder Gebiet; Befreiungen und Personenschutz wären eigene Rechtsarten, ebenfalls ohne `haus`: Das befreite Haus ist **Inhaber**, Bezug bleiben Ort oder Region |

Weitere Einträge sind **additiv** (eine Tabellenzeile im Loader, Schema, Test; Formatversion bleibt), sobald die drei
Bedingungen erfüllt sind. Neue Rechtsarten, die sich an Personengruppen oder Institutionen richten, können `haus` von
Anfang an vorsehen.

**Abgrenzung `vogtei` am Ort und am Haus.** `ort` ist die Vogtei über genau diesen Ort, `haus` die über die geistliche
Institution mit allem, was keinen eigenen Vogt hat. Beide dürfen nebeneinander bestehen (Vogtei über ein Kloster, daneben eine
Ortsvogtei in einem Dorf mit Klosterbesitz). Welche im Spiel vorgeht, ist eine Spielregel (Frage 51; Vorschlag: die
Ortsvogtei).
Steht neben der Vogtei an einem Haus eine zweite an dessen `stammsitz`, ist das meist dieselbe Sache doppelt: **W010**
(Warnung).

**Unterart `amt`.** Pflicht bei `hofamt`, verboten sonst (D010 bzw. D017): `truchsess | marschall | kaemmerer |
schenk | kuechenmeister`. Das sind die Hofämter, die der `historiker` für 1250 belegt (Frage 29,
`docs/historie/grundhoerigkeit-hofaemter.md`, Abschnitt 1): die klassischen vier und der Küchenmeister (am Königshof seit
1209, auch in Fulda). Für spätere Stichjahre kommen additiv `hofmeister` (ab etwa 1275) und `jaegermeister` (ab etwa 1300)
in Frage; sie werden erst mit einem solchen Datensatz aufgenommen. Kanzler, Protonotar und Hofrichter gehören **nicht** in
`amt`: Es sind persönliche Kanzlei- bzw. Gerichtsämter, nicht lehnbar und nicht an ein Haus gebunden.

Begründung: Ohne Unterart verletzen zwei verschiedene Ämter am selben Hof die Anteilsregel D053, die je (`art`, Bezug)
summiert: Philipp I. von Falkenstein als Reichstruchsess (ganz) und ein anderer Reichskämmerer (ganz) ergäben an
`haus-reich` die Summe 2. Der Schlüssel von **D053** wird deshalb (`art`, `amt`, Bezug); **D054** verlangt zusätzlich
gleiches `amt` zwischen Recht und `oberrecht`. Eine eigene Rechtsart je Amt wurde verworfen: Die Ämter haben
dieselbe Spiellogik, und neue Rechtsarten sind Code- und Datenänderungen (ADR 0004).

**Mehrfachbesetzung.** Zwei Truchsessen am selben Hof sind historisch kein Datenfehler. D053 würde sie ablehnen: zwei
ganze Ämter mit gleichem Schlüssel ergeben 2. Anteile von je 1/2 wären eine falsche Aussage, denn jeder hat das volle Amt;
geteilt wird ein Hofamt nur in Gemeinherrschaft. Deshalb ist eine Summe über 1 **bei `hofamt`** kein Fehler, sondern
**W012** (Warnung „mehrfach besetzt oder doppelt angelegt?“); für alle anderen Arten bleibt es bei D053. Ein neues Feld
ist nicht nötig. D056 gilt auch bei Hofämtern unverändert als Fehler. Folgen für Abschnitt 8: Die Invariante „Summe höchstens
1“ gilt für Hofämter nicht (Teilung und Verkauf erhalten die Summe trotzdem), und Einkünfte eines Hofamts werden je Titel
berechnet (Betrag × Anteil, abgerundet), ohne gemeinsame Restverteilung.

**Form.** Ein auf Widerruf verliehenes Hofamt hat `form: amt`, ein erbliches (Erbhofamt) `form: lehen`. Ein Erbamt,
das ein Herr als Lehen eines Inhabers des Erzamts hält (Reichserbämter als Afterlehen der Kurfürsten, nach 1250
ausgebildet), ist mit `oberrecht` abbildbar; D054 passt ohne Änderung, weil `herr` (der Kurfürst) und Bezug (das Reich)
verschieden sein dürfen.

**Geprüfte Regeln:**

| Regel | Ergebnis |
|---|---|
| Schema „genau eines von `ort`/`region`“ (ADR 0004, Abschnitt 2; `recht.schema.json`) | wird zu „genau einer von `ort`/`region`/`haus`“ |
| **D010** | kein Bezug angegeben; bei `hofamt` nennt die Meldung `haus`. `amt` fehlt bei `hofamt` |
| **D017** | mehr als ein Bezug, oder Bezug für diese `art` nicht erlaubt (Meldung nennt die erlaubten). `amt` bei anderer `art` |
| **D041** | Ziel von `haus` ist kein `haus-*`, oder sein `typ` ist für diese `art` nicht erlaubt (Vogtei über ein Geschlecht, Hofamt an einer Stadt). Die Typprüfung braucht aufgelöste Verweise und läuft in Phase 6 |
| **D042** | neu auch: `inhaber` ist das Bezugshaus selbst. Ein Kloster ohne Vogt oder ein unbesetztes Hofamt hat keinen Eintrag. `herr` darf das Bezugshaus sein (ein Kloster belehnt seinen Vogt; das Reich vergibt sein Hofamt) |
| **D053** | Schlüssel (`art`, `amt`, Bezug); Bezug einschließlich seiner Art. **Widerspruch** bei mehreren Ämtern am selben Hof gelöst durch `amt`; dasselbe Amt mehrfach besetzt ist W012 statt D053. Vogtei am Haus und Vogtei am Ort sind verschiedene Bezüge und werden nicht zusammengezählt |
| **D054** | gleiche `art`, gleiches `amt`, gleicher Bezug, `inhaber` des Oberrechts = `herr`. Folge: Eine Untervogtei über **ein Dorf**, vergeben vom Vogt des ganzen Klosters, hat einen anderen Bezug und kann das Hausrecht nicht als `oberrecht` nennen. Sie wird als eigenes Recht mit `herr` = Obervogt angelegt. D054 wird dafür nicht gelockert, weil sonst D056 Anteile verschiedener Sachen vergliche. Ebenso die Kette über Ämter hinweg (1356: Küchenmeister unter dem Erztruchsess): `herr` = Pfalzgraf, kein `oberrecht`. Für 1250 ohne Folgen; braucht ein Datensatz nach 1356 die Kette ausdrücklich, ist eine Lockerung nur für `hofamt` additiv |
| **D056** (ADR 0004, N1) | Summe je `oberrecht`; durch D054 haben alle Beteiligten denselben Schlüssel, keine Änderung durch `haus` |
| `herr` Pflicht außer bei `eigen` | passt für Hofamt und Vogtei |
| D055, `RechteAnOrt` | unberührt. `RechteAnOrt` enthält **keine** Hausrechte: Die Vogtei über den klösterlichen Grundherrn eines Dorfes findet das Frontend über dessen Haus |

**Katalog.** Neu `ContentCatalog.RechteAnHaus(HausId)`: alle Rechte mit diesem Haus als **Bezug** (Hofämter und Vogteien),
nach Id sortiert; der Aufrufer unterscheidet nach `Art`. Es sind nicht die Rechte, die das Haus **innehat**; Inhaber
wechseln im Spiel und werden aus dem Zustand gelesen. `RechtDef` bekommt `HausId? Haus` und `Hofamt? Amt`, beide im
`ContentHash`.

**Im Spiel entstandene Rechte.** `RechtState` führt heute keinen Bezug. Bezug (`ort`, `region`, `haus`) und `amt` solcher
Rechte sind Teil von T18; die Tabelle der erlaubten Bezüge steht deshalb im Kern an einer Stelle, die Loader und
Simulation gemeinsam nutzen. Das gilt auch für den Zusammenhang Obervogt–Untervogt beim Heimfall (T27).

**VORSCHLAG (Frage 52, nicht entschieden): Rechtsart `schirm`.** Schutzherrschaft über eine geistliche Institution **ohne**
Gerichtsgewalt. Für Arnsburg vor 1250 mehrfach belegt (König, Abt von Hersfeld, Landgraf).

| Punkt | Vorschlag |
|---|---|
| Wert | `schirm`, `RechtArt.Schirm = 18` (hinten angehängt) |
| Bezug | nur `haus`, `typ: geistlich`; sonst D010, D017, D041 wie oben |
| Form | alle Formen; Beauftragte des Königs (Burggraf von Friedberg) `amt` mit `herr` = `haus-reich` |
| D042 | `inhaber` ist nicht das Kloster selbst |
| D053 | mehrere Schirmherren zugleich sind belegt, jeder mit vollem Schutz: wie bei `hofamt` **W012** statt D053 |
| D054, D056 | unverändert |
| Abgrenzung zu `vogtei` | `vogtei` schließt Gericht und dessen Einkünfte ein, `schirm` nicht. Beide am selben Haus sind erlaubt (Kloster mit Vogt und Königsschutz), keine Meldung |
| Spiellogik | Schutzpflicht, Einfluss, Ansehen; Gastung als mögliche Folge statt als eigene Art. Regeln: `game-designer` |

Eine Unterscheidung über ein Merkmal an `vogtei` („ohne Gericht“) wurde geprüft und nicht vorgeschlagen: Jedes System, das
Gerichtseinkünfte einer Vogtei berechnet, müsste das Merkmal kennen, und Spieltexte sprächen von einer Vogtei, wo keine war.
Zeitpunkt: Die Art ist additiv. Empfohlen ist sie **mit T20**, weil Arnsburg sie im Datensatz 1250 braucht (T22); T20 wartet
aber nicht auf die Antwort. Ohne Zustimmung bleibt der Schirm über Arnsburg in `anmerkung`, nicht als `vogtei`.

**EMPFEHLUNG (nicht entschieden): Vormundschaft** als Zustand des Hauses, nicht als Recht. Sie entsteht mit einem
unmündigen Oberhaupt, endet mit dessen Mündigkeit und wird in der Regel nicht geteilt oder gehandelt; als Recht bräuchte sie
Ausnahmen bei Anteil, Form und Erbgang. Denkbar ist ein Feld `Vormund` an `HausState`, in den Daten ein optionales Feld am
Haus. Die Einkünfte, die der Lehnsherr bis zur Mündigkeit zieht, hängen am einzelnen Lehen und sind davon getrennt. Gehört zu
T18 bzw. T28, nicht zu T20.

**EMPFEHLUNG (nicht entschieden): Geldrente (Manngeld)** später als eigene Rechtsart: Bezug `haus` (der Zahler), wenn die
Kammer zahlt, sonst `ort`. Sie braucht Betrag und Termin und hängt damit an den Pflichten und Forderungen (Frage 7, T25);
sinnvoll ab etwa 1280. Additiv, nicht in T20.

Judenschutz, Zoll- und Abgabenfreiheit und Öffnungsrecht brauchen nach dem `historiker` **keinen** Bezug `haus`, sondern `ort`
oder `region`; als neue Rechtsarten sind sie additiv und hier nicht vorgeschlagen.

Die Standesstufe 8 „Erbhofamt“ (GDD) kann sich auf ein Hofamt in Form `lehen` stützen; die Bedingung legt der
`game-designer` fest.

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

### 6. Rechtsstand neben der Standesstufe (Fragen 5, 23, 24) – OFFEN, nicht umsetzen

> Dieser Abschnitt ist **nicht** Teil der Annahme vom 30.12.2026. Er hält den Befund, die entschiedene Richtung und die
> offenen Punkte fest. Umsetzung erst nach den Antworten auf die Fragen 40, 42, 43 und 47 und einem Nachtrag hier.

**Befund.** Die Standesleiter (GDD) mischt zwei Dinge: eine erreichte Stufe (Besitz, Ämter, Burg, Konnubium) und die
persönliche Rechtsstellung. Die Daten 1250 enthalten schon heute mehrere Kombinationen:

| Haus | Stufe | rechtlich |
|---|---|---|
| Münzenberg, Falkenstein (Reichsministerialen) | `herr` | unfrei (Dienstherr Reich) |
| Hanau, Eppstein, Isenburg | `herr` | edelfrei |
| Trais (Münzenberger Ministerialen) | `ritter` | unfrei (Dienstherr Münzenberg) |

Adelheid von Münzenberg ist im edelfreien Haus Hanau verheiratet und bleibt bis zur Freilassung 1273
Reichsministerialin: Die Rechtsstellung ist **persönlich**, nicht Eigenschaft des Hauses.

**Entschiedene Richtung** (Antworten zu 23 und 24 vom 19.12.2026, `docs/historie/rechtsstand.md`):

- Rechtsstand und Stufe werden getrennt geführt; der Rechtsstand gehört zur **Person**, mit `dienstherr` an der Person.
- Die Werte folgen dem Vorschlag des `historiker`. Die Liste `frei | unfrei` aus dem Entwurf vom 15.12. ist damit
  **ersetzt**, ebenso dessen Regel, Edelfreiheit ergebe sich aus `frei` und einer Stufe ab `herr`.

**Offen** (Format und Zustand hängen daran):

| Frage | Offen ist | Wirkung auf das Format |
|---|---|---|
| 43 | genaue Werteliste (Vorschlag `historiker`: `eigenmann`, `zensual`, `ministerial`, `frei`, `edelfrei`) und ob `unfrei` nur abgeleitet wird | Aufzählung `Rechtsstand` in Daten und Zustand |
| 47 | ob `zensual` gebraucht wird | ein Wert mehr oder weniger; nachträglich additiv |
| 42 | ob das Haus ein Feld `titel` bekommt | optionales Feld am Haus; additiv |
| 40, 41 | Bedeutung von Stufe 9, Beschreibung der Stufen 1, 3, 8, 9 | keine Strukturänderung am Rechtsstand; siehe Restrisiko unten |
| 48 (erster Teil) | Startstand des Bauern, wieder offen | keine: ein Startwert, kein Format; beide Fälle brauchen nur Werte aus der Liste zu 43 |
| 44 | entschieden (30.12.2026): Grundhörigkeit hängt an der Leihe, nicht an der Person | betrifft Pflichten an Rechten (Frage 7), nicht diesen Abschnitt |

**Festlegung für den Schnitt von Format 2.** Der Rechtsstand wird, sobald er entschieden ist, **additiv** nachgezogen, ohne
Format 3:

- `rechtsstand` und `dienstherr` an der Person und ein Standardwert `rechtsstand` am Haus sind im Schema **optional** (nicht
  D010, wie im Entwurf). `dienstherr` am Haus gilt bis dahin unverändert wie in Format 1.
- Eine Person, deren Rechtsstand weder bei ihr noch bei ihrem Haus steht, meldet der Loader als **W011** (Warnung); ein
  Test verlangt, dass die ausgelieferten Daten kein W011 enthalten. Sobald der Zustand den Wert braucht, lehnt der
  `StartStateBuilder` das Fehlen mit **S006** (Fehler) ab.
- **W008** (Unfreier ohne bekannten `dienstherr`) bleibt reserviert; für welche Werte, hängt an Frage 43.
- Bis dahin kennt der Loader das Feld nicht (D011). Niemand trägt vorab Werte ein.

**Restrisiko.** Ändern die Antworten auf 40 und 41 die Bedeutung oder die Namen vorhandener `stand`-Werte, ist das nach
ADR 0004, Abschnitt 5 brechend. Heute benutzen die Daten nur `herr` und `ritter`; die in Frage stehenden Werte (`bauer`,
`dienstmann`, `erbhofamt`, `graf`) kommen nicht vor. Es wäre dann ein Versionssprung ohne inhaltliche Migration. Bis zur
Antwort trägt niemand diese vier Werte in `data/` ein.

**Bleibt aus dem Entwurf als Vorschlag** (mit der endgültigen Werteliste zu bestätigen): `Stand` bleibt die Stufe des
Hauses, Häuser oberhalb der Leiter haben `typ` `reich`/`geistlich` ohne Stand oder `stand: fuerst`; im Zustand steht der
Rechtsstand nur an `PersonState`, der eines Hauses ist der seines Oberhaupts (eine Quelle der Wahrheit).

### 7. Startwerte aus Spannen (Frage 4)

Endgültig: gleichverteilt je Partie aus dem abgeleiteten Strom (ADR 0004, Abschnitt 7; dort ist „vorläufig“
gestrichen). Gleicher Seed ergibt gleiche Startwerte; die Spanne bleibt im Katalog und darf angezeigt werden.

### 8. Anteile als Bruch (Frage 36)

**Befund.** `anteil` steht heute als Promille (1–1000) in `recht.schema.json`, `RawRecht`, `RechtDef.AnteilPromille`,
`ContentHasher`, `Validator` (D053, `int`-Summe > 1000), `StartStateBuilder` und `RechtState.AnteilPromille` (Feld
`anteilPromille` in `Write`/`Read`). Sechstel und Siebtel gehen darin nicht auf, und Teilungsfehler summieren sich.
Dieser Abschnitt regelt Daten, Katalog und Rechenregeln; Zustand und Spielstand regelt ADR 0006, Nachtrag N10.

**Bedeutung.** Der Anteil ist wie bisher ein Teil der **ganzen** Sache, auch bei Afterlehen (nicht ein Teil des Oberrechts).
Wahrscheinlichkeiten, Bußen und Zuschläge bleiben Promille.

**Daten.**

```json
"anteil": { "zaehler": 1, "nenner": 6 }
```

- Beide Felder Pflicht, Ganzzahlen, `1 ≤ zaehler ≤ nenner ≤ 1000`; sonst D010 bzw. D012. Fehlt `anteil`, gilt 1/1.
- Ungekürzte Angaben sind erlaubt (`3/6`, wenn die Quelle so zählt); der Loader kürzt. Katalog, Hash und Zustand kennen nur
  die gekürzte Form, 3/6 und 1/2 ergeben denselben `ContentHash`.
- Eine nackte Zahl (`"anteil": 500`) ist in Format 2 D012 mit dem Hinweis auf die Bruchform. Zwei Schreibweisen
  nebeneinander gibt es nicht.

**Kern.** Neuer Wertetyp in `BecomeACount.Sim.Core`; `RechtDef.Anteil` und `RechtState.Anteil` ersetzen `AnteilPromille`.

```csharp
/// <summary>Gekürzter Bruch, 0 &lt; Zaehler ≤ Nenner ≤ NennerMax. Nur Ganzzahlen; default(Bruch) ist ungültig.</summary>
public readonly record struct Bruch
{
    public const int NennerMax = 1_000_000_000;
    public static readonly Bruch Ganz;                                   // 1/1
    public int Zaehler { get; }
    public int Nenner { get; }
    /// <summary>Kürzt; falsch, wenn der Wert außerhalb (0, 1] oder der gekürzte Nenner über NennerMax liegt.</summary>
    public static bool TryCreate(long zaehler, long nenner, out Bruch wert);
    /// <summary>Teil teil von diesem Anteil (1/6 mal 1/3 = 1/18); falsch bei Nenner über NennerMax.</summary>
    public bool TryMal(Bruch teil, out Bruch ergebnis);
    /// <summary>Rest nach Abgabe eines Teils; falsch, wenn nichts bleibt oder der Nenner zu groß wird.</summary>
    public bool TryMinus(Bruch abgabe, out Bruch ergebnis);
    public int CompareTo(Bruch anderer);                                 // Kreuzprodukt in long, ohne Rundung
}
```

**Grenzen und Überlauf.**

- *Reine Teilung:* Der Nenner wächst höchstens um das Produkt der Erbenzahlen. Fünf Teilungen unter je zwölf Erben ergeben
  den Faktor 12⁵ = 248.832; mit dem größten Nenner aus den Daten (1000) sind das rund 2,5 × 10⁸, unter `NennerMax`.
- *Rechnen:* Weil Zähler und Nenner höchstens 10⁹ sind, passen Kreuzprodukte (≤ 10¹⁸) in `long` (9,2 × 10¹⁸). Erst
  multiplizieren, dann kürzen, dann die Grenze prüfen.
- *Zusammenlegen* ist der kritische Fall: Beim Addieren wächst der Nenner auf das kleinste gemeinsame Vielfache
  verschiedener Erbgänge. Darum werden Anteile im Zustand **nicht** verschmolzen: Wer einen zweiten Anteil kauft, hält
  zwei Titel (zwei `RechtState`). Seine Gesamtquote ist eine berechnete Größe.
- *Grenze erreicht:* `Try…` liefert falsch, es wird **nie** gerundet und nie eine Ausnahme im Tick geworfen. Das aufrufende
  System führt die Teilung oder den Teilverkauf dann nicht aus. Was stattdessen gilt (etwa ungeteilter Übergang mit
  Abfindung), ist eine Spielregel für T28 (Frage 50: ungeteilter
  Übergang an einen Erben mit Abfindung in Geld).
- Die praktische Grenze ist nicht der Überlauf, sondern die **Zahl der Titel**: Fünf Teilungen unter je acht Erben machen
  aus einem Recht 32.768 Titel. T28 braucht deshalb einen kleinsten zulässigen Anteil als Designwert
  (Frage 50, entschieden: 1/64 je Titel).

**Summenprüfung ohne Rundung.** Summen über mehrere Titel werden exakt mit `System.Numerics.BigInteger` gebildet (Ganzzahl,
deterministisch, kein Überlauf), nie als `Bruch`. Sie kommen nur beim Laden, in Tests, zu Ertragsterminen und bei seltenen
Entscheidungen (Mehrheit) vor, nicht täglich je Recht.

- **D053**: Summe über alle Rechte **ohne** `oberrecht` je (`art`, `amt`, Bezug) höchstens 1; bei `hofamt` W012
  statt Fehler (Abschnitt 4).
- **D056**: Summe der Rechte mit demselben `oberrecht` höchstens dessen Anteil.
- Damit ist der Vorschlag aus ADR 0004, N1 (T14) übernommen; sechsmal 1/6 ergibt genau 1. Eine Summe **unter** 1 ist
  erlaubt (Inhaber der anderen Hälfte unbekannt, wie beim Zehnt zu Hörgern) und erzeugt keine Meldung.
- Im Spiel gilt dieselbe Bedingung als Invariante: Teilung und Verkauf erhalten die Summe exakt. Ein Test prüft sie nach
  Langzeitläufen; das System zählt nicht bei jedem Tag nach.
- **Offen für T18:** Wird ein Oberrecht geteilt, an dem Afterlehen hängen, passt ein Afterlehen von 1/1 unter keinen der
  neuen Titel (D056). `oberrecht` nennt genau ein Recht, die Gemeinherrschaft als Lehnsherr besteht aber aus mehreren
  Titeln. `RechtState` führt heute kein `oberrecht`; T18 legt die Darstellung fest, bevor T28 Oberrechte teilt.

**Ertragsverteilung mit Rest.** Ein Ertrag *E* (Pfennig oder Scheffel, ganzzahlig, ≥ 0) eines Rechts wird auf seine
nutzungsberechtigten Titel verteilt. Wer das bei Afterlehen ist, legt die Spielregel fest; ein Oberrecht und sein Afterlehen
zählen nie zugleich.

1. Titel sortieren nach Rechtsträger (Art, dann Id), dann `RechtId`. Die Ordnung ist total.
2. Jeder erhält `E × Zaehler / Nenner`, abgerundet (Zwischenwert in `Int128`).
3. Verteilt wird insgesamt `S × E`, abgerundet, mit *S* = Summe der Anteile. Die Differenz zu Schritt 2 ist kleiner als die
   Zahl der Titel; sie geht einzeln an die ersten Titel der Sortierung.
4. Ist *S* < 1, bleibt der übrige Ertrag unverteilt (unbekannter Inhaber) und wird niemandem gutgeschrieben.

Beispiel: 100 Pfennig auf sechs Sechstel: je 16, Rest 4, die ersten vier Titel bekommen 17. Das folgt
`docs/design/erbfolge-ki-anforderungen.md` 4.1 („Rest nach Haus-Id“). Bei genau einem Titel 1/1 entfällt die Rechnung.

**Migration der Daten.** Das Migrationsskript setzt `n` Promille auf `n/1000`, gekürzt: exakt und ohne Deutung. Heute gibt es
genau einen Wert, 500 → 1/2 (`recht-zehnt-ober-hoergern-cranich`). Werte wie 333 oder 167 würden **nicht** zu 1/3 oder 1/6
geraten, sondern vom Skript gemeldet; das entscheidet der `historiker`. Der `ContentHash` enthält Zähler und Nenner statt
der Promille; er ändert sich durch Format 2 ohnehin.

## Folgen

- Alle Dateien in `data/` ändern Ort und Hülle; der `ContentHash` aller Daten ändert sich einmalig. Spielstände mit
  Daten werden unladbar (L021); das ist vor dem ersten externen Spieltest akzeptiert (Frage 12). Die T02-Referenz ohne
  Daten bleibt unberührt; Prüfsummen von Tests mit Wetterau-Daten werden neu gesetzt.
- Schemas: `common` (Hülle mit `stichjahr`, `sprache`; Id-Muster `begriff-`), `region` (ohne `stichjahr`), `person`
  (`historischGestorben`), `recht` (`haus`, `amt`, Bezugsregel je Art, `anteil` als Bruch), neu `glossar.schema.json` und
  `uebersetzungen.schema.json`. Der Schema-Gleichlauf-Test (ADR 0004, Folgen) deckt die neuen Aufzählungen
  (`Hofamt`, `kategorie`, `sprache`) und die Tabelle der erlaubten Bezüge ab.
- Neue Codes: D004, D005, D019, D031, D056, D057, D060, W005, W006, W007, W009, W010, W012. S004 entfällt (wird
  W007), S001 vereinfacht. Erst mit Abschnitt 6: W008, W011, S006.
- Neue Aufzählungen mit festen Werten ab 1: `Hofamt { Truchsess = 1, Marschall = 2, Kaemmerer = 3, Schenk = 4,
  Kuechenmeister = 5 }`, `GlossarKategorie`. Erst mit Abschnitt 6: `Rechtsstand`, der im Zustand steht (ADR 0006 N7: Fingerabdruck, Version).
- `SaveFormat.Version` steigt mit Format 2 (Bruch in `RechtState`, `stichjahr` im Kopf; ADR 0006, N10) und noch einmal mit
  dem Rechtsstand. Vor dem ersten externen Spieltest braucht keiner der Sprünge eine Migration.
- Andere Dokumente nennen Anteile noch in Promille und sind durch ihre Besitzer nachzuziehen: Skill `determinismus` und
  CLAUDE.md (Lead), `docs/design/pflichten-mahnwesen.md` 3.5.2 (Anteil bei Delegation) und `docs/design/chronik.md` (Art 40:
  Zähler und Nenner als zwei Werte) (`game-designer`).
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
| Frage 17: eigene Rechtsart je Hofamt | gleiche Spiellogik je Amt; Rechtsarten sind Code |
| Frage 15: `gestorben` beliebig, Builder schneidet ab | Bedeutung des Feldes hinge vom Stichjahr ab; Korrektur der Zukunft änderte den `ContentHash`; Systeme könnten `PersonDef.Gestorben` versehentlich lesen |
| Frage 25: Bezug `haus` für alle Rechtsarten freigeben | jede Angabe wäre auf zwei Arten möglich (Zehnt am Dorf oder am Haus), D053 fände Überbuchungen nicht mehr, und Systeme müssten Bezüge ohne Spiellogik behandeln |
| Frage 25: Kloster-Streubesitz als viele Ortsvogteien | mit jedem Gütererwerb des Klosters entstünde ein neues Recht; der Übergang der Vogtei wären viele Einzelübergänge |
| Frage 29: Zahl der Amtsstellen als eigenes Feld, damit D053 bei Hofämtern streng bleibt | neues Feld ohne Quellenangabe (die Stellenzahl eines Hofes ist selten belegt), nur für eine Prüfung |
| Frage 36: feste, gut teilbare Einheit (z. B. 1/5040) statt Bruch | vom Menschen als Bruch entschieden; jede feste Einheit scheitert an einer weiteren Teilung |
| Frage 36: Bruch als Text `"1/6"` | eigene Textsyntax mit eigenem Parser; das Objekt nutzt die vorhandenen Prüfungen, `spanne` und `betrag` sind ebenso gebaut |
| Frage 36: Bruch mit `BigInteger` im Zustand | unbegrenzt, aber variable Größe in Hash und Spielstand; die Grenze von 10⁹ reicht für reine Teilung |
| Schnitt: Format 2 erst nach allen Antworten zum Rechtsstand | blockiert Stichjahr, Glossar, Hofämter und Bruch ohne technischen Grund |
| Schnitt: Rechtsstand als Pflichtfeld in einem Format 3 | zweite Migration aller Dateien; optionales Feld mit W011 und S006 leistet dieselbe Prüfung |
| Frage 5: Rechtsstand nur aus `dienstherr` ableiten | Adelheid (unfrei im freien Haus) und Hörige ohne bekannten Herrn sind nicht abbildbar; die Angabe hätte keine eigene Herkunft |
| Frage 5: Rechtsstand je Haus im Zustand | Freilassung, Heirat und Vererbung wirken auf Personen; zwei Quellen derselben Angabe |

## 9. Umsetzung (Ticketvorschläge an den Lead)

**Schnitt.** Format 2 kann ohne Abschnitt 6 umgesetzt werden, ohne dass später eine zweite Migration nötig wird: Alles,
was vorhandene Daten bricht (`stichjahr` in der Hülle, `anteil` als Bruch, `gestorben` nur bis zum Stichjahr, `hofamt` nur
am Haus), ist entschieden. Der Rechtsstand kommt als
optionales Feld dazu (Abschnitt 6). Der `historiker` muss dafür später Werte eintragen, das müsste er in jedem Fall.

| Nr. | Inhalt | Agent | Startbar |
|---|---|---|---|
| a | Loader und Schemas Format 2 (Abschnitte 1–5, 8) mit D053/D056 (übernimmt T14), Migrationsskript, Umzug der Daten; `Bruch` im Kern, `RechtState.Anteil`, `stichjahr` im Spielstandkopf, `SaveFormat.Version` + 1 (ADR 0006, N10) | `sim-programmierer` | **ja** |
| b | Daten nachziehen: `historischGestorben`, Reichstruchsess als `hofamt`, Klostervogteien, soweit belegt (nicht über vogtfreie Klöster wie Arnsburg) | `historiker` | nach a |
| c | Glossar-Grundtext, zunächst ohne `fuer: rechtsstand:*` | `historiker` | nach a |
| d | englische Übersetzungen des Glossars | `ui-programmierer` | nach c |
| e | Bezug, `amt` und Bruch für im Spiel entstandene Rechte; erloschene Titel | in T18 | ja |
| f | Rechtsstand: Nachtrag zu Abschnitt 6, dann Loader, Schema, `PersonState.Rechtsstand`, S006, `SaveFormat.Version` + 1 | `sim-architekt`, `sim-programmierer` | nach Fragen 40, 42, 43, 47 |
| g | Werte für `rechtsstand` und `dienstherr` an Personen eintragen | `historiker` | nach f (Loader kennt die Felder), vor S006 |

`Bruch` und Spielstand gehören in a und nicht in ein eigenes Ticket: Sobald der Katalog Brüche führt, kann ein Zustand in
Promille sie nicht mehr verlustfrei übernehmen.

## Nachtrag 30.12.2026 (Annahme, Antworten auf Fragen 25, 26, 29, 36)

- Status und Abschnitt „Geltung“ ergänzt; Abschnitt 6 vom angenommenen Teil getrennt, `frei | unfrei` zurückgezogen.
- Abschnitt 4: Tabelle der erlaubten Bezüge je Rechtsart, `vogtei` mit Bezug `haus`, D042 und W010 ergänzt. Weitere
  Arten: Frage 52.
- Abschnitt 4, Frage 29: `kuechenmeister` als fünfter Wert von `amt`; Mehrfachbesetzung eines Hofamts ist W012 statt D053.
- Abschnitt 8 (Anteile als Bruch) neu; die Umsetzung rückt von 8 nach 9 und ist neu geschnitten.
- `rechtsstand` ist kein Pflichtfeld von Format 2 mehr; die im Entwurf vorgesehene Vorbelegung aus `dienstherr` durch das
  Migrationsskript entfällt.
- Abschnitt 4 nach dem Befund zu Frage 52 (`docs/historie/aufstieg-und-hausrechte.md`): Fulda nur Formatbeispiel, keine Vogtei
  über vogtfreie Klöster, Begründung zu den Gerichten berichtigt; `schirm`, Vormundschaft und Geldrente als Vorschlag bzw.
  Empfehlung, nicht entschieden. Antworten auf die Fragen 44 und 50 nachgetragen.
