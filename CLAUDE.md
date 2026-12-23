# BecomeACount – Projektregeln für alle Agenten

**BecomeACount** ist ein Echtzeit-Aufbau- und Politikspiel im Heiligen Römischen Reich, 1250–1400. Der Spieler führt eine
Familia über rund fünf Generationen vom Bauern oder Dienstmann in den Grafenstand.
„Familia“ ist ein Begriff der Spielwelt (die Blutlinie des Spielers), nicht der Projektname: In Code und Texten
bleibt er so stehen. Projekt, Namensräume und Dateien heißen `BecomeACount`.
**Quelle der Wahrheit für das Spieldesign: `docs/GDD.md`.** Entscheidungen stehen in `docs/adr/`.

## Architektur (nicht verhandelbar ohne neue ADR)

| Ordner | Inhalt | Regel |
|---|---|---|
| `sim/` | Simulationskern in C# (.NET 10), engine-unabhängig | gesamte Spiellogik; deterministisch; keine Godot-Abhängigkeit |
| `game/` | Godot 4.8 (.NET), Frontend | nur Darstellung, Eingabe, Audio; Spieleraktionen werden zu Befehlen (`ICommand`) an den Kern |
| `data/` | Inhalte als JSON: Regionen, Häuser, Orte, Ereignisse, Startpunkte | datengetrieben, nie fest im Code; jede Angabe mit `quelle: belegt \| ergaenzt` |
| `tools/assetgen/` | KI-Asset-Pipeline | einziger erlaubter Weg zu Bild- und 3D-Anbietern |
| `assets/` | Konzeptbilder, Rohmodelle, nachbearbeitete Modelle, `manifest.json` | jedes Asset steht im Manifest |
| `docs/` | GDD, ADRs, Styleguide, Backlog, Designwerte, Historie | Deutsch |

## Determinismus (Kurzfassung, Details im Skill `determinismus`)

- In `sim/` keine `float`/`double`/`decimal`-Rechnung für Spielzustand. Ganzzahlen, Promille, Festkomma.
- Zufall nur über `DeterministicRandom` aus dem Zustand. Nie `System.Random`, `Guid.NewGuid`, `DateTime.Now`.
- Sammlungen beim Iterieren stabil sortieren (nach Id). Kein `Dictionary`-Iterieren ohne Sortierung.
- Jede Zustandsänderung durch den Spieler läuft über einen Befehl mit Tick.
- Neue Zustandsfelder in `Write`/`Read` aufnehmen (eine Feldliste für Hash und Spielstand, ADR 0006), `SaveFormat.Version` erhöhen. `dotnet test sim` muss grün sein.

## Befehle

```bash
dotnet test sim                                   # Simulationskern testen (Pflicht vor jedem Abschluss)
godot --headless --path game --build-solutions --quit   # C#-Projekt in Godot bauen
python tools/assetgen/run.py --help               # Asset-Pipeline
python tools/assetgen/run.py liste                # Asset-Status
```

## Rollen und Dateibesitz

Die Hauptsession ist der **Lead**: Sie plant, schneidet Tickets in `docs/backlog/`, delegiert an die
Subagenten in `.claude/agents/` und fasst Ergebnisse zusammen. Sie implementiert nicht selbst, wenn
ein passender Agent existiert. Jeder Agent schreibt nur in seine Bereiche:

| Agent | schreibt in |
|---|---|
| `game-designer` | `docs/design/`, `docs/GDD.md` (nur nach Rückfrage beim Menschen) |
| `historiker` | `docs/historie/`, `data/` (Inhalte, Quellen) |
| `sim-architekt` | `docs/adr/`, Schnittstellen in `sim/src/` |
| `sim-programmierer` | `sim/` |
| `godot-programmierer` | `game/` außer `game/ui/` |
| `ui-programmierer` | `game/ui/`, Übersetzungen |
| `art-director` | `docs/art/`, `tools/assetgen/styles.toml`, Freigaben im Manifest |
| `asset-produzent` | `assets/`, `game/assets/` (nur über `assetgen einbinden`), `tools/assetgen/blender/` |
| `qa-tester` | `docs/qa/`, `sim/tests/`, `game/tests/` |

Zwei Agenten bearbeiten nie gleichzeitig dieselbe Datei. Bei Überschneidung entscheidet der Lead.

## Arbeitsweise

- Ein Ticket pro Auftrag. Jedes Ticket hat Akzeptanzkriterien; erst wenn sie erfüllt und Tests grün sind, ist es fertig.
- Kleine, nachvollziehbare Commits mit Ticketnummer, z. B. `T02: Determinismus-Harness`.
- Unklare Designfragen nicht raten: als offene Frage in `docs/design/offene-fragen.md` eintragen und dem Lead melden.
- Designwerte (Preise, Raten, Wahrscheinlichkeiten) sind keine Quellenwerte. Sie stehen gesammelt in `docs/design/werte.md`.
- Sprache: Kommentare und Doku Deutsch. Technische Bezeichner Englisch, Fachbegriffe der Epoche Deutsch (`Lehen`, `Vogtei`, `Pfennig`, `Scheffel`).

## Assets und KI-Inhalte

- Bild- und 3D-Anbieter nur über `tools/assetgen/run.py`. Kein direktes Aufrufen von APIs, kein Umgehen des Manifests.
- **`.env` nie lesen, ausgeben oder committen.** Die Pipeline liest die Schlüssel selbst.
- BecomeACount ist nicht-kommerziell und Open Source. Nur Anbieter und Modelle aus `docs/adr/0003-ki-assets.md` (Lizenz-Ampel grün oder gelb mit Freigabe). Tencent-Hunyuan-Gewichte sind in der EU nicht lizenziert: nie lokal verwenden.
- Namensnennungen (z. B. CC BY 4.0) gehören in die Credits; `run.py bericht` listet sie.
- Keine Prompts mit Namen lebender Künstler, keine Nachbildung geschützter Werke, keine realen lebenden Personen.
- Eingebunden wird nur, was der `art-director` freigegeben hat (Platzhalter im Prototyp: `--ungeprueft`).

## Historische Inhalte

Was belegt ist, wird übernommen und mit Quelle versehen. Was nicht belegt ist, wird plausibel ergänzt und
als `ergaenzt` markiert. Anachronismen aus `docs/GDD.md` (Abschnitt Korrekturen) nie verwenden.
