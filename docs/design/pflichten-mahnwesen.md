# Pflichten, Mahnwesen, Verweigern und Aushandeln

Stand: 30.12.2026 (Fragen 30, 32, 33, 36 eingearbeitet; 31 als Vorschlag) · Status: designed (T25 bis T27) · Bezug: GDD „Rechte, Pflichten, Stand und Ansehen“ (Pflichten,
Stufenleiter), „Zeit, Karten und Darstellung“ (Anwesenheit), „Familia“ (Verwalter, Frauen als Oberhaupt), „Kampf und
Fehde“ (Fehdeverfahren); Antwort des Menschen auf offene Frage 3 (13.12.2026). Ersetzt das Prototyp-Mahnwesen aus T01
(`Simulation.Zinstermin`, `Simulation.Mahnwesen`, `Mahnstufe`, `MahnWerte`).

## 1. Ziel

Jede Pflicht (Zins, Naturalabgabe, Kriegsdienst, Burghut, Fron, Erscheinen) läuft über dieselbe Stufenleiter von der
Mahnung bis zur Fehde. Ob, wann und wie geleistet wird, ist eine **Entscheidung**: Das Oberhaupt entscheidet selbst, aus der
Ferne über Boten; ohne Anweisung entscheidet der Verwalter nach Leitlinie. Pflichten lassen sich an eigene
Lehnsnehmer weitergeben, und wer seine Pflicht bewusst verweigert, testet die Macht seines Herrn.

Bezug zu den GDD-Leitlinien:

- **Aufstieg über Rechte:** Pflichten hängen an Rechten. Die Strafe am Ende der Leiter ist der Verlust des Rechts, nicht
  bloß Geld.
- **Anwesenheit zählt:** Aushandeln (Stundung, Ablösung, Minderung, Vergleich) gelingt dem Oberhaupt vor Ort am besten. Ein
  Gesandter darf es auch, mit schlechteren Aussichten. Anweisungen aus der Ferne brauchen einen Boten und damit Zeit.
- **Mehrere Wege:** Verweigern ist ein Weg. Gegen einen schwachen Herrn kann ein Recht behauptet werden, gegen einen
  starken kostet es das Lehen.
- **Der nächste Standesschritt:** Droht der Entzug eines Rechts, zeigt das Spiel, welche Standesbedingung damit wegfiele.

## 2. Begriffe

| Begriff | Bedeutung | Im Kern |
|---|---|---|
| Pflicht | dauerhafte Verpflichtung eines Schuldners gegenüber einem Gläubiger, meist an einem Recht | `PflichtState` |
| Forderung | eine einzelne fällige Leistung aus einer Pflicht (z. B. „Zins Martini 1253“), mit eigener Stufe und Frist | `ForderungState` |
| Schuldner | Haus, das leisten muss (Lehnsnehmer, Pächter, Höriger) | Haus |
| Gläubiger | Haus, dem geleistet wird (Lehnsherr, Grundherr, Vertragspartner) | Haus |
| Leistungsort | Ort, an dem geleistet bzw. verhandelt wird; Vorgabe ist der Stammsitz des Gläubigers | Ort |
| Delegation | Weitergabe einer Pflicht (ganz oder anteilig) an einen eigenen Lehnsnehmer | neue Pflicht mit `delegiertVon` |
| Leitlinie | Vorgabe an den Verwalter, wie er Forderungen behandelt | Aufzählung je Haus, Ausnahmen je Gläubiger |
| Gunst | wie ein Haus zu einem anderen steht, −1000 bis +1000 | `Gunst(von → zu)` |

Die Leiter (GDD, verfeinert durch die Antwort auf Frage 3): **Mahnung → Buße → Klage → Drohung mit Lehnsentzug →
Lehnsentzug → Fehde zur Durchsetzung**. Vorschlag für die GDD-Formulierung in `gdd-vorschlaege.md`.

## 3. Regeln

### 3.1 Pflichten

1. Eine Pflicht hat: `id`, `schuldner` (Haus), `glaeubiger` (Haus), `recht` (Recht, an dem sie hängt, oder 0),
   `art` (`PflichtArt`), `menge` (ganzzahlig, Einheit je Art, Tabelle 3.1.3), `termin` (Tag im Jahr) **oder**
   `anlass` (ereignisgesteuert, z. B. Aufgebot zur Heerfahrt, Hoftag), `leistungsort` (Ort), `delegiertVon` (Pflicht
   oder 0), `delegationen` (Liste, Abschnitt 3.5).
2. **Unabhängig von Frage 7:** Diese Spezifikation legt nicht fest, *woher* Pflichten kommen (je Recht in den Daten oder
   aus Rechtsart und Besitzform abgeleitet). Sie verlangt nur, dass beim Spielstart und bei jedem Rechtsübergang
   (Belehnung, Kauf, Erbe, Heimfall) eine Funktion `PflichtQuelle` die Pflichten eines Rechts erzeugt oder entfernt.
   Bis Frage 7 entschieden ist, erzeugt sie nur die Zinspflicht des Startbauern (heute `Household.ZinsPfennig`).
   **Abhängigkeit:** Hängt eine Pflicht nach Frage 7 nicht an einem Recht, sondern am Lehnsverhältnis insgesamt
   (Herr–Mann), muss Regel 3.3.9 festlegen, welches Recht entzogen wird (Vorschlag: das ertragreichste Lehen dieses
   Herrn; der Spieler als Gläubiger wählt selbst).
3. Pflichtarten:

   | `PflichtArt` | Wert | Einheit von `menge` | nachholbar | delegierbar | Erfüllung |
   |---|---|---|---|---|---|
   | `Geld` | 1 | Pfennig | ja | ja | Pfennig vom Schuldner an den Gläubiger |
   | `Naturalien` | 2 | Scheffel Getreide | ja | ja | Scheffel vom Schuldner an den Gläubiger |
   | `Kriegsdienst` | 3 | Mann für die Dauer des Aufgebots | nein | ja | Aufgebot stellt Männer (System Fehde/Aufgebot) |
   | `Burghut` | 4 | Mann je Spieljahr auf der Burg | nein | ja | Burgmann anwesend (System Burg) |
   | `Fron` | 5 | Arbeitstage | nein | ja | Arbeitskräfte aus dem Pool |
   | `Erscheinen` | 6 | – (1) | nein | nein | Oberhaupt (oder Lehnsträger) am Leistungsort zum Termin |

   Für den Prototyp werden nur `Geld` und `Naturalien` umgesetzt. Die anderen Arten haben eine Erfüllungsprüfung, die
   ihr System liefert; bis dahin gelten sie als erfüllt (keine Forderung wird erzeugt).
4. `Erscheinen` kann eine Frau als Oberhaupt durch ihren Lehnsträger erfüllen (GDD „Frauen als Oberhaupt“). Für
   `Kriegsdienst` gilt dasselbe.

