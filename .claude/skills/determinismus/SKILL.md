---
name: determinismus
description: Regeln für deterministischen Code im BecomeACount-Simulationskern (sim/). Verwenden bei jeder Änderung oder Prüfung von Spiellogik, Zufall, Zahlen, Sammlungen, Befehlen oder Spielständen in C#.
---
# Determinismus im Simulationskern

Ziel: Gleicher Startzustand + gleiche Befehlsfolge = bitgleich gleicher Zustand, auf jedem Rechner.
Davon hängen Multiplayer (Lockstep), Wiederholungen, Fehlersuche und der Chronik-Modus ab.

## Verboten in `sim/src/`

| Verboten | Stattdessen |
|---|---|
| `float`, `double`, `decimal`, `Math.Sqrt`, `Math.Pow` für Spielzustand | `int`/`long`; Anteile in Promille (0–1000); Festkomma (z. B. Wert × 1000) |
| `System.Random`, `Random.Shared` | `state.Random` (`DeterministicRandom`) |
| `DateTime.Now`, `Stopwatch`, `Environment.TickCount` | `state.Date`, `state.Tick` |
| `Guid.NewGuid()` | fortlaufende Ids aus dem Zustand |
| `foreach` über `Dictionary`/`HashSet` ohne Sortierung | `.OrderBy(x => x.Id)` oder `SortedDictionary` |
| `List<T>.Sort`, `Array.Sort` mit möglicherweise gleichen Schlüsseln (instabil, laufzeitabhängig) | `OrderBy` (stabil) oder Vergleich mit eindeutigem Schlüssel, z. B. Id als letztes Kriterium (ADR 0005) |
| `GetHashCode()` von Strings als Schlüssel oder für Logik | eigene stabile Ids |
| Parallelität (`Parallel.For`, `Task.Run`) in einem Tick | sequenziell; Parallelität nur für reine Berechnungen mit fester Ergebnisreihenfolge |
| Zustand ändern außerhalb von `Step()` oder Befehlen | Befehl (`ICommand`) mit `ExecuteAtTick` |

Gleitkomma ist im Frontend (`game/`) erlaubt: Kamera, Animation, Darstellung.

## Muster

- **Wahrscheinlichkeit**: `state.Random.ChancePromille(150)` statt `random < 0.15`.
- **Prozentrechnung**: `wert * promille / 1000` (Reihenfolge: erst multiplizieren, dann teilen; auf Überlauf achten, `long` verwenden).
- **Rundung**: ganzzahlige Division schneidet ab. Wenn kaufmännisch runden nötig ist: `(a * 2 + b) / (b * 2)`.
- **Neue Zustandsfelder**: in `ComputeHash()` aufnehmen, sonst bleiben Abweichungen unbemerkt.
- **Neue Befehle**: unveränderlich (`record`), enthalten alle Parameter, keine Referenzen auf Live-Objekte.
- **Reihenfolge der Systeme** in `Step()` ist Teil des Spieldesigns: nicht umsortieren ohne ADR.

## Pflichtprüfung

```bash
dotnet test sim
```

Der Test `GleicherSeed_ErgibtNachHundertJahrenGleicheSumme` muss grün sein. Bei neuen Systemen einen eigenen
Determinismus-Test ergänzen (gleicher Seed, gleiche Befehle, gleiche Prüfsumme; anderer Seed, andere Prüfsumme).
