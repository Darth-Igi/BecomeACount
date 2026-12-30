# Anforderungen an Erbfolge und KI: Prüffall Münzenberger Erbfall

Stand: 30.12.2026 (Fragen 28, 36 und 50 entschieden und eingearbeitet) · Status: Anforderungsnotiz (keine
vollständige Spezifikation; Erbrecht und Haus-KI folgen eigens)
· Bezug: GDD „Familia“ (Gesetzliche Erbfolge, Ganerbschaft), „Historischer Rahmen“ (Ereignisse: regionale Erbfälle
entstehen frei), Stand 5 „Ganerbe“; Entscheidungen des Menschen zu Frage 10 (15.12.2026) und Frage 15;
`docs/historie/heimatort.md`, `docs/historie/wetterau-1250.md`.

## 1. Ziel

Der Münzenberger Erbfall von 1255 und Falkensteins Aufkauf der Anteile sollen in einer Partie **möglich, aber nicht
erzwungen** sein. Es gibt kein festes Ereignis und keine Ereignisdaten für 1255 oder die Käufe. Der Verlauf ergibt sich
aus allgemeinen Regeln für Erbfolge, Gemeinherrschaft und Handel mit Anteilen, die für alle Häuser gelten, auch für die
Familia des Spielers.

## 2. Der historische Verlauf als Prüffall (Beschreibung, keine Regel)

- Ulrich II. von Münzenberg stirbt 1255 ohne Sohn. Erben sind sechs verheiratete Schwestern bzw. deren Ehemänner
  (Hanau, Falkenstein, zweimal Weinsberg, Schöneberg, Pappenheim); eine siebte Schwester ist als Äbtissin abgefunden.
- Ein Teil wird real geteilt. Burg und Stadt Münzenberg sowie Restbestände, darunter Trais, bleiben **Gemeinherrschaft in
  ideellen Sechsteln**.
- Falkenstein kauft die Anteile der entfernt sitzenden Miterben (Weinsberg, Schöneberg, Pappenheim) bis 1285/86 auf und
  hält dann 5/6, Hanau 1/6 (Jahre strittig, K3 in `docs/historie/korrekturen.md`).
- **Im Spiel vereinfacht (entschieden 30.12.2026, Frage 28):** Die erste Version kennt nur zwei Erbinnen, Isengard
  (Falkenstein) und Adelheid (Hanau). Für den Spieler in Trais werden aus einem Herrn zwei, und er muss sich entscheiden,
  wessen Gefolgsmann er wird. Gründe und Folgen in Abschnitt 10.

## 3. Was die Erbfolge können muss

1. **Tod ohne Sohn löst die Erbfolge aus, nicht ein Datum.** Historische Todesjahre nach dem Startjahr sind nicht
   bindend (Frage 15, T15). Ulrich II. stirbt nach den allgemeinen Sterblichkeitsregeln; er kann früher oder später
   sterben, heiraten und einen Sohn bekommen. Dann tritt der Erbfall nicht ein.
2. **Allod an Töchter bzw. Schwestern:** Ohne erbberechtigte Söhne geht Eigengut an die nächsten Erbinnen (Töchter,
   sonst Schwestern) zu **gleichen ideellen Anteilen**. Eine Erbin im geistlichen Stand ist ausgeschlossen bzw. abgefunden
   (Abfindung als Designwert).
3. **Anteil geht an das Haus der Erbin:** Der Anteil einer verheirateten Erbin wird vom Haus ihres Ehemanns geführt
   (Rechtsträger Haus), mit Herkunftsvermerk „Erbgut der Frau“ für spätere Regeln (Wittum, Rückfall). `historiker`
   prüfen lassen, ob die Erbin selbst als Rechtsträgerin geführt werden muss.
