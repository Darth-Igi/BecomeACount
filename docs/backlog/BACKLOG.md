# Backlog: Prototyp (Engine-Test)

Ziel des Prototyps: bestätigen, dass Godot + C#-Simulationskern die technischen Weichen des GDD tragen –
Determinismus, Kartenwechsel mit Laden, Leistung der Detailkarte, KI-Asset-Pipeline. Dauer etwa zwei Wochen.
Der Lead verteilt die Tickets in dieser Reihenfolge; Tickets ohne gegenseitige Abhängigkeit können parallel laufen.

| Ticket | Titel | Agent | hängt ab von | Status |
|---|---|---|---|---|
| T01 | Spielkalender und Zinstermine im Kern | sim-programmierer | – | fertig |
| T02 | Determinismus-Harness und CI-Test | sim-programmierer, qa-tester | T01 | fertig |
| T03 | Datenformat und Loader für Regionen, Häuser, Orte | sim-architekt, sim-programmierer | – | fertig (ADR 0004, Loader, Wetterau-Daten) |
| T04 | Godot-Projekt bindet den Kern ein, Zeitsteuerung | godot-programmierer | T01 | fertig |
| T05 | Detailkarte: Gelände, 300 Platzhalter-Gebäude, Kamera | godot-programmierer | T04 | offen |
| T06 | Regionalkarte (Platzhalter) und Kartenwechsel mit Laden | godot-programmierer | T04 | offen |
| T07 | Asset-Pipeline-Durchstich: ein Bauernhaus bis in die Detailkarte | art-director, asset-produzent | – | offen |
| T08 | Stilprobe Buchmalerei: drei Porträts und ein UI-Rahmen | art-director, asset-produzent, ui-programmierer | – | offen |
| T09 | Heimatort-Kandidaten in der Wetterau um 1250 | historiker | – | fertig (Trais; Daten folgen mit T03) |
| T10 | Prototyp-Bericht und Engine-Bestätigung | qa-tester, Lead | T02, T05, T06, T07, T11 | offen |
| T11 | Lokale Modelle einrichten, TRELLIS.2 gegen Meshy vergleichen | asset-produzent, art-director, Mensch | – | offen |
| T12 | Startzustand aus Inhaltsdaten (StartStateBuilder, S001–S004) | sim-programmierer, qa-tester | T03 | fertig |
| T13 | Spielstände nach ADR 0006 | sim-programmierer, qa-tester | T12 | fertig (Nachbesserungen siehe docs/qa/T13.md) |
| T14 | Anteilsprüfung über Afterlehen-Ketten (D053 neu, D056) | sim-programmierer | – | in T20 aufgegangen, Akzeptanzkriterien gelten dort |
| T15 | Keine historische Zukunft im Startzustand (Lebensstand, S003 „nicht lebend“) | sim-programmierer | T12 | fertig |
| T16 | Speichern und Laden im Frontend (Slots, Autosave, Chronik-Modus) | godot-programmierer, ui-programmierer | T13, T04 | offen |
| T17 | Strukturfingerabdruck erfasst Aufzählungswerte | sim-programmierer | T13 | fertig |
| T18 | ADR 0008 „Im Spiel entstehende Objekte“ (Häuser, Orte, Rechte mit Bezug und `amt`, Nebenlinien, erloschene Titel, Afterlehen unter geteiltem Oberrecht) | sim-architekt | Frage 19 (ja) | offen |
| T19 | Leistung Spielstand (Budget ADR 0006, Maßnahmen N6) | sim-programmierer, qa-tester | T16 | offen |
| T20 | Loader und Schemas Format 2 mit Migrationsskript (ADR 0007 ohne Abschnitt 6), Anteile als Bruch, Stichjahr im Spielstandkopf, dazu T14; `amt` mit `kuechenmeister` (Frage 29), bei Zustimmung `schirm` (Frage 52) | sim-programmierer, historiker | – | offen (nicht parallel zu T25: beide erhöhen `SaveFormat.Version`) |
| T21 | Zustand: `PersonState.Rechtsstand` und Loader-Erweiterung | sim-programmierer | T20, Fragen 40, 42, 43, 47, Nachtrag zu ADR 0007 Abschnitt 6 | wartet |
| T22 | Daten auf Format 2: (a) `historischGestorben`, Reichstruchsess als `hofamt`, belegte Klostervogteien (nicht über vogtfreie Klöster wie Arnsburg); (b) Rechtsstand-Werte | historiker | (a) T20, (b) T21 | wartet |
| T23 | Glossar-Grundtext Deutsch (Ticket T-D) | historiker | T20 | wartet |
| T24 | Glossar englisch (Ticket T-E) | ui-programmierer | T23 | wartet |
| T25 | Pflichten und Forderungen im Kern, ersetzt T01-Mahnwesen (`docs/design/pflichten-mahnwesen.md`, Abschnitt 7: Nr. 1, 2, 3, 6, 14) | sim-programmierer, qa-tester | – | offen |
| T26 | Spielerbefehle Pflichten: Leisten, Verweigern, Herausgeben, Leitlinie, Aushandeln (Nr. 4, 5, 7, 8, 9, 13) | sim-programmierer | T25 | offen |
| T27 | Delegation von Pflichten, Heimfall mit Afterlehen (Nr. 10, 11, 12) | sim-programmierer | T26 | wartet |
| T28 | Erbfolge, Gemeinherrschaft, Anteilshandel (`docs/design/erbfolge-ki-anforderungen.md`, Abschnitt 7) | sim-programmierer | T18, T20, Frage 35 | wartet |
| T29 | Neue LAGIS-Auszüge auswerten (Münzenberg, Burg Münzenberg, Eberstadt, Heuchelheim, Nieder-Hörgern, Altenburg) | historiker | Frage 18 | wartet |
| T30 | Vergleich Bauernhaus: Blender-Skript gegen Meshy (ADR 0003, Nachtrag N1) | asset-produzent, art-director | T11 (Meshy-Bauernhaus) | wartet |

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

