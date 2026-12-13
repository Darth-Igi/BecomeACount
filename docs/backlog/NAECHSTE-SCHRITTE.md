# Nächste Schritte (Stand 13.12.2026)

Übergabe für die nächste Claude-Code-Sitzung. Nach Erledigung aktualisieren oder löschen.

## Erledigt

| Commit | Inhalt |
|---|---|
| `2dc16d8` | Projektgerüst, mit GitHub-Repo `Darth-Igi/BecomeACount` verbunden |
| `1702b30` | **T01** Ereignisliste, Zinstermine, Mahnstufen (23 Tests grün) |
| `70ef8fb` | **T03** Teil 1: ADR 0004 Datenformat und JSON-Schemas in `data/schema/` (vorgeschlagen) |
| `d343cbd`, `dbff212` | **T09** Heimatort-Kandidaten, Empfehlung **Trais** (`docs/historie/heimatort.md`), Quellenbeschaffung |
| `c22f8da` | ADR 0005: Godot 4.8 verlangt .NET 10 |
| (dieser) | **Umstellung nach ADR 0005** (angenommen): alle Projekte net10.0, Godot 4.8, `global.json`; Abnahme 1–5 bestanden, Prüfsummen gleich wie unter net8.0 (`docs/qa/abnahme-adr-0005.md`) |

Lokale Quellen liegen in `quellen-lokal/` (per `.gitignore` ausgeschlossen): Baur-PDF, `lagis-trais.txt`, `lagis-vorlage.txt`.

## Offen beim Menschen

- Exportvorlagen 4.8 (.NET) im Godot-Editor installieren (*Editor → Exportvorlagen verwalten…*).
  Danach: Windows-Exportvorlage anlegen (godot-programmierer) und Abnahmekriterium 6 aus ADR 0005 prüfen (qa-tester).

## Offene Entscheidungen des Menschen

1. **ADR 0004** (Datenformat) freigeben. Blockiert den Loader (T03 Teil 2) und die Trais-Daten.
2. **Heimatort**: Trais bestätigen (offene Frage 9).
3. Übrige Fragen 3–8, 10, 11 in `docs/design/offene-fragen.md`. Sie blockieren nichts.

## Danach: Aufträge in dieser Reihenfolge

1. **T02** Determinismus-Harness (sim-programmierer, qa-tester).
2. **T03 Teil 2** Loader nach ADR 0004 (sim-programmierer), erst nach T02, weil beide in `sim/` arbeiten.
3. Parallel **historiker**: Wetterau-Daten im Format aus ADR 0004 (Trais, Gambach, Häuser Münzenberg, Falkenstein, Hanau),
   `data/README.md` auf ADR 0004 verweisen lassen, LAGIS-Auszüge und Baur auswerten.
4. **T04** Godot bindet den Kern ein (godot-programmierer).

## Später

- Wechsel von xunit 2.9.2 (als Legacy markiert) auf xunit.v3: eigenes Ticket, nicht dringend.

## Quellenarbeit (Mensch, läuft nebenher)

- LAGIS-Auszüge nach `quellen-lokal/lagis-vorlage.txt` für Gambach, Heuchelheim, Hörgern, Münzenberg, Eberstadt, Wüstungen
  (Liste in `docs/historie/heimatort.md`, Abschnitt „Beschaffung und Ablage der Quellen“).
- Baur: Treffer aus dem Ortsregister in `quellen-lokal/baur-treffer.txt`, oder der historiker durchsucht das PDF selbst (Poppler).
- Küther 1959 ist bestellt (ca. 20.12.2026). Löffler 1994 per Fernleihe.
