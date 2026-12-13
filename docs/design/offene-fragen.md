# Offene Designfragen

Agenten tragen hier Fragen ein, die sie nicht selbst entscheiden dürfen. Der Lead legt sie dem Menschen vor.

| Nr. | Frage | eingetragen von | Ticket | Antwort |
|---|---|---|---|---|
| 1 | Welche Open-Source-Lizenz für Code und welche für Assets? | Lead | – | Code MIT, Inhalte CC BY-NC-SA 4.0 (08.12.2026) |
| 2 | Welche GPU steht für lokale Modelle zur Verfügung? | Lead | T07 | RTX 4080 Super, 16 GB: Bilder lokal, 3D wird in T11 getestet (08.12.2026) |
| 3 | Mahnwesen: Was geschieht nach der Klage (Lehnsentzug, Fehde)? Gilt die Stufenleiter für alle Pflichten oder nur für Zinsen? Kann der Spieler Zahlung verweigern/aushandeln (Stundung)? Aktuell zahlt der Haushalt automatisch, sobald das Geld reicht. | sim-programmierer | T01 | |
| 4 | Schätzwerte aus `data/` (Spannen wie Einwohner 80–140): Startwert je Partie zufällig aus der Spanne (Seed) oder fest der Mittelwert? ADR 0004 nimmt vorläufig „zufällig, gleichverteilt“. | sim-architekt | T03 | |
| 5 | Stand der KI-Häuser auf der Standesleiter: Werden Reichsministerialen wie Münzenberg und Falkenstein um 1250 als `dienstmann` oder `herr` eingestuft (rechtlich unfrei, aber Burg, Vogteien, Gericht)? Reicht für Häuser oberhalb der Leiter (Erzbistum Mainz, Reich) `typ` `geistlich`/`reich` bzw. Stand `fuerst`? | sim-architekt | T03 | |
| 6 | Umrechnung historischer Geldangaben (Mark Silber, Pfund, Schilling, Heller) in Pfennig: eine Rechnungsmark fürs ganze Spiel oder regional verschieden? Wert gehört nach `docs/design/werte.md`. | sim-architekt | T03 | |
| 7 | Pflichten an Rechten (Lehnsdienst, Zins, Burghut, Heerfahrt): in den Daten je Recht angeben (Format-Erweiterung) oder aus Rechtsart und Form nach Regeln ableiten? | sim-architekt | T03 | |
| 8 | Mehrere Startjahre je Region (z. B. 1250 und 1300): eigener Datensatz je Stichjahr oder ein Datensatz mit Zeitangaben (`seit`/`bis`), aus dem der Startzustand gefiltert wird? Format v1 erlaubt ein Stichjahr je Region. | sim-architekt | T03 | |
| 9 | Heimatort für den Start 1250: Trais (empfohlen), Gambach oder Heuchelheim? Begründung in `docs/historie/heimatort.md` | historiker | T09 | Trais (13.12.2026) |
| 10 | Münzenberger Erbfall 1255: Laut GDD „regional, frei“. Soll das Ereignis 1255 im Heimatdorf sicher eintreten (Dorf wird Gemeinherrschaft mit sechs Mitherren), oder darf es ausbleiben bzw. anders verlaufen? Davon hängt ab, ob die Anteilskäufe Falkensteins (1256, 1272, 1286) als historische Ereignisse in die Daten kommen (berührt Frage 8) | historiker | T09 | |
| 11 | Zugang zu Fachliteratur: Kann der Mensch Küther, *Trais-Münzenberg* (Wetterauer Geschichtsblätter 7/8, 1959) und Löffler 1994 beschaffen und die LAGIS-Einträge Trais, Gambach und Heuchelheim im Browser abrufen? LAGIS ist für Agenten nicht maschinell lesbar, und mehrere Angaben stützen sich bisher nur auf Wikipedia | historiker | T09 | |