### 3.2 Forderungen entstehen

1. Am `termin` (bzw. beim `anlass`) entsteht je Pflicht eine Forderung: `id` (fortlaufend aus `NaechsteForderungId`),
   `pflicht`, `art`, `rest` (= `menge`), `zustand` = `Offen`, `fristEnde` = jetziger Tick + Leistungsfrist der Art
   (Werte Abschnitt 5), `verweigert` = falsch, `entschuldigt` = falsch, `stundungen` = 0, `versuche` (Bitmaske, 3.4.6).
2. **Zusammenführen:** Hat dieselbe Pflicht schon eine Forderung im Zustand `Mahnung` oder höher und ist die Art `Geld`
   oder `Naturalien`, wird keine neue Forderung angelegt: `rest` der bestehenden Forderung erhöht sich um `menge`,
   Zustand und Frist bleiben (so verhält sich der Prototyp heute).
3. Forderungen werden nach `id` gespeichert und verarbeitet. Eine beendete Forderung wird aus dem Zustand entfernt; ihr
   Ergebnis geht als Ereignis hinaus (`ForderungBeendet`, mit `ergebnis`) und, wo die Chronik es vorsieht
   (`chronik.md`), als Chronik-Eintrag (Lehnsentzug, Fehde).

### 3.3 Stufenleiter (für alle Pflichtarten)

1. **Offen:** Der Schuldner kann leisten, verweigern oder aushandeln (3.4). Bei `fristEnde` ohne Leistung:
   - nachholbare Art → `Mahnung`, `fristEnde` += Mahnfrist, Gunst(Gläubiger → Schuldner) − Gunstverlust Mahnung.
   - nicht nachholbare Art → die Forderung wird in eine Geldforderung umgewandelt (`art` = `Geld`,
     `rest` = Ersatzgeld der Art) und springt direkt auf `Buße` (Regel 3); der verpasste Dienst lässt sich nicht
     nachholen.
2. **Mahnung:** Leistet der Schuldner den vollen `rest`, endet die Forderung (`Nachgeleistet`). Bei `fristEnde` →
   Buße.
3. **Buße:** Die Forderung wird, falls noch nicht geschehen, in Geld umgerechnet (`Naturalien` × Ablösepreis je
   Scheffel). Dann `rest` += Buße (Promille des Jahreswerts der Pflicht, mindestens Mindestbuße). Jahreswert in Pfennig:
   `Geld` = `menge`; `Naturalien` = `menge` × Ablösepreis; übrige Arten = `menge` × Ersatzgeld der Art (`Erscheinen`:
   Ersatzgeld). Bei zusammengeführten Forderungen (3.2.2) zählt der Jahreswert einmal, wie heute. `fristEnde` +=
   Bußefrist, Gunstverlust Buße. Bei `fristEnde` → Klage.
4. **Klage:** Der Gläubiger klagt an seinem Gericht (beim Lehen: Lehnsgericht des Herrn). `rest` += Gerichtskosten,
   `fristEnde` += Klagefrist, Gunstverlust Klage. Bei `fristEnde` ergeht das Urteil. Bis ein Gerichtssystem besteht,
   fällt es immer gegen den Schuldner aus. Danach:
   - hängt die Pflicht an einem Recht des Schuldners mit Herr = Gläubiger (Lehen, Pacht, Amt) → `Drohung`;
   - sonst → **Gläubigerentscheidung** „Fehde oder Erlass“ (3.6), weil es nichts zu entziehen gibt.
5. **Drohung (mit Lehnsentzug):** `fristEnde` += Drohfrist, Gunstverlust Drohung. Leisten ist bis `fristEnde` noch
   möglich und beendet die Forderung (`Nachgeleistet`). Bei `fristEnde` → Gläubigerentscheidung „Entziehen, Erlassen oder
   erneut drohen“ (3.6).
6. **Entzogen (Lehnsentzug ausgesprochen):** Der Gläubiger erklärt das Recht für verwirkt (Felonie bei Lehen,
   Abmeierung bei Pacht, Absetzung bei Amt). `fristEnde` += Räumungsfrist, Gunstverlust Entzug, Ansehen beim Adel des
   Schuldners − Ansehensverlust Felonie (Haken, solange es kein Ansehenssystem gibt). Ab hier beendet Leisten die
   Forderung **nicht** mehr. Möglich sind nur:
   - **Herausgabe** durch den Schuldner → Ergebnis `Heimgefallen`: Das Recht geht an den Gläubiger (Inhaber = Gläubiger,
     Herr = dessen Herr bzw. keiner bei Eigen). Die Gunst erholt sich um den Herausgabe-Ausgleich.
   - **Vergleich** durch Aushandeln, hier nur durch das Oberhaupt selbst (3.4.2).
   - bei `fristEnde` ohne Herausgabe → **streitig**: Der Schuldner behält das Recht und seine Erträge tatsächlich;
     Gläubigerentscheidung „Fehde oder Verzicht“ (3.6).
7. **Fehde:** Der Gläubiger sagt die Fehde an. Weil Klage und Rechtsverweigerung schon geschehen sind, beginnt das
   Fehdeverfahren (GDD) bei Schritt 3 „Absage durch Fehdebrief“. Ausgang über das Fehdesystem: Sieg des Gläubigers →
   `Heimgefallen`; Sühne oder Schiedsspruch → `Verglichen` mit den Bedingungen der Sühne. Bis das Fehdesystem besteht,
   wird der Zustand `Fehde` nicht erreicht (die Entscheidung steht nicht zur Wahl); die Forderung bleibt `Entzogen`
   (streitig).
8. **Bewusstes Verweigern:** Befehl oder Leitlinie `verweigern` setzt `verweigert` = wahr. Im Zustand `Offen` geht die
   Forderung sofort auf `Mahnung`. Einmaliger Gunstverlust Verweigerung zusätzlich zu den Stufenverlusten. Verweigern
   lässt sich zurücknehmen (Befehl `Leisten`); `verweigert` bleibt dann gesetzt (es wirkt auf die Gläubigerentscheidung).
9. **Pflichtkollision:** Verlangen zwei Forderungen verschiedener Gläubiger dieselbe nicht teilbare Leistung zur selben
   Zeit (das Oberhaupt an zwei Orten, dieselben Männer in zwei Aufgeboten), erfüllt der Schuldner höchstens eine. Die
   andere bekommt `entschuldigt` = wahr: ihr Gunstverlust Verweigerung entfällt und die Stufenverluste halbieren sich
   (abgerundet). Die Leiter läuft trotzdem.