4. **Mannlehen fallen heim, außer der Lehnsherr stimmt zu** (GDD). Der Lehnsherr entscheidet nach Gunst oder Geld. Für
   das **Reich als Lehnsherrn** braucht es eine Regel, weil das Reich Kulisse ist (keine direkte Interaktion): Vorschlag:
   solange kein anerkannter König regiert (Interregnum-Phase aus den Reichsereignissen), wird kein Heimfall an das Reich
   vollzogen; die Erben behalten. Mit der Revindikation (1273) kann das Reich zurückfordern. Offene Frage.
5. **Unteilbares bleibt gemeinsam:** Burg, Stadt, Hochgericht und Hofamt werden nicht real geteilt, sondern als
   **Gemeinherrschaft** in ideellen Anteilen gehalten. Teilbares (Grundherrschaft, Zehnt, einzelne Dörfer) kann real
   geteilt werden. Für den ersten Umfang genügt: alles in ideellen Anteilen; Realteilung als spätere Erweiterung.
6. **Anteile sind exakt teilbar:** Sie werden als gekürzter Bruch geführt, in den Daten und im Zustand (entschieden
   30.12.2026, Frage 36; ADR 0007 Abschnitt 8, ADR 0006 N10). Wer mehrere Anteile kauft, hält mehrere Titel; seine
   Gesamtquote wird berechnet. Kein Titel wird durch Teilung kleiner als 1/64 (Abschnitt 9).
7. **Ganerbschaft der Familia:** Dieselben Regeln gelten für den Spieler. Seine Nachfolgeregelung „Ganerbschaft“ (GDD)
   erzeugt eine Gemeinherrschaft unter seinen Linien (Frage 19: jede Linie ist ein Haus).

## 4. Was die Gemeinherrschaft können muss

1. **Erträge nach Anteil:** Einkünfte eines Rechts in Gemeinherrschaft werden nach Anteilen verteilt (Rest nach
   Haus-Id, deterministisch).
2. **Gemeinsame Verwaltung:** ein gemeinsamer Amtmann bzw. Burggraf. Besetzt wird er durch Mehrheit der Anteile; ohne
   Mehrheit bleibt der bisherige. Halten zwei Mitherren je genau 1/2, gilt die Pattregel in Abschnitt 10. Für Pflichten der Untertanen und Lehnsleute vertritt der Mitherr mit dem größten
   Anteil die Gemeinschaft (Vorschlag, offene Frage 6 in `pflichten-mahnwesen.md`).
3. **Gefolgschaft wählen:** Dienstleute und Lehnsleute des erloschenen Hauses, deren Lehen in die Gemeinherrschaft
   fällt, haben nun mehrere Herren. Der Spieler entscheidet (Entscheidung mit Frist), welchem Mitherrn er sich
   vorrangig anschließt; das bestimmt Dienstherrn und Gunst. KI-Dienstleute wählen nach Gunst und Nähe. Lehen, die an
   einem Recht in Gemeinherrschaft hängen, behalten die Gemeinschaft als Lehnsherrn.
4. **Standesleiter:** Ein Anteil an einer Burg in Gemeinherrschaft erfüllt die Bedingung „Ganerbe“ (Stufe 5). Das
   Spiel zeigt, welcher Anteil dafür reicht (Designwert, z. B. jeder Anteil an einer Burg).

## 5. Was die KI können muss (Anteilskauf)

1. **Anteile sind handelbar:** Ein Haus kann einen Anteil an ein anderes verkaufen (Spieler per Befehl, KI als Handlung).
   Ist das Recht ein Lehen, braucht der Verkauf die Zustimmung des Lehnsherrn (wie Abschnitt 3, Regel 4).
2. **Verkaufsneigung** eines Hauses steigt mit: Entfernung zwischen Stammsitz und Recht, kleinem Anteil, Geldbedarf
   (Schulden, Forderungen im Mahnwesen), geringer Gunst zu den Mitherren. Das trifft die historischen Verkäufer
   (Weinsberg, Schöneberg, Pappenheim sitzen weit weg), ohne sie zu nennen.
