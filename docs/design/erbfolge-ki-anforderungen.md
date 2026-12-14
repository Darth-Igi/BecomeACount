# Anforderungen an Erbfolge und KI: Prüffall Münzenberger Erbfall

Stand: 15.12.2026 · Status: Anforderungsnotiz (keine vollständige Spezifikation; Erbrecht und Haus-KI folgen eigens)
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
- Für den Spieler in Trais heißt das: Aus einem Herrn werden sechs, und er muss sich entscheiden, wessen Gefolgsmann er
  wird.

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
6. **Anteile müssen exakt teilbar sein.** Heute ist `AnteilPromille` (1 bis 1000) das Format. Sechstel (166,67 ‰) und
   Siebtel gehen darin nicht auf, und 5/6 nach drei Käufen wären 833 oder 834 ‰. **Vorschlag:** Anteile als Bruch
   (`zaehler`/`nenner`, gekürzt, ganzzahlig) im Zustand; die Daten dürfen weiter Promille angeben. Betrifft ADR 0004 und
   ADR 0006 sowie Prüfung D053 und T14 → `sim-architekt`.
7. **Ganerbschaft der Familia:** Dieselben Regeln gelten für den Spieler. Seine Nachfolgeregelung „Ganerbschaft“ (GDD)
   erzeugt eine Gemeinherrschaft unter seinen Linien (Frage 19: jede Linie ist ein Haus).

## 4. Was die Gemeinherrschaft können muss

1. **Erträge nach Anteil:** Einkünfte eines Rechts in Gemeinherrschaft werden nach Anteilen verteilt (Rest nach
   Haus-Id, deterministisch).
2. **Gemeinsame Verwaltung:** ein gemeinsamer Amtmann bzw. Burggraf. Besetzt wird er durch Mehrheit der Anteile; ohne
   Mehrheit bleibt der bisherige. Für Pflichten der Untertanen und Lehnsleute vertritt der Mitherr mit dem größten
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

- Ulrich II. von Münzenberg ohne Sohn, mit den sieben Schwestern (Ehemänner und deren Häuser Weinsberg, Schöneberg,
  Pappenheim als entfernte Häuser mit Stammsitz außerhalb der Region). Bisher nicht angelegt (`wetterau-1250.md`,
  „Nicht angelegt, aber für den Erbfall 1255 nötig“); nach der Entscheidung zu Frage 10 werden sie gebraucht.
- Je Münzenberger Recht die Besitzform (Allod oder Reichslehen bzw. Fuldaer Lehen), weil davon Erbgang oder Heimfall
  abhängt (offener Widerspruch Trais: Allod oder Lehen).
- Todesjahre nach 1250 bleiben in `anmerkung` (T15) und kommen ins Kompendium.
- Keine Ereignisdaten für 1255 und die Anteilskäufe.

## 7. Akzeptanzkriterien (wenn Erbfolge und Anteilshandel umgesetzt sind)

1. In `sim/` und in `data/ereignisse` gibt es keinen Sonderfall für Münzenberg oder Falkenstein (Test: kein Inhalts-
   schlüssel dieser Häuser im Code des Kerns, kein Ereignis zum Erbfall).
2. Über 100 Seeds mit Start 1250: Der Erbfall tritt in einem Teil der Partien ein, in einem Teil nicht (z. B. weil
   Ulrich II. einen Sohn bekommt). Der Anteil ist als Messwert im QA-Bericht festgehalten, kein fester Sollwert.
3. Tritt er ein, entsteht an Burg Münzenberg eine Gemeinherrschaft mit sechs Anteilen von je genau 1/6.
4. In einem Teil der Partien mit Erbfall erwirbt ein Haus bis 1300 mindestens die Hälfte der Anteile; welches Haus das
   ist, variiert über die Seeds.
5. Der Spieler kann einen Anteil kaufen, wenn er das Geld hat und ein Miterbe verkaufen will.

## 8. Offene Fragen

1. Heimfall von Reichslehen, solange das Reich Kulisse ist (Abschnitt 3, Regel 4): Regel nach Interregnum-Phase oder anders?
2. Anteile als Bruch statt Promille (Abschnitt 3, Regel 6) → `sim-architekt`.
3. Erbin oder Haus ihres Ehemanns als Rechtsträger (Abschnitt 3, Regel 3) → `historiker`.
4. Vorkaufsrecht der Ganerben (Abschnitt 5, Regel 5) → `historiker`.
5. Soll der Erbfall für Ulrich II. wahrscheinlicher sein als die allgemeine Sterblichkeit ergibt (z. B. Personen mit
   Startalter und Gesundheit aus den Daten), oder rein allgemein? Vorschlag: rein allgemein; Gesundheit darf aus den
   Daten kommen, wenn belegt.
