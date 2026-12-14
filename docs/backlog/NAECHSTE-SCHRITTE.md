# Nächste Schritte (Stand 13.12.2026, Abend)

Übergabe für die nächste Claude-Code-Sitzung. Nach Erledigung aktualisieren oder löschen.

## Stand

- **Plattform:** .NET 10, Godot 4.8 (ADR 0005, abgenommen 6/6, Windows-Export läuft).
- **Kern:** 237 Tests grün.
  - Loader für Inhaltsdaten (ADR 0004) und Startzustand aus Daten (T12, T15).
  - Spielstände (ADR 0006, T13): ein Spielstand umfasst den vollständigen Zustand mit Befehlswarteschlange.
  - Strukturwächter, auch über Aufzählungswerte (T17).
- **Referenzprüfsummen:**
  - T02 (150 Jahre, Seed 42, mit Befehlen): `AAEA04BA05274737`. Alte Feldliste vor ADR 0006: `34883C0788EEC69D`.
  - Godot-Prüflauf `godot --headless --path game -- --tage=400 --verkauf=100`: `FAB50FE1240EA6B2`.
- **Frontend:** Prototyp-HUD (T04) mit Pause, 1x/4x/16x, „Getreide verkaufen“ und Meldungsliste. Mit Fenster ausprobiert (14.12.2026), Knöpfe funktionieren.
- **Daten:** Wetterau 1250 mit Trais als Heimatort, dazu Gambach, Münzenberg (Stadt und Burg), Arnsburg und Ober-Hörgern. 9 Häuser, 13 Personen, 13 Rechte. Recherche in `docs/historie/wetterau-1250.md`.
- **Lokale Quellen** (`quellen-lokal/`, nicht im Repo):
  - Baur als Text: `baur-ocr.txt`, Heft 1 bis 1299.
  - LAGIS-Auszüge: Trais, Gambach, Ober-Hörgern.

## Erledigt heute

| Commit | Inhalt |
|---|---|
| `55f200d`, `c5b1a8a` | Umstellung auf .NET 10 / Godot 4.8, Windows-Export (ADR 0005) |
| `98f19c6`, `6aa159a` | ADR 0004 und 0006 angenommen, Heimatort Trais |
| `6401d91` | T02 Langzeit-Determinismus und CI-Workflow (`.github/workflows/sim-tests.yml`) |
| `bb07d10`, `652fab0` | Wetterau-Daten, Funde aus LAGIS und Baur |
| `53979df` | T03 Loader |
| `2793640`, `6e682e4` | T12 Startzustand, T15 keine historische Zukunft |
| `cc10b31`, `865812e` | T13 Spielstände und QA-Nachbesserungen |
| `dcea10a` | T17 Fingerabdruck über Aufzählungen |
| `8f7bfe6` | T04 Godot bindet den Kern ein |
| `2e98d43`, `dd34b8b`, `ac2922f` | Chronik-Vorschlag, Nachträge zu ADR 0004 und 0006, Tickets T14–T19 |
| (dieser) | Antworten des Menschen auf offene Fragen 3–8, 10, 15–20; diese Übergabe |

## Für den Menschen

1. ~~Spiel einmal mit Fenster starten~~ erledigt 14.12.2026: Spiel startet, Knöpfe funktionieren.
2. **CI prüfen** (kein eigenes Ubuntu nötig, läuft auf GitHub; im Browser unter Actions nachsehen): Ist der Workflow „sim-tests“ auf GitHub unter Ubuntu und Windows grün? Das ist die erste Prüfung, ob die Prüfsummen auf Linux gleich sind.
3. **Entscheiden:**
   - **E1–E5 Chronik** (`docs/design/chronik.md`, Abschnitt 12). Empfehlung:
     - E1: kein vollständiges Meldungsprotokoll
     - E2: Ereignisse der KI-Häuser der Region festhalten
     - E3: Geburt, Tod und Heirat aus `PersonState` ableiten
     - E4: Meldungen 1 Spieljahr, höchstens 500
     - E5: Endchronik automatisch
   - **Frage 21** (Verweisarten der Chronik): Empfehlung des sim-architekten steht in der Frage.
   - **Frage 13** wird mit E1–E5 beantwortet.
4. **Prüfen:** Titel und Herausgeber der Eppsteiner Lehnsverzeichnisse (Paul Wagner). Der historiker hat sie aus dem Gedächtnis ergänzt (`data/regionen/wetterau/haeuser.json`, `haus-eppstein`).
5. **Quellen** (nach Empfehlung des historikers):
   - LAGIS nur noch für **Münzenberg** und **Eberstadt (Lich)**, jeweils nur die Abschnitte Namensformen/Ersterwähnung, Herrschaft, Besitz, Kirche, Siedlungsplätze/Wüstungen sowie die Adresse.
   - Küther 1959 (bestellt, ca. 20.12.).
   - Löffler 1994, Band 2 (Fernleihe; viele Regesten zu Hörgern und Trais).
   - Später, für einen Start um 1300: Baur ab 1300.