3. **Kaufneigung** steigt mit: Schwerpunkt des Hauses in der Region, Aussicht auf Mehrheit oder Alleinbesitz, verfügbarem
   Geld oder Kredit, Ehrgeiz des Oberhaupts (Charakterzug). Das trifft Falkenstein, aber ebenso Hanau oder den Spieler.
4. **Preis:** Ertragswert × Kaufpreisfaktor (Designwert, Vorschlag 15 Jahreserträge des Anteils), verhandelbar; vor Ort
   verhandelt bessere Preise (Anwesenheit zählt, Regeln wie `pflichten-mahnwesen.md` 3.4).
5. **Vorkaufsrecht der Mitherren:** Vorschlag: Ein Verkaufswilliger bietet zuerst den Mitherren an (nach Anteil
   absteigend, dann Haus-Id), dann Dritten. Damit konkurriert der Spieler offen mit Falkenstein. `historiker` prüfen
   lassen (Ganerbenverträge, Burgfrieden).
6. **Entfernte Häuser** werden vereinfacht simuliert (GDD), müssen aber Rechte, Anteile, Geldbedarf und Gunst führen,
   damit sie verkaufen können. Ihre Wirtschaft darf pauschal sein (Jahresertrag ohne Detailkarte).
7. **Häufigkeit:** Jedes Haus prüft Kauf und Verkauf höchstens einmal je Spieljahr zu einem festen Termin (Designwert),
   Reihenfolge nach Haus-Id, Zufall nur über `DeterministicRandom`.

## 6. Anforderungen an die Daten (`historiker`)

- Ulrich II. von Münzenberg ohne Sohn, mit den Schwestern Isengard (Falkenstein) und Adelheid (Hanau), beide mit `vater`
  Ulrich I. Die übrigen Schwestern und die Häuser Weinsberg, Schöneberg und Pappenheim werden in der ersten Version **nicht**
  angelegt (Frage 28). Die Auslassung steht in der `anmerkung` bei Ulrich II.
- Je Münzenberger Recht die Besitzform (Allod oder Reichslehen bzw. Fuldaer Lehen), weil davon Erbgang oder Heimfall
  abhängt (offener Widerspruch Trais: Allod oder Lehen).
- Todesjahre nach 1250 bleiben in `anmerkung` (T15) und kommen ins Kompendium.
- Keine Ereignisdaten für 1255 und die Anteilskäufe.

## 7. Akzeptanzkriterien (wenn Erbfolge und Anteilshandel umgesetzt sind)

1. In `sim/` und in `data/ereignisse` gibt es keinen Sonderfall für Münzenberg oder Falkenstein (Test: kein Inhalts-
   schlüssel dieser Häuser im Code des Kerns, kein Ereignis zum Erbfall).
2. Über 100 Seeds mit Start 1250: Der Erbfall tritt in einem Teil der Partien ein, in einem Teil nicht (z. B. weil
   Ulrich II. einen Sohn bekommt). Der Anteil ist als Messwert im QA-Bericht festgehalten, kein fester Sollwert.
3. Tritt er ein und leben beide Schwestern oder ihre Erben, entsteht an Burg Münzenberg eine Gemeinherrschaft von Hanau und
   Falkenstein mit zusammen je genau 1/2.
4. In einem Teil der Partien mit Erbfall hält ein Haus bis 1300 **mehr als** die Hälfte der Anteile; welches Haus das ist,
   variiert über die Seeds.
5. Der Spieler kann einen Anteil kaufen, wenn er das Geld hat und ein Miterbe verkaufen will. Geprüft in einem eigens
   angelegten Testfall mit einem verkaufswilligen Miterben.
6. **Patt:** Halten zwei Häuser je 1/2, bestimmen sie den Amtmann bei jeder Neubesetzung abwechselnd. Die Stelle bleibt nie
   wegen Gleichstands unbesetzt.
