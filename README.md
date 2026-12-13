# BecomeACount – Projektgerüst für ein KI-Agenten-Team in Claude Code

Echtzeit-Aufbau- und Politikspiel im Reich 1250–1400 (Godot 4 + C#). Dieses Repository enthält alles,
damit ein Team aus Claude-Code-Agenten sofort mit dem Prototyp beginnen kann.

| Was | Wo |
|---|---|
| Projektregeln für alle Agenten | `CLAUDE.md` |
| 9 Agentenrollen | `.claude/agents/` |
| 3 Projekt-Skills (Determinismus, Asset-Pipeline, historische Quellen) | `.claude/skills/` |
| Berechtigungen | `.claude/settings.json` |
| MCP-Server (Godot, Blender) | `.mcp.json` |
| Spielkonzept als Markdown | `docs/GDD.md` |
| Architekturentscheidungen und Lizenz-Ampel für KI-Werkzeuge | `docs/adr/` |
| Styleguide | `docs/art/STYLEGUIDE.md` |
| Prototyp-Tickets T01–T10 | `docs/backlog/BACKLOG.md` |
| Simulationskern (C#) mit Determinismus-Tests | `sim/` |
| Godot-Projekt (C#) | `game/` |
| KI-Asset-Pipeline | `tools/assetgen/` |
| Lokale KI-Modelle auf der RTX 4080 Super einrichten | `docs/pipeline/LOKAL-EINRICHTEN.md` |
| Lizenzen: Code MIT, Inhalte CC BY-NC-SA 4.0 | `LICENSE`, `LICENSE-ASSETS.md` |

## 1. Voraussetzungen installieren

- **Godot 4.8 .NET** (die .NET-Variante). Andere Version nur per ADR: Godot-Version und `Godot.NET.Sdk` in `game/BecomeACount.Game.csproj` müssen übereinstimmen (ADR 0005).
- **.NET 10 SDK** (10.0.100 oder neuer, siehe `global.json`). Rider ab 2025.3.
- **Python 3.11+** (nur Standardbibliothek nötig)
- **Blender 4.x oder 5.x** (für die Modell-Nachbearbeitung)
- **Node.js** und **uv** (für die MCP-Server)
- **ComfyUI** mit FLUX.2 klein 9B (Standard-Bildanbieter, lokal) – Anleitung in `docs/pipeline/LOKAL-EINRICHTEN.md`
- **Git LFS** (für Modelle und Bilder, siehe `.gitattributes`)
- **Claude Code**

## 2. Repository einrichten

```bash
git init && git lfs install   # Git LFS vor dem ersten Commit einrichten
cp .env.example .env          # Schlüssel eintragen, nie committen
dotnet test sim               # muss grün sein
```

In `tools/assetgen/config.toml` den Blender-Pfad und die aktuellen Modellnamen der Anbieter prüfen.

Paketversionen für den Simulationskern stehen zentral in `sim/Directory.Packages.props`. Sicherheitsprüfung aller Pakete:

```bash
dotnet list BecomeACount.sln package --vulnerable --include-transitive
```

### IDE: JetBrains Rider

1. Rider installieren und beim ersten Start die Lizenz **„Non-commercial use“** wählen.
2. `BecomeACount.sln` im Repo-Wurzelverzeichnis öffnen. Sie enthält Simulationskern, Tests und Godot-Projekt.
3. In Godot das Addon **JetBrains Rider Integration** aus der Asset Library installieren und unter
   *Editor → Editoreinstellungen → Dotnet → Editor* Rider als externen Editor wählen.
4. Plugin **Claude Code** aus dem JetBrains Marketplace installieren. Unter Windows in
   *Settings → Tools → Claude Code → Networking* die Option „Accept connections from all network interfaces“ ausschalten.
5. Claude Code im Rider-Terminal im Repo-Wurzelverzeichnis starten: Änderungen der Agenten erscheinen dann im Diff-Fenster von Rider.

## 3. Skill-Bibliothek installieren

In Claude Code (Terminal):

```bash
claude plugin marketplace add gamedev-skills/awesome-gamedev-agent-skills
claude plugin install router@awesome-gamedev-agent-skills
claude plugin install godot@awesome-gamedev-agent-skills
claude plugin install disciplines@awesome-gamedev-agent-skills
claude plugin install workflows@awesome-gamedev-agent-skills
```

Die Agenten laden Skills daraus über das Feld `skills:` (z. B. `godot:godot-csharp`). Falls Claude Code einen Skill
nicht findet, steht das mit `claude --debug` im Log; dann den Namen so eintragen, wie `/` ihn in Claude Code anzeigt.
Fehlende Skills werden übersprungen, die Agenten funktionieren trotzdem.

## 4. MCP-Server (optional, aber empfohlen)

`.mcp.json` registriert zwei Server, Claude Code fragt beim ersten Start nach Freigabe:

- **godot**: Umgebungsvariable `GODOT_PATH` auf die Godot-Programmdatei setzen.
- **blender**: Blender-Addon installieren (`uvx mcp-for-blender install-addon`), in Blender aktivieren, Telemetrie in den Addon-Einstellungen abschalten.

Weitere optionale Server (Meshy, ComfyUI) stehen in `docs/adr/0003-ki-assets.md`.

## 5. Loslegen

Claude Code im Repo-Wurzelverzeichnis starten. Die Hauptsession ist der **Lead**. Erster Auftrag, zum Beispiel:

```text
Lies CLAUDE.md und docs/backlog/BACKLOG.md. Starte den Prototyp: Gib T01 an sim-programmierer,
T07 an art-director und asset-produzent, T09 an historiker. Lass jedes Ergebnis von qa-tester prüfen
und berichte mir danach, was fertig ist und welche Fragen offen sind.
```

### Variante: Agent-Teams (experimentell)

Für Aufgaben, bei denen sich Rollen direkt abstimmen sollen (z. B. Review, Fehlersuche), in `.claude/settings.local.json`:

```json
{ "env": { "CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS": "1" } }
```

Dann z. B.: *„Erstelle ein Agent-Team mit sim-architekt, sim-programmierer und qa-tester für T02.“*
Achtung: Teammitglieder übernehmen das Feld `skills:` nicht, sie laden Skills aus den Projekt- und Nutzereinstellungen.
Agent-Teams verbrauchen deutlich mehr Tokens als Subagenten.

## 6. KI-Assets

Ablauf und Befehle: `.claude/skills/asset-pipeline/SKILL.md`. Kurz:

```bash
python tools/assetgen/run.py neu bauernhaus-01 --art gebaeude --titel "Bauernhaus" --brief "small timber-framed farmhouse, thatched roof"
python tools/assetgen/run.py bild bauernhaus-01 --anzahl 4
python tools/assetgen/run.py modell bauernhaus-01 --bild assets/concepts/bauernhaus-01/bauernhaus-01_v02.png
python tools/assetgen/run.py nachbearbeiten bauernhaus-01 --hoehe 6.5
python tools/assetgen/run.py status bauernhaus-01 freigegeben --von art-director
python tools/assetgen/run.py einbinden bauernhaus-01
python tools/assetgen/run.py bericht     # Grundlage für die Steam-KI-Offenlegung
```

Welche Anbieter erlaubt sind, regelt die Lizenz-Ampel in `docs/adr/0003-ki-assets.md`
(u. a.: Hunyuan3D-Gewichte sind in der EU nicht lizenziert).