10. **Heimfall und Afterlehen (Vorschlag, Frage 31 ist vom Menschen noch nicht beantwortet):** Fällt ein Recht nach 6. oder
    7. an den Gläubiger, erlöschen Afterlehen daran nicht. Befund: Der Mann hat Anspruch auf Belehnung durch den Oberherrn
    zu gleichen Bedingungen, muss sie aber binnen sechs Wochen und einem Jahr selbst erbitten (Sachsenspiegel, Lehnrecht
    25; für die Wetterau `ergaenzt`; `docs/historie/grundhoerigkeit-hofaemter.md`, Abschnitt 2). Daraus:
    - Am Tag des Heimfalls beginnt je Afterlehen die Folgefrist (407 Spieltage). Herr ist ab sofort der Gläubiger; der Mann
      behält Recht und Erträge und schuldet ihm die Pflichten des Afterlehens.
    - Der Mann bittet um Belehnung: Oberhaupt vor Ort (3.4.1) oder Gesandter (3.4.8). Kein Wurf: Der Oberherr belehnt zu
      gleichen Bedingungen. KI-Häuser bitten am ersten möglichen Tag.
    - Ohne Bitte bis Fristende fällt das Afterlehen an den Oberherrn heim.
    - Ausnahme: Hält ein Bauer, Bürger, Geistlicher oder eine Frau ohne Lehnsträger das Afterlehen, besteht kein Anspruch.
      Der Oberherr entscheidet frei; die KI belehnt bei Gunst ≥ Stundungsschwelle `nach_recht`.
    - Delegationen des Schuldners an diesen Afterlehnsnehmer (3.5) erlöschen sofort.
11. **Reihenfolge im Tick:** (1) neue Forderungen aus Terminen, (2) Leistungen des Schuldners nach Befehlen, dann nach
    Leitlinie, (3) Fristabläufe und Stufenwechsel, (4) Gläubigerentscheidungen der KI. Innerhalb jedes Schritts nach
    Forderungs-`id` aufsteigend.

```mermaid
stateDiagram-v2
    [*] --> Offen: Termin / Anlass
    Offen --> [*]: leisten (Erfuellt)
    Offen --> Gestundet: Stundung ausgehandelt
    Offen --> Offen: Ablösung / Minderung ausgehandelt
    Offen --> Mahnung: Frist ab (nachholbar) / verweigern
    Offen --> Busse: Frist ab (nicht nachholbar, in Geld umgewandelt)
    Gestundet --> [*]: leisten (Erfuellt)
    Gestundet --> Mahnung: Frist ab (Stundung gebrochen)
    Mahnung --> [*]: leisten (Nachgeleistet)
    Mahnung --> Busse: Frist ab
    Busse --> [*]: leisten (Nachgeleistet)
    Busse --> Klage: Frist ab
    Klage --> [*]: leisten (Nachgeleistet)
    Klage --> Offen: Vergleich ausgehandelt
    Klage --> Drohung: Urteil, Recht vorhanden
    Klage --> Glaeubigerentscheidung1: Urteil, kein Recht
    Drohung --> [*]: leisten (Nachgeleistet)
    Drohung --> Offen: Vergleich ausgehandelt
    Drohung --> Glaeubigerentscheidung2: Frist ab
    Glaeubigerentscheidung2 --> Entzogen: entziehen
    Glaeubigerentscheidung2 --> Drohung: erneut drohen (einmal)
    Glaeubigerentscheidung2 --> [*]: erlassen (Erlassen)
    Entzogen --> [*]: Herausgabe (Heimgefallen)
    Entzogen --> Offen: Vergleich ausgehandelt
    Entzogen --> Glaeubigerentscheidung1: Räumungsfrist ab (streitig)
    Glaeubigerentscheidung1 --> Fehde: Fehde ansagen
    Glaeubigerentscheidung1 --> [*]: verzichten (Erlassen)
    Fehde --> [*]: Sieg Gläubiger (Heimgefallen) / Sühne (Verglichen)
```

`Glaeubigerentscheidung1/2` sind keine gespeicherten Zustände: Die Forderung bleibt in `Klage` bzw. `Drohung` bzw.
`Entzogen`, mit `fristEnde` = 0 und `wartetAufGlaeubiger` = wahr, bis der Gläubiger entscheidet.

Zustandswerte `ForderungZustand`: `Offen` 1, `Gestundet` 2, `Mahnung` 3, `Busse` 4, `Klage` 5, `Drohung` 6,
`Entzogen` 7, `Fehde` 8. Ergebnisse `ForderungErgebnis` (nur im Ereignis): `Erfuellt` 1, `Nachgeleistet` 2,
`Erlassen` 3, `Heimgefallen` 4, `Verglichen` 5.

### 3.4 Aushandeln (Oberhaupt vor Ort oder Gesandter)

1. Verhandeln kann das Oberhaupt, wenn es vor Ort ist, oder ein Gesandter (Regel 8). **Vor Ort** ist das Oberhaupt des Schuldners, wenn sein Aufenthaltsort gleich (a) dem Leistungsort der Pflicht,
   (b) dem Stammsitz des Gläubigers oder (c) dem Aufenthaltsort des Oberhaupts des Gläubigers ist. **Abhängigkeit:**
   Bis ein Reisesystem den Aufenthaltsort führt, gilt `PersonState.Residenz` als Aufenthaltsort.
2. Varianten und erlaubte Zustände:

   | Variante | erlaubt in | Wirkung bei Erfolg |
   |---|---|---|
   | Stundung | Offen, Mahnung, Buße | Zustand → `Gestundet`, `fristEnde` = jetzt + Stundungsaufschub, `rest` += Aufschlag, `stundungen` + 1; Stufe und Buße bleiben im `rest` |
   | Ablösung | Offen | andere Leistungsart nach Ablösetabelle (Abschnitt 5), z. B. Geld statt Kriegsdienst, Vertreter statt Erscheinen; `fristEnde` = jetzt + Leistungsfrist der neuen Art |
   | Minderung | Offen, Mahnung | `rest` − Minderung (Promille); nur wenn im laufenden Jahr am Leistungsort oder an einem Ort des Rechts eine Missernte war oder der Schuldner Schaden durch Fehde erlitt |
   | Vergleich | Klage, Drohung, Entzogen | Zustand → `Offen`, `fristEnde` = jetzt + Vergleichsfrist, `rest` − Hälfte von Buße und Gerichtskosten (abgerundet); bei `Entzogen` ist der Entzug aufgehoben. In `Entzogen` verhandelt nur das Oberhaupt selbst |

3. Erfolgschance in Promille:
   `Basis(Variante) + 40 × (Verhandlung − 5) + Gunst(Gläubiger → Schuldner) / 5 − 100 × Stufenabstand − 200 × stundungen
   − Abschlag des Verhandelnden`, begrenzt auf [50, 950]. Abschlag: Oberhaupt 0, Gesandter 150, Verwalter 200 (Regel 7). `Stufenabstand` = 0 für Offen und Gestundet, 1 für Mahnung, 2 für Buße, 3 für Klage,
   4 für Drohung, 5 für Entzogen. `Verhandlung` ist die Fähigkeit des Verhandelnden (0 bis 10, **Abhängigkeit:**
   Figurenmodell; bis dahin 5). Minderung mit Missernte: + Missernte-Zuschlag. Ganzzahlige Division, abgerundet zur Null.