## T12 – Startzustand aus Inhaltsdaten

`StartStateBuilder` nach ADR 0004: aus dem `ContentCatalog` und dem Seed den Startzustand einer Partie bauen
(Orte, Häuser, Personen, Rechte als Zustandsobjekte; Spannen über `Spanne.Sample`), Fehlercodes S001–S004.

Akzeptanz: Tests je S-Code; gleicher Seed und gleiche Daten ergeben gleiche `ComputeHash()`; Wetterau-Daten
ergeben einen gültigen Startzustand mit Trais als Heimatort.

## T13 – Spielstände

Umsetzungsliste aus ADR 0006: gemeinsame Feldliste für Hash und Spielstand, Befehlswarteschlange im Zustand,
`CommandCodec`, kanonisches JSON mit gzip, Versionsfeld, Ablehnungsregeln (L-Codes). Schließt den offenen
Spielstand-Test aus T02 ab.

Akzeptanz: Roundtrip-Test aus T02 grün (50 Jahre, speichern, laden, 50 Jahre, gleiche Prüfsumme, nicht leere
Warteschlange); Speichern–Laden–Speichern ergibt gleiche Bytes; Negativtest je L-Code; neue Referenzprüfsumme
in `docs/qa/T02.md` dokumentiert.

## T14 – Anteilsprüfung über Afterlehen-Ketten

Vorschlag aus ADR 0004, Nachtrag N1: D053 zählt nur Rechte ohne `oberrecht`; neuer Fehler D056: Summe der Anteile
unter einem Oberrecht übersteigt nicht dessen Anteil. Vor den ersten Daten mit `oberrecht` umsetzen.

Akzeptanz: ADR 0004 ergänzt (sim-architekt); Negativtests für überbuchte oberste Ebene und zu großes Afterlehen.

## T15 – Keine historische Zukunft im Startzustand

ADR 0004, Nachtrag N9: Todesjahre nach dem Startjahr dürfen nicht in den Zustand (sonst stirbt eine Person
ohne Ereignis im historischen Jahr; widerspricht GDD „ab Spielstart entwickelt sich die Region frei“).
`PersonState` bekommt einen ausdrücklichen Lebensstand (`Ungeboren | Lebt | Tot`), `Gestorben` nur bei
Tod ≤ Startjahr; S003 prüft „nicht lebend“ (tot oder ungeboren) wie S002. Regel: Kein System löst etwas
aus Jahreszahlen nach dem Startjahr aus (in Skill `determinismus` bzw. Review-Checkliste aufnehmen).

Akzeptanz: Tests für Tod nach Startjahr (lebt, kein Todesjahr im Zustand), ungeborener Rechtsinhaber (S003);
Hash-Reflexionstest weiter grün; `dotnet test sim` grün.

## T16 – Speichern und Laden im Frontend

