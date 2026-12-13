# Backlog: Prototyp (Engine-Test)

Ziel des Prototyps: bestätigen, dass Godot + C#-Simulationskern die technischen Weichen des GDD tragen –
Determinismus, Kartenwechsel mit Laden, Leistung der Detailkarte, KI-Asset-Pipeline. Dauer etwa zwei Wochen.
Der Lead verteilt die Tickets in dieser Reihenfolge; Tickets ohne gegenseitige Abhängigkeit können parallel laufen.

| Ticket | Titel | Agent | hängt ab von | Status |
|---|---|---|---|---|
| T01 | Spielkalender und Zinstermine im Kern | sim-programmierer | – | offen |
| T02 | Determinismus-Harness und CI-Test | sim-programmierer, qa-tester | T01 | teilweise (Spielstand-Test wartet auf Spielstand-ADR) |
| T03 | Datenformat und Loader für Regionen, Häuser, Orte | sim-architekt, sim-programmierer | – | offen |
| T04 | Godot-Projekt bindet den Kern ein, Zeitsteuerung | godot-programmierer | T01 | offen |
| T05 | Detailkarte: Gelände, 300 Platzhalter-Gebäude, Kamera | godot-programmierer | T04 | offen |
| T06 | Regionalkarte (Platzhalter) und Kartenwechsel mit Laden | godot-programmierer | T04 | offen |
| T07 | Asset-Pipeline-Durchstich: ein Bauernhaus bis in die Detailkarte | art-director, asset-produzent | – | offen |
| T08 | Stilprobe Buchmalerei: drei Porträts und ein UI-Rahmen | art-director, asset-produzent, ui-programmierer | – | offen |
| T09 | Heimatort-Kandidaten in der Wetterau um 1250 | historiker | – | fertig (Trais; Daten folgen mit T03) |
| T10 | Prototyp-Bericht und Engine-Bestätigung | qa-tester, Lead | T02, T05, T06, T07, T11 | offen |
| T11 | Lokale Modelle einrichten, TRELLIS.2 gegen Meshy vergleichen | asset-produzent, art-director, Mensch | – | offen |

T11 ist in `docs/pipeline/LOKAL-EINRICHTEN.md` beschrieben. Die Installation von ComfyUI und TRELLIS.2 macht der Mensch;
erst danach läuft T07 mit lokalen Bildern.

---

## T01 – Spielkalender und Zinstermine im Kern

Spielkalender mit Jahreszeiten und den Terminen Walpurgis, Michaelis, Martini ist im Kern vorhanden (Gerüst).
Erweitern um: Ereignisliste für das Frontend (z. B. `ErnteEingefahren`, `ZinsterminFaellig`), Mahnstufen nach GDD
(Mahnung → Buße → Klage) als Platzhalter-Logik.

Akzeptanz: Tests für jeden Termin; Ereignisse erscheinen genau einmal am richtigen Tag; `dotnet test sim` grün.

## T02 – Determinismus-Harness und CI-Test

Test, der 150 Spieljahre mit festem Seed und einer festen Befehlsfolge zweimal simuliert und die Prüfsummen
vergleicht; Laufzeit messen. Zusätzlich ein Spielstand-Test: Zustand nach 50 Jahren speichern, laden,
50 Jahre weiter – Prüfsumme gleich wie ohne Speichern. Optional: GitHub-Actions-Workflow für `dotnet test`.

Akzeptanz: Tests grün; Laufzeit für 150 Jahre dokumentiert in `docs/qa/T02.md`.

## T03 – Datenformat und Loader

JSON-Schema für Region, Ort, Haus, Person (Grunddaten), Recht; Loader mit Validierung (fehlende Ids, doppelte Ids,
`quelle` belegt/ergaenzt). Beispieldaten: Wetterau mit drei Häusern (Münzenberg, Falkenstein, Hanau) und zwei Orten.

Akzeptanz: ADR zum Datenformat; Loader-Tests inkl. Fehlerfälle; Beispieldaten laden fehlerfrei.

## T04 – Godot bindet den Kern ein

Die Szene `game/scenes/main.tscn` läuft mit dem Kern (Gerüst vorhanden). Erweitern: Pause und 1x/4x/16x über
UI-Knöpfe, Anzeige der Kern-Ereignisse als Meldungen, Befehl „Getreide verkaufen“ als Knopf.

Akzeptanz: `godot --headless --path game --build-solutions --quit` fehlerfrei; Spiel startet; Prüfsumme in der Anzeige
ist nach gleichem Ablauf gleich.

## T05 – Detailkarte

Gelände 1 × 1 km mit Höhenprofil, Feld- und Waldflächen, 300 Platzhalter-Gebäude, 2.000 Bäume über MultiMesh,
eingeschränkte Kamera (Höhe, Neigung, Grenzen). Leistung messen.

Akzeptanz: 60 fps auf Mittelklasse-Hardware (Messung mit Hardware-Angabe in `docs/qa/T05.md`).

## T06 – Regionalkarte und Kartenwechsel

Regionalkarte als 2D-Szene mit Platzhalterbild, Markierung der Detailkarte, Wechsel per Klick in beide Richtungen,
Laden im Hintergrund mit Ladeanzeige. Simulation läuft während des Wechsels weiter.

Akzeptanz: Wechselzeit gemessen und dokumentiert; kein Verlust von Spieltagen beim Wechsel.

## T07 – Asset-Pipeline-Durchstich

Ein Bauernhaus (Wetterau, um 1250) vom Briefing über Konzeptbild, Bild-zu-3D, Blender, Freigabe bis in die
Detailkarte (ersetzt einen Platzhalter). Kosten und Zeit je Schritt notieren.

Akzeptanz: Asset im Manifest mit allen Schritten und Status `freigegeben`; sichtbar in der Detailkarte;
Bericht in `docs/qa/T07.md` mit Kosten, Zeit und Qualitätseinschätzung.

## T08 – Stilprobe Buchmalerei

Drei Porträts (Bauer, Ministerialer, alter Kaplan) und ein UI-Rahmen im Stil `portraet` bzw. `ui`; der
`ui-programmierer` baut daraus ein Beispiel-Panel (Figurenkarte).

Akzeptanz: Freigabe durch den art-director; Panel in `game/ui/` lauffähig; Entscheidung, ob ein eigener
lokaler Stil (LoRA) nötig ist, in `docs/art/`.

## T09 – Heimatort-Kandidaten

Drei Kandidaten für den Heimatort in der Wetterau um 1250 (Dorf mit Bezug zu Münzenberg oder Falkenstein),
je mit Lage, Herrschaftsverhältnissen, Rechten, Nachbarorten, Wüstungen, Quellenlage.

Akzeptanz: `docs/historie/heimatort.md` mit Empfehlung; Daten für den favorisierten Ort im Format aus T03.

## T10 – Prototyp-Bericht

Zusammenfassung aller Messwerte und Erfahrungen; Empfehlung: Engine bestätigen oder ADR 0001 überarbeiten.

Akzeptanz: `docs/qa/prototyp-bericht.md`; der Lead legt ihn dem Menschen zur Entscheidung vor.
