# ADR 0005: .NET 10 und Godot 4.8 als Zielplattform

Datum: 13.12.2026 · Status: angenommen (13.12.2026) · Bezug: ADR 0001 (Engine), ADR 0002 (Simulationskern), Skill `determinismus`

## Kontext

- Der Mensch hat auf **Godot 4.8 stable (.NET/mono, portabel)** umgestellt und in `game/BecomeACount.Game.csproj`
  `Godot.NET.Sdk/4.8` eingetragen (vorher 4.7.2). ADR 0001 nennt noch „Godot 4.7“; dort steht auch die Regel,
  dass Godot-Version und `Godot.NET.Sdk`-Version übereinstimmen müssen.
- Alle drei Projekte (`sim/src/BecomeACount.Sim`, `sim/tests/BecomeACount.Sim.Tests`, `game/`) zielen auf `net8.0`.
- Installiert: .NET SDK 9.0.321; Laufzeiten 8.0.34, 9.0.23, 10.0.16. `dotnet test sim` ist grün.
- .NET 8 (LTS) ist seit 10.11.2026 ohne Support. .NET 10 ist das aktuelle LTS (Support bis November 2028).
  .NET 9 (STS) endet ebenfalls im November 2026 und kommt nicht in Frage.

### Befunde (geprüft am 13.12.2026)

1. **Godot 4.8 verlangt .NET 10.** Release-Notes Godot 4.8, Abschnitt .NET: „Upgrade packages and minimum TFM
   required to .NET 10.0 … Godot 4.7 used .NET 8.0 as a baseline … Godot now requires .NET 10.“ C# 13 und 14
   sind damit voll nutzbar. Visual Studio 2022 reicht nicht mehr (betrifft uns nicht, IDE ist Rider).
2. **NuGet:** `GodotSharp 4.8.0` und `GodotSharpEditor 4.8.0` enthalten nur `lib/net10.0`
   (zum Vergleich: 4.6.0 und 4.7.0 hatten `net8.0`). `Godot.NET.Sdk` gibt es als `4.8.0` (stable, sowie
   Vorabversionen `4.8.0-dev.*`, `-beta.*`, `-rc.*`). Ein `4.8.1` existiert noch nicht.
3. **Die lokale Godot-Installation** (`GODOT_PATH` → `Godot_v4.8-stable_mono_win64`) bringt Editor-Werkzeuge und
   `GodotPlugins` mit `runtimeconfig.json` `tfm: net10.0`, Framework `Microsoft.NETCore.App 10.0.0`. Der Editor
   selbst braucht also die .NET-10-Laufzeit (vorhanden: 10.0.16) und zum Bauen des Spielprojekts das .NET-10-SDK.
4. **Lokale Restore-Versuche** (Scratchpad, Minimalprojekt mit Godot.NET.Sdk, SDK 9.0.321):

   | Sdk-Angabe | TargetFramework | Ergebnis |
   |---|---|---|
   | `Godot.NET.Sdk/4.8` | net8.0 | Warnung MSB4241 („4.8“ wurde in „4.8.0“ aufgelöst), dann Fehler NU1202: GodotSharp 4.8.0 nicht mit net8.0 kompatibel, unterstützt nur net10.0 |
   | `Godot.NET.Sdk/4.8.0` | net8.0 | Fehler NU1202 (wie oben, ohne MSB4241) |
   | `Godot.NET.Sdk/4.8` | net9.0 | Fehler NU1202 |
   | `Godot.NET.Sdk/4.8` | net10.0 | Fehler NETSDK1045: das SDK 9 kann net10.0 nicht als Ziel verwenden |

   Folge: **Das Spielprojekt `game/` ist im jetzigen Zustand nicht baubar**, weder in Godot noch in Rider
   (die Wurzel-Solution `BecomeACount.sln` enthält `game/`). `dotnet test sim` ist nur deshalb grün, weil
   `sim/BecomeACount.Sim.sln` das Spielprojekt nicht enthält.
5. **Export-Ziele:** Windows und Linux (unsere Ziele) werden mit C# unterstützt; die Exportvorlagen müssen
   zur Editor-Version 4.8 passen. C#-Export für Web ist weiterhin nicht verfügbar (für Familia nicht relevant).
   Android/iOS mit C# bleiben experimentell (nicht relevant).

## Entscheidung