ADR 0006, Abschnitt 10: Dateien, Slots, `.bak`, Autosave und Chronik-Modus (genau ein Stand, kein Zurückladen)
gehören ins Frontend; der Kern arbeitet nur mit Streams. Schreiben auf die Platte im Hintergrund-Task
(Messung T13: Schreiben 35–65 ms, Laden 80–160 ms). Lademenü liest nur den Kopf (`SaveFormat.ReadHeader`).

Akzeptanz: Speichern und Laden aus dem Spiel; Prüfsumme in der Anzeige nach Laden gleich; Ablehnungsgründe
(L-Codes) verständlich angezeigt (Deutsch/Englisch).

## T17 – Strukturfingerabdruck über Aufzählungswerte

ADR 0006, Nachtrag N7: Jeder neue Wert einer gespeicherten Aufzählung erhöht die Formatversion. Der Wächter
erkennt das heute nicht. `StateSchema.Aufzaehlungen` in den Fingerabdruck aufnehmen.

Akzeptanz: Neuer Enum-Wert ohne Versionssprung macht `StrukturWaechterTests` rot.

## T18 – ADR „Im Spiel entstehende Objekte“

Zu offener Frage 19 (Nebenlinie = eigenes Haus) und ADR 0006, N2: Stammdaten im Spiel entstandener Häuser,
Orte und Rechte im Zustand, Schlüssel `haus-*n`, Hauptlinie des Spielers als Zustandsfeld.

Akzeptanz: ADR vorgeschlagen und vom Menschen freigegeben; Umsetzungsliste.

## T19 – Leistung Spielstand

ADR 0006, N6: Schreiben ~60 ms, Laden ~160–190 ms (Budget 50/150 ms) auf dem Messrechner. Maßnahmen in Reihenfolge:
Hintergrund-Komprimierung im Frontend, Lesen ohne `ToArray`, Schreibpuffer vorab bemessen, erst dann Binärformat.
Messung mit echtem Spielstand nach T16.

Akzeptanz: Budget eingehalten oder vom Menschen angepasst; Messung dokumentiert.

## T20 – Loader und Schemas Format 2

ADR 0007 ohne Abschnitt 6 (Rechtsstand), ADR 0004 N14, ADR 0006 N10. Enthält T14, Anteile als Bruch, das Stichjahr im
Spielstandkopf und das Migrationsskript. Nicht parallel zu T25 (beide erhöhen `SaveFormat.Version`).

Akzeptanz: Akzeptanzkriterien aus T14; Pflichttests aus ADR 0006 N10 (u. a. sechsmal 1/6 ergibt genau 1); zwei ganze
Truchsessenämter am selben Haus laden mit Warnung W012; dieselbe Überbuchung bei einer anderen Rechtsart ergibt D053;
alle Dateien in `data/` auf Format 2 migriert; `dotnet test sim` grün.

## T30 – Vergleich Bauernhaus: Blender-Skript gegen Meshy

Klärt den Vorschlag aus ADR 0003, Nachtrag N1. Ein Python-Skript erzeugt in Blender (headless) ein Bauernhaus
(Wetterau, um 1250) nach demselben Briefing wie das Meshy-Bauernhaus aus T11: Fachwerk mit Lehmflechtwerk, steiles
Strohdach, keine Glasfenster, kein Schornstein. Parameter mindestens: Länge, Breite, Dachneigung, Gefachteilung, Seed.
Beide Modelle durchlaufen dieselbe Nachbearbeitung (gleiche Höhe, höchstens 15.000 Dreiecke).

Das Skript liegt in `tools/assetgen/blender/` und gehört dem `asset-produzent` (Tabelle in `CLAUDE.md`).

Akzeptanz:
- Gleiche Parameter ergeben dasselbe Modell (gleiche Eckpunkte und Dreiecke); drei Varianten allein durch andere Parameter.
- Alle Modelle stehen mit Quelle und Lizenz im Manifest; GLB mit UVs und PBR-Materialien.
- `docs/qa/T30.md` vergleicht beide Wege: Vorschaubilder aus gleicher Kamera (35–60°, 30–80 m), Dreiecke, Dateigröße,
  Arbeitszeit, Kosten, Aufwand je weiterer Variante.
- Der `art-director` bewertet Silhouette, Material und Epoche und empfiehlt einen Weg je Objektart.
- Der Mensch entscheidet; der Lead trägt das Ergebnis in ADR 0003 ein (N1 angenommen oder abgelehnt).
