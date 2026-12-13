# Abnahme ADR 0005 (.NET 10, Godot 4.8)

Datum: 2026-12-13. Rechner: Windows 11, SDK 10.0.405, Laufzeit 10.0.16, Godot 4.8.stable.mono. Nicht committet.
Änderung durch QA: `sim/tests/.../BecomeACount.Sim.Tests.csproj` auf `net10.0`.

| Nr | Kriterium | Befehl | Ergebnis |
|---|---|---|---|
| 1 | SDK 10.0.x im Repo-Wurzelverzeichnis | `dotnet --version` | bestanden: 10.0.405 |
| 2 | Tests grün | `dotnet test sim` | bestanden: 23 von 23, 0 Fehler (net10.0) |
| 3 | Prüfsummen gleich | `dotnet run -p:Tfm=net10.0` (hashprobe) | bestanden, siehe Tabelle |
| 4 | Solution baut | `dotnet build BecomeACount.sln` | bestanden: 0 Fehler, 0 Warnungen, kein MSB4241 |
| 5 | Godot-Build | `godot --headless --path game --build-solutions --quit` | bestanden: Exitcode 0, Ausgabe ohne ERROR/SCRIPT ERROR/error/warning |
| 6 | Windows-Testexport | siehe Abschnitt unten | bestanden |

## Prüfsummen

| Lauf | net8.0 (Laufzeit 8.0.34) | net10.0 (Laufzeit 10.0.16) | gleich |
|---|---|---|---|
| seed42 / 100 Jahre | 1AFF4E8967E41DD2 | 1AFF4E8967E41DD2 | ja |
| seed43 / 100 Jahre | 3399FAEEBD81EA32 | 3399FAEEBD81EA32 | ja |
| seed7 / 2000 + Befehl | 9E59BEF477CF384E | 9E59BEF477CF384E | ja |
| seed7 / 2000 | D5A9FA6581644E74 | D5A9FA6581644E74 | ja |

Abweichungen: keine.

## Kriterium 6: Windows-Testexport (Nachprüfung 2026-12-13, QA)

| Schritt | Ergebnis |
|---|---|
| `godot --headless --path game --export-debug "Windows Desktop" ../build/windows/BecomeACount.exe` | Exitcode 0, keine ERROR/Warning-Zeilen. Erzeugt `BecomeACount.exe`, `.console.exe`, `.pck`, `data_BecomeACount.Game_windows_x86_64/` (mit `BecomeACount.Game.dll`, `BecomeACount.Sim.dll`, `deps.json`, `runtimeconfig.json`) |
| `build/windows/BecomeACount.console.exe --headless --quit-after 300` | Exitcode 0; Zeile `BecomeACount: Kern geladen, Seed 1250, Datum 01.01.1250, Prüfsumme 9A34AE7414E4DA1E` (erwartet, gleich) |
| Release `build/windows-release/BecomeACount.exe --headless --quit-after 300` | Exitcode 0, gleiche Zeile. Es gibt dort bewusst keinen Konsolen-Wrapper (`debug/export_console_wrapper` gilt nur für Debug). Die Ausgabe ist sichtbar, wenn stdout umgeleitet oder in eine Pipe gelesen wird (Git Bash `> datei`, PowerShell `Out-String`); bei Start per Doppelklick erscheint keine Konsole (GUI-Subsystem) |
| `export_presets.cfg` auf Pfade | Nur der relative `export_path="../build/windows/BecomeACount.exe"`. Keine absoluten oder rechnerspezifischen Pfade (Suche nach Laufwerksbuchstaben, Benutzernamen: leer). `build/` ist per `.gitignore` ausgeschlossen |

Hinweise (kein Mangel):
- Godot legt das Zielverzeichnis nicht an: Fehler „Vorlage vorbereiten: Der angegebene Export-Pfad existiert nicht“, wenn `build/windows/` fehlt. Vor dem Export `mkdir -p build/windows` (für CI/Doku vermerken).
- Das Preset setzt `runnable=true` und exportiert nur die Windows-x86_64-Vorlage; Export setzt `game/BecomeACount.Game.sln` voraus (vorhanden, untracked: muss mit committet werden).
- `dotnet/include_debug_symbols=true` auch im Release; für spätere Veröffentlichung prüfen.

**Kriterium 6: bestanden. Gesamtstatus der Abnahme ADR 0005: bestanden (6 von 6).**
Voraussetzung für Bestehen im Repo: `game/export_presets.cfg` und `game/BecomeACount.Game.sln` müssen committet werden.
