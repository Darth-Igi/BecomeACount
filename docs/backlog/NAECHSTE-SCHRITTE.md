# Nächste Schritte (Stand 13.12.2026)

Übergabe für die nächste Claude-Code-Sitzung. Nach Erledigung aktualisieren oder löschen.

## Erledigt

| Commit | Inhalt |
|---|---|
| `2dc16d8` | Projektgerüst, mit GitHub-Repo `Darth-Igi/BecomeACount` verbunden |
| `1702b30` | **T01** Ereignisliste, Zinstermine, Mahnstufen (23 Tests grün) |
| `70ef8fb` | **T03** Teil 1: ADR 0004 Datenformat und JSON-Schemas in `data/schema/` (vorgeschlagen) |
| `d343cbd`, `dbff212` | **T09** Heimatort-Kandidaten, Empfehlung **Trais** (`docs/historie/heimatort.md`), Quellenbeschaffung |
| `c22f8da` | ADR 0005: Godot 4.8 verlangt .NET 10 (vorgeschlagen) |

Lokale Quellen liegen in `quellen-lokal/` (per `.gitignore` ausgeschlossen): Baur-PDF, `lagis-trais.txt`, `lagis-vorlage.txt`.

## Vor dem Neustart (Mensch)

1. .NET 10 SDK installieren: `winget install Microsoft.DotNet.SDK.10`
2. Claude Code und Rider neu starten (neue PATH-Einträge für Godot, Poppler, SDK).

## Nach dem Neustart: prüfen

```bash
dotnet --list-sdks          # 10.0.x muss erscheinen
godot --version             # 4.8 … mono
pdftoppm -v                 # Poppler für den historiker
git lfs install             # einmalig im Repo, bevor die ersten Bilder/Modelle committet werden
                            # (Stand 8097f47 ist gepusht; bisher keine Binärdateien im Repo)
```

## Offene Entscheidungen des Menschen

1. **ADR 0005** freigeben (Umstellung auf .NET 10 / Godot 4.8). Blockiert alles, was `game/` baut (T04, T05, T06, T08).
2. **ADR 0004** (Datenformat) freigeben. Blockiert den Loader (T03 Teil 2) und die Trais-Daten.
3. **Heimatort**: Trais bestätigen (offene Frage 9).
4. Übrige Fragen 3–8, 10, 11 in `docs/design/offene-fragen.md`. Sie blockieren nichts.

## Danach: Aufträge in dieser Reihenfolge

1. **Umstellung nach ADR 0005**: Umstellungsliste im ADR abarbeiten (csproj auf net10.0, `Godot.NET.Sdk/4.8.0`,
   `global.json`, `project.godot`, README, CLAUDE.md, Agentendateien, Skill `determinismus`).
   Abnahme: `dotnet test sim` grün, `godot --headless --path game --build-solutions --quit` fehlerfrei,
   Prüfsumme des 100-Jahre-Tests gleich wie unter net8.0.
   Hinweis: In `game/BecomeACount.Game.csproj` liegt eine noch nicht committete Änderung des Menschen (`Godot.NET.Sdk/4.8`).
2. **T02** Determinismus-Harness (sim-programmierer, qa-tester).
3. **T03 Teil 2** Loader nach ADR 0004 (sim-programmierer), erst nach T02, weil beide in `sim/` arbeiten.
4. Parallel **historiker**: Wetterau-Daten im Format aus ADR 0004 (Trais, Gambach, Häuser Münzenberg, Falkenstein, Hanau),
   `data/README.md` auf ADR 0004 verweisen lassen, LAGIS-Auszüge und Baur auswerten.
5. Nach der Umstellung: **T04** Godot bindet den Kern ein (godot-programmierer).

## Quellenarbeit (Mensch, läuft nebenher)

- LAGIS-Auszüge nach `quellen-lokal/lagis-vorlage.txt` für Gambach, Heuchelheim, Hörgern, Münzenberg, Eberstadt, Wüstungen
  (Liste in `docs/historie/heimatort.md`, Abschnitt „Beschaffung und Ablage der Quellen“).
- Baur: Treffer aus dem Ortsregister in `quellen-lokal/baur-treffer.txt`, oder der historiker durchsucht das PDF selbst (Poppler).
- Küther 1959 ist bestellt (ca. 20.12.2026). Löffler 1994 per Fernleihe.