7. **Allgemeine Teilung:** Ein Testdatensatz mit sechs Erbinnen ergibt sechs Titel von je genau 1/6, Summe genau 1.
8. **Kleinster Anteil:** die Kriterien (a) bis (d) in Abschnitt 9.

## 8. Offene Fragen

1. Heimfall von Reichslehen, solange das Reich Kulisse ist (Abschnitt 3, Regel 4): Regel nach Interregnum-Phase oder anders?
2. Anteile als Bruch statt Promille: beantwortet am 30.12.2026 (Frage 36), ja.
3. Erbin oder Haus ihres Ehemanns als Rechtsträger (Abschnitt 3, Regel 3) → `historiker`.
4. Vorkaufsrecht der Ganerben (Abschnitt 5, Regel 5) → `historiker`.
5. Soll der Erbfall für Ulrich II. wahrscheinlicher sein als die allgemeine Sterblichkeit ergibt (z. B. Personen mit
   Startalter und Gesundheit aus den Daten), oder rein allgemein? Vorschlag: rein allgemein; Gesundheit darf aus den
   Daten kommen, wenn belegt.
6. Kleinster Anteil 1/64 (Frage 50, Abschnitt 9): beantwortet am 30.12.2026, ja.
7. Die vier übrigen Erbinnen weglassen (Frage 28, Abschnitt 10): beantwortet am 30.12.2026, ja, in der ersten Version.
8. Vertretung bei gleichen Anteilen (Frage 35): jährlicher Wechsel ist weiter nur Vorschlag (Abschnitt 10, Nr. 2).

## 9. Kleinster Anteil (entschieden 30.12.2026, Frage 50)

**Warum eine Grenze?** Ohne sie zerfällt ein Recht bei jeder Erbteilung weiter: Fünf Teilungen unter je acht Erben machen aus
einem Recht 32.768 Titel (ADR 0007, Abschnitt 8). Der Spieler verlöre den Überblick, und ein Titel brächte keinen Pfennig
mehr.

1. **Mindestanteil: 1/64 der ganzen Sache je Titel.** Damit hat ein Recht nie mehr als 64 Titel. Ein Sechstel lässt sich noch
   zweimal unter drei Söhnen teilen (1/54), ein ganzes Recht sechsmal halbieren.
2. **Erbfall:** Der Titel wird unter allen berechtigten Erben gleich geteilt, wenn jeder Teil mindestens 1/64 groß ist. Sonst
   wird **dieser Titel gar nicht geteilt** und geht ungeteilt an einen Erben. Andere Titel und Rechte des Erblassers werden
   für sich geprüft.
3. **Wer ihn bekommt**, in dieser Reihenfolge: (a) der vom Erblasser bestimmte Erbe, (b) der Erbe, der schon einen Titel am
   selben Recht hält (bei mehreren der mit der größten Quote), (c) der älteste Erbe, (d) die kleinste Personen-Id.
4. **Abfindung:** Der Übernehmer schuldet jedem anderen Erben dessen Teil des Werts: Jahresertrag des Titels ×
   Kaufpreisfaktor (15) / Zahl der Erben, abgerundet. Das ist eine Geldforderung nach `pflichten-mahnwesen.md` mit einer
   Leistungsfrist von 365 Spieltagen. Weil sie an keinem Recht hängt, gilt am Ende der Leiter Frage 34.
5. **Verkauf:** Ein Teilverkauf wird abgelehnt, wenn der verkaufte Teil oder der Rest unter 1/64 läge. Den ganzen Titel
   zu verkaufen ist immer erlaubt.
6. **Daten:** Ein kleinerer Anteil im Datensatz ist kein Fehler. Er wird nur nicht weiter geteilt.
7. **Anzeige:** Vor einer Erbteilung zeigt die Nachfolgeübersicht je Recht „wird geteilt: je 1/18“ oder „zu klein, geht
   ungeteilt an Konrad, Abfindung 120 Pfennig je Bruder“. So bleibt Zeit, die Nachfolge anders zu regeln.

