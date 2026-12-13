# Inhaltsdaten

Alle Spielinhalte als JSON, damit neue Regionen und Startpunkte ohne Codeänderung entstehen.
Das verbindliche Schema legt Ticket T03 fest. Bis dahin gelten diese Regeln (Details im Skill `historische-quellen`):

- Eine Datei je Region und Inhaltsart, z. B. `regionen/wetterau/haeuser.json`, `regionen/wetterau/orte.json`.
- Jedes Objekt hat eine stabile `id` (kebab-case) und `quelle: "belegt" | "ergaenzt"`.
- `belegt` braucht mindestens einen `nachweis` (Titel und URL oder Literaturangabe).
- Schätzwerte als Spanne (`min`/`max`), unsichere Jahre mit `"unsicher": true`.
- Designwerte (Preise, Raten) gehören nicht hierher, sondern nach `docs/design/werte.md`.