4. Wurf: `DeterministicRandom` aus dem Zustand, Zahl 0 bis 999; Erfolg, wenn kleiner als die Chance.
5. Ist der Gläubiger der Spieler, würfelt niemand: Der Spieler entscheidet die Anfrage (Annehmen, Ablehnen), wenn sein
   Oberhaupt vor Ort ist (gleiche Regel 1 aus Sicht des Gläubigers); sonst entscheidet sein Verwalter nach der
   Gläubigerleitlinie (3.6).
6. Je Forderung, Variante und Zustand ist **ein** Versuch erlaubt (`versuche`, Bitmaske). Fehlschlag: Gunstverlust
   Fehlschlag, sonst ändert sich nichts.
7. Ein Verwalter verhandelt nicht selbst, mit einer Ausnahme: Unter Leitlinie `vorrat_schonen` bittet er einmal je
   Forderung um Stundung, mit Abschlag Verwalter auf die Chance und seiner eigenen Fähigkeit `Verhandlung`.
8. **Gesandter** (Grundsatz entschieden, Frage 33; Ausgestaltung und Abschlag sind Vorschlag):
   - Das Oberhaupt schickt eine erwachsene Person der Familia oder seines Gefolges mit **einem** Auftrag: Forderung,
     Variante, bei Ablösung die Zielart. Bis zum Figurenmodell ist der Gesandte namenlos mit Verhandlung 5.
   - Er reist zum Leistungsort. Die Fristen der Forderung laufen weiter. Bei Ankunft wird sofort gewürfelt, mit seiner eigenen
     `Verhandlung` und dem Abschlag Gesandter.
   - Erlaubt sind alle Varianten, außer dem Vergleich in `Entzogen`: Die Unterwerfung verlangt das Oberhaupt selbst.
   - Sein Versuch zählt nach Regel 6 wie einer des Oberhaupts. Ein gescheiterter Gesandter verbraucht also den Versuch. Das
     ist der Preis der Bequemlichkeit.
   - Ist die Variante bei Ankunft nicht mehr erlaubt oder die Forderung beendet, kehrt er zurück, ohne einen Versuch zu
     verbrauchen. Je Forderung ist höchstens ein Gesandter unterwegs.
   - Auf der Gegenseite gilt Regel 5: Auch wer den Spieler durch einen Gesandten bittet, wartet auf dessen Entscheidung.

### 3.5 Delegation an eigene Lehnsnehmer

1. Delegierbar sind die Arten mit „delegierbar = ja“ (3.1.3). `Erscheinen` ist persönlich; ein Vertreter ist nur über
   Ablösung möglich, also mit Zustimmung des Gläubigers.
2. Schuldner A kann eine Pflicht P (Gläubiger H) an ein Haus B delegieren, wenn B ein aktives Recht R' hält, dessen Herr
   A ist. Parameter: `anteil` als Bruch (`zaehler`/`nenner`, größer 0, höchstens 1; Typ `Bruch`, ADR 0007 Abschnitt 8),
   `recht` R' (an diesem Afterlehen hängt die neue Pflicht). Summe der Anteile je Pflicht höchstens 1, exakt geprüft.