## Antworten des Menschen umsetzen (Lead verteilt)

| Frage | Antwort (Kurzform) | Auftrag |
|---|---|---|
| 3 Mahnwesen | Nach der Klage folgt die Drohung mit Lehnsentzug, notfalls Fehde. Die Stufenleiter gilt für alle Pflichten, Pflichten sind an Lehnsnehmer delegierbar. Verweigern ist möglich. Aushandeln, wenn das Oberhaupt vor Ort ist, sonst entscheidet der Verwalter. | game-designer: Spezifikation Mahnwesen/Pflichten |
| 4 Spannen | zufällig je Partie | bereits so umgesetzt; ADR 0004 „vorläufig“ streichen (sim-architekt) |
| 5 Stand | Reichsministerialen sind `herr`; Häuser oberhalb der Leiter wie vorgeschlagen | historiker: Plausibilität prüfen |
| 6 Geld | eine Rechnungsmark für das ganze Spiel | game-designer: Werte in `werte.md` (Heller ½, Schilling 12, Pfund 240, Mark 160 Pfennig, vorläufig aus T12) |
| 7 Pflichten an Rechten | Frage ausführlicher stellen, mit Folgen je Entscheidung | sim-architekt: Frage neu formulieren |
| 8 Startjahre | eigener Datensatz je Stichjahr | sim-architekt: ADR-0004-Nachtrag |
| 10 Erbfall 1255 | darf ausbleiben; kein festes Ereignis, Erbfall ergibt sich aus der Erbfolge, Falkensteins Käufe sind KI-Handlungen | historiker/game-designer: keine Ereignisdaten für 1255 und die Käufe |
| 15 Todesjahre | nicht bindend (T15), im Kompendium richtigstellen | historiker: historische Daten fürs Kompendium vorsehen (Format klären) |
| 16 Glossar | eigene `art` | sim-architekt (Format) + sim-programmierer (Loader) + historiker (Inhalt) |
| 17 Reichshofämter | Empfehlung angenommen, Widersprüche gemeinsam klären | sim-architekt: Format |
| 18 Region | erst nördliche Wetterau (Mensch prüft noch einmal) | historiker: `ausdehnung` setzen, **wartet** |
| 19 Nebenlinien | eigenes Haus | T18: ADR „Im Spiel entstehende Objekte“ |
| 20 Verstorbene | bleiben im Zustand | in ADR 0006 vermerken |

## Danach: Aufträge in dieser Reihenfolge

1. **Antworten verteilen** (Tabelle oben). Format-Themen (8, 16, 17) bündelt der sim-architekt in **einem** ADR-0004-Nachtrag oder einem neuen ADR.
2. **T18** ADR „Im Spiel entstehende Objekte“ (sim-architekt). Danach **Chronik umsetzen** nach Entscheidung E1–E5, Prototyp-Umfang laut `chronik.md` (sim-programmierer).
3. **T14** Anteilsprüfung Afterlehen (D056), vor den ersten Daten mit `oberrecht`.
4. **T05/T06** Detailkarte und Regionalkarte (godot-programmierer). **T16** Speichern/Laden im Frontend, danach **T19** Leistung neu messen.
5. **T07/T08/T11** Asset-Pipeline: Mensch richtet lokale Modelle ein (T11), dann art-director/asset-produzent.
6. **T10** Prototyp-Bericht.

## Merkposten

- Godot-Läufe von Agenten können hängen bleiben. Nach einem Auftrag Godot-Prozesse prüfen; der Editor des Menschen bleibt unangetastet. In der CI Zeitlimit setzen.
- Subagenten, die mit „wartet auf eigene Hintergrundarbeit“ enden, liefern keinen zweiten Bericht. Stand selbst prüfen und den Agenten beenden.
- Export: `build/windows/` vor dem Export anlegen. Release-Export enthält Debug-Symbole (vor einer Veröffentlichung abschalten).
- Start aus `data/` im Spiel (statt `CreatePrototype`) braucht eine Entscheidung, wie die Daten in den Export kommen (`res://` oder `user://`).
- xunit 2.9.2 ist als Legacy markiert; Wechsel auf xunit.v3 als eigenes Ticket, nicht dringend.
- Spielstand-Leistung leicht über Budget (Schreiben ~60 ms, Laden ~160–190 ms); bewusst bis T19 hingenommen.
- Frage 22 (Form des Familienbuchs in der Epoche) an den historiker geben, blockiert nichts.
