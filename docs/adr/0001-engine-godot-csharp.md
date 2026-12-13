# ADR 0001: Godot 4 mit C# als Engine

Datum: 08.12.2026 · Status: angenommen

## Kontext

Der Code entsteht fast vollständig durch KI-Agenten (Claude Code). Gewünscht sind solide Indie-Optik in 3D
(Detailkarte, später Schlachtkarte), viel Benutzeroberfläche, Open Source bevorzugt. Verglichen wurden
Godot 4, Unity 6, Unreal 5 und Bevy.

## Entscheidung

Godot 4.7 (.NET) mit C#. Die Spiellogik lebt in einem engine-unabhängigen C#-Kern (ADR 0002).

## Begründung

- Open Source (MIT), keine Lizenzkosten oder Umsatzbeteiligung.
- Szenen (`.tscn`) und Ressourcen (`.tres`) sind Textdateien: Agenten können sie lesen, bearbeiten und diffen.
- Headless-Betrieb für Builds und Tests.
- Starkes UI-System (Control-Nodes, Themes) für ein oberflächenlastiges Strategiespiel.
- Beste Abdeckung durch die Skill-Bibliothek `awesome-gamedev-agent-skills` (16 Godot-Skills inkl. C#).
- Unreal: Binärdateien und Blueprints für Agenten schlecht zugänglich. Unity: proprietär, editorlastig.
  Bevy: häufige API-Brüche, für ein mehrjähriges Projekt zu riskant.

## Folgen

- 3D-Grafik bewusst in solider Indie-Optik; viele gleiche Objekte über MultiMesh, LOD über den Godot-Import.
- Weil der Kern C# ist, bleibt ein späterer Wechsel zu Unity möglich, ohne die Spiellogik neu zu schreiben.
- Godot-Version und `Godot.NET.Sdk`-Version in `game/BecomeACount.Game.csproj` müssen übereinstimmen.
- Im Prototyp (Backlog T01–T10) wird geprüft, ob Kartenwechsel, Ladezeiten und Leistung reichen.