**Akzeptanzkriterien:** (a) 1/6 unter drei Erben ergibt drei Titel zu 1/18, danach unter drei Erben je 1/54. (b) 1/54 unter
zwei Erben bleibt ein Titel, und es entsteht genau eine Abfindung. (c) Nach 150 Spieljahren über 100 Seeds hat kein im Spiel
geteilter Titel weniger als 1/64, und die Summe der Anteile je Recht ist unverändert. (d) Ein Teilverkauf von 1/100 wird
abgelehnt.

## 10. Nur zwei Erbinnen in der ersten Version (entschieden 30.12.2026, Frage 28)

Die vier Schwestern außer Isengard (Falkenstein) und Adelheid (Hanau) werden weggelassen. Die Abschnitte 2, 4, 6 und 7 sind
angepasst. Die Regeln der Simulation gelten weiter für beliebig viele Erben, nur die Daten sind kleiner.

| Punkt | Mit allen sechs Erbinnen (später möglich) | Nur Hanau und Falkenstein (erste Version) |
|---|---|---|
| Anteile beim Erbfall | sechs Titel zu je 1/6 | zwei Titel zu je **1/2** |
| Größter Mitherr | Weinsberg mit 2/6, wenn beide Weinsberger Ehemänner zu einem Haus gehören, sonst Gleichstand | immer Gleichstand |
| Mehrheit (mehr als die Hälfte) | erreichbar durch Käufe | **niemand**, solange keiner dem anderen etwas abkauft |
| Verkäufer | Weinsberg, Schöneberg, Pappenheim sitzen weit weg und verkaufen gern | Hanau und Falkenstein haben beide Interesse an der Gegend und verkaufen selten |
| Wahl des Spielers | einer von bis zu sechs Herren, viele davon fern | klare Wahl zwischen zwei Rivalen |
| Weg zur Stufe „Ganerbe“ (5) über Anteilskauf | mehrere Gelegenheiten | selten. Für den Spieler ist das der größte Verlust |
| Datenaufwand | vier Frauen, vier Ehemänner, drei Häuser außerhalb der Region (hängt an Frage 18) | keiner |

**Regeln dazu:**

1. **Pattregel (entschieden)**, ergänzt Abschnitt 4 Regel 2: Haben zwei Mitherren je genau 1/2
   und stirbt der Amtmann oder geht er, bestimmen sie den Nachfolger abwechselnd. Den ersten bestimmt der Mitherr mit der
   höheren Gunst zum bisherigen Amtmann, bei Gleichstand die kleinere Haus-Id. Entscheidungen, die eine Mehrheit
   brauchen, unterbleiben ohne Einigung.
2. **Frage 35 (wer mahnt?), weiter nur Vorschlag:** „Der mit dem größten Anteil, bei Gleichstand die kleinste Haus-Id“ gäbe immer demselben Haus
   den Vorrang, nur wegen der Nummerierung. Vorschlag: Bei Gleichstand wechselt die Vertretung jährlich zu Martini; eine
   laufende Forderung behält ihren Vertreter. Das hilft auch beim Gleichstand unter sechs.
3. **Kriterium 4** verlangt jetzt „mehr als die Hälfte“, weil „mindestens die Hälfte“ schon am ersten Tag erfüllt wäre.

**Zum Argument „nach 1250 sind wir nicht an reale Abläufe gebunden“:** Es trägt für alles, was nach dem Start geschieht. Die
Schwestern leben aber 1250 schon und gehören damit zum Ausgangszustand, den das GDD als historisch belegt zusagt. Weglassen ist
also eine bewusste Vereinfachung. Sie steht in der `anmerkung` bei Ulrich II. und später im Kompendium.

**Rückweg:** Kommt der Anteilshandel im Spieltest zu selten vor, lassen sich die Schwestern als reine Datenergänzung nachtragen.
Am Kern muss dafür nichts geändert werden.
