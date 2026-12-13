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
| 6 | Windows-Testexport | – | offen: Exportvorlagen 4.8 und export_presets.cfg fehlen |

## Prüfsummen

| Lauf | net8.0 (Laufzeit 8.0.34) | net10.0 (Laufzeit 10.0.16) | gleich |
|---|---|---|---|
| seed42 / 100 Jahre | 1AFF4E8967E41DD2 | 1AFF4E8967E41DD2 | ja |
| seed43 / 100 Jahre | 3399FAEEBD81EA32 | 3399FAEEBD81EA32 | ja |
| seed7 / 2000 + Befehl | 9E59BEF477CF384E | 9E59BEF477CF384E | ja |
| seed7 / 2000 | D5A9FA6581644E74 | D5A9FA6581644E74 | ja |

Abweichungen: keine.