3. Die Delegation erzeugt eine Pflicht P' mit Schuldner B, Gläubiger A, gleicher Art, `menge` = `menge(P) × zaehler /
   nenner` (abgerundet, der Rest bleibt bei A; ergibt das 0, wird die Delegation abgelehnt), `termin` = `termin(P)` − Vorlauf (über den Jahreswechsel modulo
   Jahreslänge), `leistungsort` = Stammsitz von A, `recht` = R', `delegiertVon` = P.
4. **Haftung (entschieden 30.12.2026, Frage 30): A haftet gegenüber H allein und voll.** Die Forderung aus P richtet sich immer über die ganze
   `menge` gegen A. Was B auf P' leistet, fließt an A (Pfennig, Scheffel, Männer zu A's Aufgebot). Leistet B nicht, muss
   A den Fehlbetrag aus eigenen Mitteln decken; sonst läuft die Leiter von H gegen A. H sieht B nicht. Gegen B führt A
   seine eigene Leiter als Gläubiger, bis zum Entzug von R'.
   Gründe: (a) Lehnsrecht verbindet nur Herrn und Mann; der Afterlehnsmann steht in keinem Verhältnis zum Oberherrn
   (vom `historiker` bestätigt, `docs/historie/grundhoerigkeit-hofaemter.md` Abschnitt 2). (b) Jede Forderung bleibt zweiseitig (ein Schuldner, ein Gläubiger), die
   Leiter braucht keine Dreiecksfälle. (c) Delegation wird zur echten Wahl mit Risiko: Wer an einen unzuverlässigen Mann
   delegiert, haftet selbst. Der Spieler erlebt das Mahnwesen so auch von der Gläubigerseite (GDD „Verwalter“: den
   eigenen Aufstiegsweg von der anderen Seite).
   Der Vorlauf gibt A Zeit, das Fehlende zu beschaffen, bevor H's Termin kommt.
5. Eine Delegation, die nicht bei der Belehnung von R' vereinbart wird, kostet Gunst(B → A) − Gunstverlust Auferlegung.
   Bei Belehnung ist sie Teil der Bedingungen und kostenlos.
6. Endet R' (Heimfall, Verkauf, Erbgang an ein anderes Haus), erlischt P'. Offene Forderungen aus P' laufen zu Ende.
7. B kann seinerseits weiter delegieren. Jede Stufe haftet nur ihrem eigenen Gläubiger.
8. Befehl `DelegationAufheben` löscht P' ohne Gunstkosten; offene Forderungen aus P' laufen zu Ende.

### 3.6 Leitlinien und Entscheidungen

1. **Schuldnerleitlinie** (`PflichtLeitlinie`) je Haus, mit Ausnahmen je Gläubiger. Sie steuert den Verwalter, solange
   für eine Forderung kein Befehl vorliegt:

   | Leitlinie | Wert | Verhalten |
   |---|---|---|
   | `puenktlich` (Vorgabe) | 1 | leistet sobald die Mittel reichen, in jedem Zustand bis Drohung |
   | `vorrat_schonen` | 2 | leistet nur, wenn danach Pfennig ≥ Rücklage und Getreide ≥ Wintervorrat bleiben; sonst einmal Stundung erbitten (3.4.7); ab `Buße` wie `puenktlich` |
   | `hinhalten` | 3 | leistet erst im Zustand `Klage` oder `Drohung`; spart Geld, kostet Gunst |
   | `verweigern` | 4 | leistet nie; setzt `verweigert` bei Entstehen der Forderung |

   Kein Verwalter gibt ein Recht heraus. Herausgabe (3.3.6) ist immer eine Entscheidung des Oberhaupts; ohne sie wird das
   Recht streitig.
2. Reichen die Mittel nicht für alle Forderungen, leistet der Verwalter in dieser Reihenfolge: höherer Zustand zuerst,
   dann früheres Entstehen, dann kleinere `id`. Keine Teilleistung durch den Verwalter.
3. **Befehle des Oberhaupts** zu einer einzelnen Forderung (Leisten, Verweigern, Herausgeben) haben Vorrang vor der
   Leitlinie. Ist das Oberhaupt am Stammsitz seines Hauses, wirken sie sofort. **Aus der Ferne überbringt sie ein Bote**
   (entschieden, Frage 32), mit diesen Regeln (Vorschlag):
   - Die Anweisung wirkt nach der Botenlaufzeit (Abschnitt 5; bis zum Reisesystem 0). Bis dahin gilt die Leitlinie weiter.
   - Sie wird bei Ankunft gegen den dann gültigen Zustand geprüft. Ist sie nicht mehr möglich, folgt `BefehlAbgelehnt`.
   - Je Forderung ist höchstens eine Anweisung unterwegs. Eine neue ersetzt die alte und hat ihre eigene volle Laufzeit.
   - Auch Änderungen der Leitlinien reisen per Bote, sonst ließe sich die Laufzeit umgehen. Boten gehen nicht verloren.

   Aushandeln ist keine Anweisung an den Verwalter, sondern verlangt das Oberhaupt vor Ort oder einen Gesandten (3.4).
4. **Gläubigerleitlinie** (`GlaeubigerLeitlinie`) je Haus:

   | Leitlinie | Wert | Stundungsanfrage | Drohung → Entzug | Fehde |
   |---|---|---|---|---|
   | `nachsichtig` | 1 | gewährt bei Gunst ≥ Stundungsschwelle nachsichtig | fragt das Oberhaupt; ohne Antwort: erneut drohen, danach erlassen | nur auf Entscheidung des Oberhaupts |
   | `nach_recht` (Vorgabe) | 2 | gewährt bei Gunst ≥ Stundungsschwelle | fragt das Oberhaupt; ohne Antwort: keine Änderung | nur auf Entscheidung des Oberhaupts |
   | `streng` | 3 | lehnt ab | entzieht ohne Rückfrage | nur auf Entscheidung des Oberhaupts |

   Für den Spieler als Gläubiger heißt das: Fehde wird nie automatisch angesagt, und ein Entzug nur unter `streng`.
   Rückfragen haben eine Entscheidungsfrist; danach gilt die Zeile „ohne Antwort“.
5. **KI-Gläubiger** (Prototyp, bis eine KI-Spezifikation Macht und Interessen abwägt): Am Ende der Drohung entzieht er,
   wenn Gunst(Gläubiger → Schuldner) < Entzugsschwelle oder `verweigert` gesetzt ist; sonst droht er einmal erneut und
   entzieht danach. Er erlässt nie. Fehde sagt er an, sobald es das Fehdesystem gibt und dessen Machtvergleich günstig
   ist; bis dahin bleibt die Forderung streitig, und er prüft jährlich am Termin der Pflicht neu (Haken).
6. **KI-Schuldner** wählen eine Leitlinie je Gläubiger (Prototyp: `puenktlich`; Haken für die KI-Spezifikation).

### 3.7 Gunst (Minimalfassung)

1. Gunst ist gerichtet: `Gunst(X → Y)` ist, wie Haus X zu Haus Y steht. Ganzzahlig von −1000 bis +1000, Start 0, wenn die
   Daten nichts anderes sagen. Gespeichert als nach (X, Y) sortierte Liste; nicht vorhandene Paare haben 0.
2. Diese Spezifikation verändert nur Gunst(Gläubiger → Schuldner) (Leiter, Leistung, Verhandlung) und
   Gunst(Afterlehnsnehmer → Lehnsherr) (Delegation). Das vollständige Beziehungssystem (Vertrauen, Verfall über die Zeit,
   Ansehen nach Gruppen) folgt in einer eigenen Spezifikation und darf diese Werte übernehmen.
3. Pünktliche Leistung im Zustand `Offen` oder `Gestundet` bringt Gunstgewinn pünktlich, höchstens bis zur Gunstobergrenze
   durch Leistung.

### 3.8 Was sich gegenüber heute ändert

| Heute (T01-Prototyp) | Neu |
|---|---|
| `Household.ZinsPfennig`, `Mahnstufe`, `SchuldPfennig`, `FristEndeTick`, `UnbezahlteZinsen` am Haushalt | Pflicht (`Geld`, 60 Pfennig, Termin Martini, Gläubiger = Grundherr des Heimatorts) und Forderungen im Zustand; die Haushaltsfelder entfallen |
| Zinstermin zahlt sofort, wenn das Geld reicht | Zinstermin erzeugt eine Forderung; der Verwalter leistet nach Leitlinie oder der Spieler per Befehl |
| Nachzahlung automatisch, sobald das Geld reicht | nur unter `puenktlich` (Vorgabe) und `vorrat_schonen`; unter `hinhalten`/`verweigern` nicht |
| Leiter endet bei Klage | Drohung, Entzug, Fehde (Fehde erst mit Fehdesystem) |
| kein Gläubiger, keine Gunst | Gläubiger ist ein Haus; Gunst ändert sich |

**Gleichheit mit dem Prototyp:** Mit Leitlinie `puenktlich`, Leistungsfrist `Geld` = 0 und den bisherigen Werten für
Mahnfrist, Bußefrist und Buße zahlt der Haushalt an denselben Tagen dieselben Beträge wie heute, und Mahnung, Buße und
Klage entstehen an denselben Tagen. Die Prüfsumme ändert sich trotzdem (neue Zustandsfelder, `SaveFormat.Version` + 1,
neue Referenzprüfsumme für T02). Gerichtskosten und Gunst kommen neu hinzu; Gerichtskosten entstehen erst bei Klage,
danach weichen Nachzahlungen vom Prototyp ab.

### 3.9 Zustandsfelder (Übersicht für `sim-programmierer`)

- `SimState`: `Pflichten` (nach `id`), `Forderungen` (nach `id`), `NaechstePflichtId`, `NaechsteForderungId`,
  `Gunst` (sortiert nach von, zu), Leitlinien je Haus (Schuldner, Gläubiger, Ausnahmen je Gläubiger, sortiert).
- `PflichtState`: Felder aus 3.1.1.
- `ForderungState`: `id`, `pflicht`, `art`, `rest`, `zustand`, `fristEnde`, `entstanden` (Tick), `verweigert`,
  `entschuldigt`, `wartetAufGlaeubiger`, `stundungen`, `versuche`, `anweisung` (keine, leisten, verweigern, herausgeben)
  mit `anweisungAb` (Tick, Botenlaufzeit); für den Gesandten `gesandter` (Person oder 0), `gesandterVariante`,
  `gesandterZielart`, `gesandterAnkunft` (Tick, 0 = keiner unterwegs).
- Je Haus und Leitlinie eine ausstehende Änderung mit Wirkungstick. Bei Vorschlag 3.3.10 je Afterlehen `folgefristEnde`.
- Alle Felder in `Write`/`Read` (ADR 0006). Verweise auf Haus, Recht, Ort über `Ref`; Pflicht- und Forderungs-Ids sind
  Laufnummern des Zustands, keine Inhalts-Ids (wie Fehdenummer, Frage 21).

## 4. Befehle des Spielers

| Befehl | Parameter | Voraussetzung | Wirkung |
|---|---|---|---|
| `LeistenCommand` | Forderung | Spieler ist Schuldner; Zustand ≤ Drohung | Anweisung „leisten“; der Verwalter leistet, sobald Mittel reichen (auch gegen die Leitlinie) |
| `VerweigernCommand` | Forderung | Spieler ist Schuldner; Zustand ≤ Drohung | Anweisung „verweigern“, 3.3.8 |
| `AushandelnCommand` | Forderung, Variante, bei Ablösung Zielart | vor Ort (3.4.1); Variante im Zustand erlaubt; Versuch noch frei | Wurf bzw. Anfrage an Spieler-Gläubiger, 3.4 |
| `GesandterSendenCommand` | Forderung, Variante, bei Ablösung Zielart, Person (oder 0) | Variante im Zustand erlaubt, nicht `Entzogen`; Versuch noch frei; kein Gesandter zu dieser Forderung unterwegs | Reise, dann Wurf bzw. Anfrage, 3.4.8 |
| `BelehnungErbittenCommand` | Afterlehen in der Folgefrist, Person (oder 0 = Oberhaupt) | vor Ort oder Gesandter | Belehnung durch den Oberherrn, 3.3.10 (Vorschlag, Frage 31) |
| `HerausgebenCommand` | Forderung | Zustand `Entzogen` | Ergebnis `Heimgefallen` |
| `SetzeLeitlinieCommand` | Rolle (Schuldner/Gläubiger), Leitlinie, Gläubiger oder 0 (= allgemein) | – | ändert die Leitlinie; Ausnahme je Gläubiger, 0 setzt die allgemeine |
| `DelegierenCommand` | Pflicht, Haus B, Recht R', Anteil (Bruch) | 3.5.2 | erzeugt P', 3.5.3 und 3.5.5 |
| `DelegationAufhebenCommand` | Pflicht P' | Spieler ist Gläubiger von P' und P' hat `delegiertVon` | 3.5.8 |
| `GlaeubigerEntscheidenCommand` | Forderung, Entscheidung (entziehen, erneut drohen, erlassen, Fehde ansagen, verzichten, Anfrage annehmen, Anfrage ablehnen) | Spieler ist Gläubiger; `wartetAufGlaeubiger` oder offene Anfrage; Entscheidung im Zustand erlaubt (Diagramm) | Übergang laut Diagramm |

Alle Befehle tragen den Tick (CLAUDE.md). Ein Befehl, dessen Voraussetzung im Ausführungstick nicht mehr gilt, wird
verworfen und erzeugt das Ereignis `BefehlAbgelehnt` mit Grund.

## 5. Designwerte

Alle Werte sind Platzhalter und stehen in `werte.md`. Ganzzahlig; Promille-Rechnung mit Abrunden zur Null.

| Wert | Größe | Einheit | Begründung |
|---|---|---|---|
| Leistungsfrist `Geld`, `Naturalien` | 0 | Spieltage | fällig am Termin, wie heute |
| Leistungsfrist `Kriegsdienst` (Aufgebotsfrist) | 14 | Spieltage | Zeit zum Sammeln der Männer |
| Leistungsfrist `Erscheinen`, `Burghut`, `Fron` | 0 | Spieltage | Termin ist der Termin |
| Mahnfrist | 14 | Spieltage | unverändert aus T01 |
| Bußefrist | 30 | Spieltage | unverändert aus T01 |
| Buße | 500 | Promille des Jahreswerts der Pflicht | unverändert aus T01 |
| Mindestbuße | 12 | Pfennig (1 Schilling) | kleine Pflichten sollen trotzdem spürbar kosten |
| Gerichtskosten | 30 | Pfennig | spürbar, aber unter der Buße |
| Klagefrist (Klage bis Urteil) | 30 | Spieltage | etwa ein Gerichtstag im Monat |
| Drohfrist | 60 | Spieltage | Zeit für eine Reise zum Herrn |
| Räumungsfrist | 30 | Spieltage | letzte Chance vor dem Streit |
| Entscheidungsfrist (Rückfrage an Spieler-Gläubiger) | 30 | Spieltage | 2,5 Minuten Echtzeit bei 1x |
| Stundungsaufschub | 90 | Spieltage | eine Jahreszeit, z. B. Martini bis nach der Fastenzeit |
| Stundungsaufschlag (Schadensgeld) | 100 | Promille des `rest` | Zinsverbot: als Schadensersatz, nicht als Zins |
| Vergleichsfrist | 14 | Spieltage | |
| Ersatzgeld `Kriegsdienst` | 240 | Pfennig je Mann (1 Pfund) | Platzhalter, Abgleich mit Söldnerlohn später |
| Ersatzgeld `Burghut` | 480 | Pfennig je Mann und Jahr | |
| Ersatzgeld `Fron` | 2 | Pfennig je Arbeitstag | |
| Ersatzgeld `Erscheinen` | 120 | Pfennig | halbe Mark: Fernbleiben ist teuer |
| Ablösepreis `Naturalien` | 6 | Pfennig je Scheffel | Platzhalter bis Marktpreise |
| Ablösung Kriegsdienst → Geld | 240 | Pfennig je Mann | gleich Ersatzgeld, aber ohne Buße und Gunstverlust |
| Ablösung Erscheinen → Vertreter | 0 | Pfennig | Zustimmung ist der Preis |
| Minderung | 500 | Promille | halbe Leistung nach Missernte |
| Basischance Stundung / Ablösung / Minderung / Vergleich | 600 / 500 / 400 / 300 | Promille | Stundung ist die übliche Bitte, Vergleich nach Urteil schwer |
| Missernte-Zuschlag (Minderung) | 300 | Promille | |
| Abschlag Verwalter | 200 | Promille | Anwesenheit zählt |
| Abschlag Gesandter | 150 | Promille | schlechter als das Oberhaupt, besser als die schriftliche Bitte des Verwalters; ein sehr guter Gesandter (Verhandlung 9) gleicht ihn knapp aus |
| Gunstverlust Mahnung / Buße / Klage / Drohung / Entzug | 20 / 50 / 100 / 150 / 300 | Gunstpunkte | wachsend mit der Stufe |
| Gunstverlust Verweigerung (einmalig) | 100 | Gunstpunkte | bewusstes Verweigern wiegt schwerer als Unvermögen |
| Gunstverlust Stundung gebrochen | 50 | Gunstpunkte | |
| Gunstverlust Fehlschlag Verhandlung | 10 | Gunstpunkte | Bitten kostet wenig |
| Gunstverlust Auferlegung (Delegation) | 50 | Gunstpunkte | neue Last für den Afterlehnsmann |
| Gunstgewinn pünktlich | 5 | Gunstpunkte | 20 Jahre Treue ≈ eine Klage |
| Gunstobergrenze durch Leistung | 300 | Gunstpunkte | Treue allein macht keinen Günstling |
| Herausgabe-Ausgleich | 150 | Gunstpunkte | Unterwerfung wird anerkannt |
| Stundungsschwelle `nach_recht` / `nachsichtig` | 0 / −200 | Gunstpunkte | |
| Entzugsschwelle KI-Gläubiger | −200 | Gunstpunkte | |
| Ansehensverlust Felonie (Adel) | 100 | Ansehenspunkte | Haken, Skala folgt mit Ansehen |
| Vorlauf Delegation | 14 | Spieltage | Zeit zum Nachbeschaffen |
| Botenlaufzeit Anweisung, Reisezeit Gesandter | 0 | Spieltage | bis zum Reisesystem |
| Botenlaufzeit mit Reisesystem | Entfernung / 40 km, aufgerundet, mindestens 1 | Spieltage | Vorschlag: Tagesstrecke eines Reiters |
| Folgefrist Afterlehen | 407 | Spieltage | sechs Wochen und ein Jahr (42 + 365), Vorschlag zu Frage 31 |
| Rücklage `vorrat_schonen` | 120 | Pfennig | Platzhalter |
| Wintervorrat `vorrat_schonen` | Köpfe × 11 | Scheffel | Verbrauch von Martini bis Michaelis (≈ 322 Tage, 1 Scheffel je Kopf und 30 Tage) |

## 6. Was der Spieler sieht und tut

1. **Pflichtenbuch** (Fenster, aus dem Haushalt und aus jedem Recht erreichbar): je Gläubiger eine Gruppe mit Gunst
   (Zahl und Wort: „gewogen“, „kühl“, „feindselig“) und den Pflichten (Art, Menge, nächster Termin, Delegation mit
   Afterlehnsnehmer und Anteil, gültige Leitlinie). Darunter die offenen Forderungen.
2. **Forderungszeile:** Zustand als Siegel-Symbol **und** Wort (Farbe nie allein), Rest in Pfennig bzw. Scheffel,
   Countdown bis `fristEnde` und **was dann geschieht** („in 12 Tagen: Buße, +30 Pfennig, Gunst −50“). Ab `Drohung`
   steht dort das bedrohte Recht und welche Standesbedingung mit ihm wegfiele („Burglehen Münzenberg: Bedingung
   für Stufe 5 nicht mehr erfüllt“).
3. **Knöpfe je Forderung:** Leisten, Verweigern, Aushandeln (Untermenü mit Varianten und angezeigter Chance in Prozent),
   Herausgeben. Ist das Oberhaupt nicht vor Ort, stehen im Untermenü zwei Wege nebeneinander, je mit Chance und Dauer:
   „Selbst reisen: 60 %, 1 Tag“ und „Gesandten schicken: 45 %, 1 Tag“, dazu der Hinweis „Es gibt nur einen Versuch“. Ein
   verbrauchter Versuch ist ausgegraut mit Hinweis. Bei Leisten, Verweigern und Herausgeben aus der Ferne steht am Knopf
   „Bote, Ankunft in 3 Tagen“, mit Warnung, wenn vorher eine Frist abläuft. Ein Bote oder Gesandter unterwegs steht mit
   Ankunftstag in der Forderungszeile.
4. **Leitlinien:** im Pflichtenbuch oben die allgemeine Schuldner- und Gläubigerleitlinie, in jeder Gläubigergruppe die
   Ausnahme. Ein Satz erklärt die Wirkung („Der Verwalter zahlt, sobald das Geld reicht“).
5. **Als Gläubiger:** eigene Gruppe „Was man uns schuldet“ mit denselben Zeilen. Rückfragen (Entziehen? Fehde?
   Stundung gewähren?) erscheinen als Entscheidung mit Frist und Vorgabe bei Fristablauf.
6. **Meldungen:** Forderung entstanden (nur wenn sie nicht sofort erfüllt wurde), jeder Stufenwechsel, Ergebnis einer
   Verhandlung, jede Gläubiger-Rückfrage. **Anhalten** (Vorgabe an, `chronik.md`): bei Drohung, Entzug, streitig, Fehde
   und bei Rückfragen an den Spieler als Gläubiger.
7. **Ratgeber:** erklärt beim ersten Auftreten von Mahnung, Delegation und Verweigern in einem Satz, was passiert und was
   man tun kann.
8. **Chronik:** Lehnsentzug, Heimfall, Herausgabe, Fehde aus Forderung (Arten nach `chronik.md`, Kreis Familia, wenn die
   Familia Schuldner oder Gläubiger ist).

## 7. Akzeptanzkriterien

1. **Gleichheit mit T01:** Der T02-Lauf (150 Jahre, Seed 42, Befehle wie bisher) mit Leitlinie `puenktlich` ergibt Tag
   für Tag dieselben Werte für Pfennig, Getreide und dieselben Ereignisse `ZinsBezahlt`, `Mahnung`, `Busse`, `Klage`
   (Tick und Betrag) wie die Version vor der Umstellung, bis zur ersten Klage (danach weichen Zahlungen wegen der
   Gerichtskosten ab). Neue Referenzprüfsumme festgehalten.
2. **Leiter vollständig:** Ein Haushalt ohne Geld und mit Leitlinie `puenktlich` durchläuft Offen → Mahnung → Buße →
   Klage → Drohung → (KI entzieht) Entzogen → streitig an den Ticks aus Abschnitt 5; jeder Wechsel erzeugt genau ein
   Ereignis; die Gunst sinkt um die Summe der Stufenverluste.
3. **Leisten beendet:** Leisten in Mahnung, Buße, Klage, Drohung beendet die Forderung mit `Nachgeleistet` und zieht
   genau `rest` ab. Ein `LeistenCommand` im Zustand `Entzogen` wird mit `BefehlAbgelehnt` verworfen.
4. **Verweigern:** `VerweigernCommand` im Zustand `Offen` setzt sofort `Mahnung`, `verweigert` = wahr und zieht
   zusätzlich den Gunstverlust Verweigerung ab. Unter Leitlinie `verweigern` zahlt der Verwalter nie, auch mit genug Geld.
5. **Hinhalten:** Unter `hinhalten` und genug Geld wird erst im Zustand `Klage` gezahlt.
6. **Nicht nachholbar:** Eine `Erscheinen`-Forderung, deren Termin verstreicht, ist am Folgetick eine Geldforderung im
   Zustand `Buße` mit `rest` = Ersatzgeld + Buße (bzw. Mindestbuße).
7. **Anwesenheit:** `AushandelnCommand` (Verhandlung durch das Oberhaupt) wird abgelehnt, wenn die Residenz des Oberhaupts nicht Leistungsort, Stammsitz
   des Gläubigers oder Residenz von dessen Oberhaupt ist; sonst wird gewürfelt. Ein zweiter Versuch derselben Variante im
   selben Zustand wird abgelehnt.
8. **Chance:** Für eine Tabelle von Eingaben (Basis, Verhandlung, Gunst, Stufe, Stundungen) liefert die Chancenfunktion
   die erwarteten Promille inklusive der Grenzen 50 und 950.
9. **Stundung:** Erfolgreiche Stundung setzt `Gestundet`, verschiebt `fristEnde` um 90 Tage, erhöht `rest` um 100 ‰;
   Fristablauf in `Gestundet` führt zu `Mahnung` mit Gunstverlust Stundung gebrochen.
10. **Delegation, Haftung:** A delegiert 1/2 einer 60-Pfennig-Pflicht an B. B leistet nicht. A hat genug Geld: H
    erhält am Termin 60 Pfennig von A; gegen B läuft eine Forderung über 30 Pfennig mit Gläubiger A. A hat kein Geld:
    gegen A läuft H's Leiter über 60 Pfennig; H's Gunst gegenüber B ändert sich nicht.
11. **Delegation, Grenzen:** Delegieren von `Erscheinen`, an ein Haus ohne Recht mit Herr = A, mit Summe der Anteile
    über 1 oder mit Menge 0 wird abgelehnt. Dreimal 1/3 ist erlaubt. Der Termin von P' liegt 14 Tage vor dem von P, auch über den Jahreswechsel.
12. **Heimfall:** `HerausgebenCommand` in `Entzogen` macht den Gläubiger zum Inhaber des Rechts; Afterlehen daran haben
    danach den Gläubiger als Herrn; Delegationen an diese Afterlehnsnehmer sind gelöscht. Nur bei Annahme von Vorschlag
    3.3.10: Mit Bitte binnen 407 Spieltagen bleibt das Afterlehen, ohne Bitte fällt es am Fristende heim.
13. **Spieler als Gläubiger:** Unter `nach_recht` entzieht der Verwalter des Spielers nie ohne `GlaeubigerEntscheidenCommand`;
    ohne Antwort bleibt die Forderung nach der Entscheidungsfrist in `Drohung`. Fehde entsteht nie ohne Befehl.
14. **Determinismus:** Zwei Läufe mit gleichem Seed und gleichen Befehlen liefern dieselbe Prüfsumme; Speichern und Laden
    mitten in einer Leiter (jeder Zustand einmal) ändert den weiteren Verlauf nicht. `dotnet test sim` grün.
15. **Gesandter:** `GesandterSendenCommand` würfelt bei Ankunft mit einer um 150 ‰ geringeren Chance als das Oberhaupt bei
    gleicher Verhandlung (vor den Grenzen 50 und 950). Nach einem Fehlschlag wird derselbe Versuch durch das Oberhaupt
    abgelehnt. Im Zustand `Entzogen` wird der Befehl abgelehnt. Ist die Variante bei Ankunft nicht mehr erlaubt, bleibt
    der Versuch frei.
16. **Bote:** Bei einer Test-Laufzeit von 5 Spieltagen wirkt eine Anweisung aus der Ferne am fünften Tag, am Stammsitz
    sofort. Bis zur Ankunft gilt die Leitlinie. Läuft vorher die Frist ab, wechselt die Stufe trotzdem. Eine zweite
    Anweisung ersetzt die erste.

## 8. Abhängigkeiten

| Abhängigkeit | Wirkung bis zur Klärung |
|---|---|
| Frage 7 (Pflichten an Rechten in den Daten) | `PflichtQuelle` erzeugt nur die Zinspflicht des Startbauern (3.1.2) |
| Reisesystem (Aufenthaltsort, Botenlaufzeit) | Aufenthalt = Residenz, Botenlaufzeit 0 |
| Figurenmodell (`Verhandlung`) | Verhandlung = 5 |
| Verwalter-Spezifikation (Person, Unterschlagung, Eigenmächtigkeit) | Verwalter ist abstrakt je Haus |
| Gerichtssystem (Gerichtstage, Schöffen) | Urteil immer gegen den Schuldner |
| Fehdesystem | kein Übergang nach `Fehde`, Forderung bleibt streitig |
| Ansehen nach Gruppen | Felonie-Verlust nur als Ereignis |
| Gemeinherrschaft (`erbfolge-ki-anforderungen.md`) | Gläubiger ist immer genau ein Haus |
| Aufgebot, Burg, Arbeitskräfte | Kriegsdienst, Burghut, Fron erzeugen keine Forderungen |

## 9. Offene Fragen

1. **Haftung bei Delegation** (Frage 30): beantwortet am 30.12.2026, der Delegierende haftet (3.5.4).
2. **Afterlehen nach Entzug des Oberlehens** (Frage 31): historischer Befund liegt vor, Vorschlag in 3.3.10. **Der Mensch
   muss noch entscheiden:** mit Bitte und Frist (Vorschlag) oder vereinfacht ohne beides?
3. **Anweisungen aus der Ferne** (Frage 32): beantwortet am 30.12.2026, über Boten (3.6.3).
4. **Gesandter** (Frage 33): beantwortet am 30.12.2026, ja. Zu bestätigen sind Abschlag 150 Promille, der verbrauchte
   Versuch und die Ausnahme bei `Entzogen` (3.4.8).
5. **Pflichten ohne Recht** (Rentenkauf, Kredit, Vertrag): Bleibt es nach dem Urteil bei „Fehde oder Erlass“, oder gibt
   es eine Pfändung (Einlager, Pfandnahme)? (`historiker`: Einlager im 13. Jh.)
6. **Gemeinherrschaft als Gläubiger:** Wer mahnt, wenn ein Dorf sechs Mitherren hat? Vorschlag: der Mitherr mit dem
   größten Anteil (bei Gleichstand kleinste Haus-Id) als Vertreter, Erträge nach Anteil, Gunstverluste gelten gegenüber
   allen Mitherren.
