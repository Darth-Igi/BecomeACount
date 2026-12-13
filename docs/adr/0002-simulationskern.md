# ADR 0002: Engine-unabhängiger, deterministischer Simulationskern

Datum: 08.12.2026 · Status: angenommen

## Kontext

Das GDD verlangt eine deterministische Simulation von Anfang an, weil der Multiplayer sonst nicht nachrüstbar
ist, und datengetriebene Inhalte. Keine Engine garantiert Determinismus für Gleitkomma-Rechnung oder Physik
über verschiedene Rechner hinweg.

## Entscheidung

- Die gesamte Spiellogik liegt in `sim/` als C#-Bibliothek (.NET 8) ohne Engine-Abhängigkeit.
- Ein Tick ist ein Spieltag. Die Umrechnung von Echtzeit (1 Spieljahr = 12 Minuten) macht das Frontend.
- Nur Ganzzahl-Arithmetik, Promille und Festkomma im Spielzustand. Zufall nur über `DeterministicRandom` im Zustand.
- Spieleraktionen sind Befehle (`ICommand`) mit festem Ausführungs-Tick und Sequenznummer (Lockstep-tauglich).
- Der Zustand hat eine Prüfsumme (`ComputeHash`) für Tests, Spielstand-Prüfung und spätere Desync-Erkennung.
- Inhalte (Regionen, Häuser, Orte, Ereignisse, Startpunkte) kommen als JSON aus `data/`.
- Das Frontend liest den Zustand nur und erhält Darstellungs-Ereignisse über eine Ereignisliste.

## Folgen

- Agenten können Spiellogik ohne Godot-Editor schreiben und testen (`dotnet test sim`).
- Regeln im Skill `.claude/skills/determinismus/` sind verbindlich; der `sim-architekt` prüft sie bei Reviews.
- Taktische Schlachten (später) brauchen Gleitkomma-Physik: Sie laufen nur im Singleplayer in Echtzeit,
  das Ergebnis wird als Befehl in den Kern zurückgegeben. Im Multiplayer werden Schlachten berechnet (GDD).