1. **Godot 4.8 stable (.NET)** ist die Engine-Version. ADR 0001 bleibt in der Sache gültig (Godot + C#);
   seine Versionsangabe „Godot 4.7“ wird durch dieses ADR ersetzt. ADR 0001 wird nicht umgeschrieben.
2. **Alle Projekte zielen einheitlich auf `net10.0`**: Simulationskern, Tests und Spielprojekt.
   - Für `game/` ist das zwingend (Befund 1–4).
   - Für `sim/` wäre `net8.0` technisch möglich (eine net8.0-Bibliothek lässt sich aus net10.0 referenzieren),
     wir stellen trotzdem um: Das Spiel lädt den Kern in der .NET-10-Laufzeit von Godot. Die Determinismus-Tests
     sollen auf derselben Laufzeit laufen wie das ausgelieferte Spiel, nicht auf einer Laufzeit ohne Support.
     Ein einheitliches Ziel vermeidet außerdem zwei Sprachstände (C# 12 im Kern, C# 14 im Frontend).
3. **SDK-Angabe exakt:** `Godot.NET.Sdk/4.8.0` statt `4.8`. „4.8“ funktioniert zwar (NuGet normalisiert auf
   4.8.0), erzeugt aber bei jedem Restore die Warnung MSB4241. Patch-Updates von Godot (4.8.1 …) werden
   bewusst zusammen mit der Editor-Version angehoben (Regel aus ADR 0001).
4. **`global.json` im Repo-Wurzelverzeichnis** legt das SDK fest:

   ```json
   {
     "sdk": {
       "version": "10.0.100",
       "rollForward": "latestFeature",
       "allowPrerelease": false
     }
   }
   ```

   Mindestens 10.0.100, jedes neuere 10.0.x-Feature-Band erlaubt, kein Sprung auf SDK 11/12. Wer nur SDK 9 hat,
   bekommt sofort eine klare Fehlermeldung statt NU1202/NETSDK1045. Godot ruft `dotnet build` im Ordner `game/`
   auf und beachtet die `global.json` darüber ebenfalls; Rider auch.
5. **Laufzeitwechsel ist kein Determinismus-Thema, solange die Regeln aus dem Skill `determinismus` gelten.**
   Ganzzahl-Arithmetik, `DeterministicRandom`, sortierte Iteration und eigene Ids verhalten sich in .NET 8 und 10
   gleich. Laufzeitabhängig wären nur verbotene Dinge (Gleitkomma-Feinheiten, `string.GetHashCode`,
   Dictionary-Reihenfolge) sowie die **instabile Sortierung** von `List<T>.Sort`/`Array.Sort` bei gleichen
   Schlüsseln. Ergänzende Regel: Sortieren für Spiellogik nur mit eindeutigem Schlüssel (z. B. Id als letzter
   Vergleich) oder mit `OrderBy` (stabil). Im Multiplayer bringen alle Clients dieselbe, im Export
   mitgelieferte Laufzeit mit.

## Folgen

- Entwickler brauchen das **.NET 10 SDK** (aktuelles 10.0.x; Laufzeit 10.0.16 ist bereits da, das SDK fehlt).
  SDK 9 kann parallel installiert bleiben, wird aber durch `global.json` im Repo nicht mehr gewählt.
- **Rider** muss .NET 10 kennen (ab Rider 2025.3; aktuelle Version verwenden). In Rider unter
  *Settings → Build, Execution, Deployment → Toolset and Build* die .NET-CLI aus `C:\Program Files\dotnet`
  nutzen, damit `global.json` greift.
- **CI** (noch nicht vorhanden): beim Einrichten `actions/setup-dotnet` mit `global-json-file: global.json`.
- Kernsprache wird C# 14. Neue Sprachmittel sind erlaubt; für die Determinismus-Regeln ändert sich nichts.
- `TreatWarningsAsErrors` im Kern: Neue Analyzer-Warnungen des SDK 10 können den Build brechen. Sie werden
  behoben, nicht pauschal unterdrückt.
- Testpakete in `sim/Directory.Packages.props` (Microsoft.NET.Test.Sdk 17.11.1, xunit 2.9.2,
  xunit.runner.visualstudio 2.8.2, coverlet.collector 6.0.2) sollten auf net10.0 laufen; ungeprüft, weil lokal
  kein SDK 10 vorhanden ist. Falls nicht, auf die jeweils aktuelle Version anheben und danach
  `dotnet list BecomeACount.sln package --vulnerable --include-transitive` ausführen.
- Nächster Versionswechsel: .NET 10 endet im November 2028. Ein Wechsel auf .NET 12 (LTS) folgt, wenn Godot
  es verlangt oder der Support endet; jeweils mit neuem ADR. Die Projektlaufzeit (fünf Generationen Spielzeit,
  mehrere Jahre Entwicklung) macht mindestens einen weiteren Wechsel wahrscheinlich.

## Umstellungsliste (nach Freigabe durch den Menschen)

| Datei | Änderung | zuständig |
|---|---|---|
| `global.json` (neu, Wurzel) | Inhalt wie in Entscheidung 4 | Lead |
| `sim/src/BecomeACount.Sim/BecomeACount.Sim.csproj` | `<TargetFramework>net10.0</TargetFramework>` | `sim-programmierer` |
| `sim/tests/BecomeACount.Sim.Tests/BecomeACount.Sim.Tests.csproj` | `<TargetFramework>net10.0</TargetFramework>` | `qa-tester` |
| `sim/Directory.Packages.props` | nur falls nötig: Testpakete anheben (siehe Folgen) | `sim-programmierer` |
| `game/BecomeACount.Game.csproj` | `Sdk="Godot.NET.Sdk/4.8.0"`, `<TargetFramework>net10.0</TargetFramework>` | `godot-programmierer` |
| `game/project.godot` | Kommentar Zeile 2 auf „Godot 4.8 (.NET)“; `config/features` auf `"4.8"` (setzt der Editor beim Öffnen und Speichern auch selbst) | `godot-programmierer` |
| `README.md` Abschnitt 1 | „Godot 4.7 .NET“ → „Godot 4.8 .NET“; „.NET 8 SDK“ → „.NET 10 SDK (10.0.100 oder neuer, siehe `global.json`)“; Hinweis: Rider ab 2025.3 | Lead |
| `CLAUDE.md` Zeile 13 | „C# (.NET 8)“ → „C# (.NET 10)“ | Lead |
| `CLAUDE.md` Zeile 14 | „Godot 4.7 (.NET)“ → „Godot 4.8 (.NET)“ | Lead |
| `.claude/agents/godot-programmierer.md` Zeile 16 | „Godot 4.7, C#“ → „Godot 4.8, C#“ | Lead |
| `.claude/agents/sim-architekt.md` Zeile 12 | „.NET 8“ → „.NET 10“ | Lead |
| `.claude/agents/sim-programmierer.md` Zeile 10 | „.NET 8“ → „.NET 10“ | Lead |
| `.claude/skills/determinismus/SKILL.md` | Regel ergänzen: Sortierung für Spiellogik nur stabil (`OrderBy`) oder mit eindeutigem Schlüssel | Lead |
| `docs/adr/0001-engine-godot-csharp.md` | nicht ändern; Versionsangabe gilt durch ADR 0005 als ersetzt | – |
| `docs/adr/0002-simulationskern.md` | nicht ändern; „.NET 8“ gilt durch ADR 0005 als ersetzt | – |

Abnahme der Umstellung:

1. `dotnet --version` im Repo-Wurzelverzeichnis zeigt 10.0.x.
2. `dotnet test sim` grün, insbesondere `GleicherSeed_ErgibtNachHundertJahrenGleicheSumme`.
3. Die Prüfsumme dieses Tests ist vor und nach der Umstellung gleich (vorher auf net8.0 notieren, nachher
   auf net10.0 vergleichen). Abweichung heißt: Es gibt eine laufzeitabhängige Stelle im Kern; Fehler suchen,
   nicht die Erwartung anpassen.
4. `dotnet build BecomeACount.sln` ohne Fehler und ohne MSB4241.
5. `godot --headless --path game --build-solutions --quit` ohne Fehler.
6. Ein Testexport für Windows (Exportvorlagen 4.8 .NET) startet.

## Offene Risiken

- Testpaket-Kompatibilität mit net10.0 nicht lokal verifiziert (kein SDK 10 installiert).
- Neue SDK-10-Analyzer können wegen `TreatWarningsAsErrors` im Kern Arbeit verursachen.
- Exportvorlagen 4.8 (.NET) müssen separat installiert werden; Linux-Export wurde nicht getestet.
- Bis zur Umstellung ist `game/` nicht baubar; Tickets für `godot-programmierer` und `ui-programmierer`
  sind bis dahin blockiert.
