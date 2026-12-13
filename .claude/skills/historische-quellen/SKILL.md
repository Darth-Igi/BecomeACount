---
name: historische-quellen
description: Regeln für historische Inhalte in BecomeACount – Quellenangabe, Kennzeichnung belegt/ergänzt, Datenformat in data/, bekannte Anachronismen. Verwenden bei jeder Recherche, bei Inhaltsdaten (Orte, Häuser, Ereignisse, Rechte, Begriffe) und bei Faktenprüfungen.
---
# Historische Quellen und Inhaltsdaten

Grundsatz aus dem GDD: Was belegt ist, wird übernommen. Was nicht belegt ist, wird plausibel ergänzt und
intern als Ergänzung gekennzeichnet. Ab Spielstart entwickelt sich die Region frei.

## Kennzeichnung in `data/`

Jedes Objekt in den JSON-Dateien trägt:

```json
{
  "id": "haus-falkenstein",
  "name": "Herren von Falkenstein",
  "quelle": "belegt",
  "nachweis": [
    { "titel": "Herren von Falkenstein, NDB", "url": "https://www.deutsche-biographie.de/sfz75096.html" }
  ],
  "anmerkung": "Grafenerhebung 1397"
}
```

- `quelle`: `belegt` (mit mindestens einem `nachweis`) oder `ergaenzt` (mit `anmerkung`, warum plausibel).
- Schätzwerte (Bevölkerung, Erträge, Preise) als Spanne: `"einwohner": { "min": 80, "max": 140, "quelle": "ergaenzt" }`.
- Datumsangaben unsicher: `"jahr": { "wert": 1255, "unsicher": true }`.

## Rangfolge der Quellen

1. Edierte Quellen und Regestenwerke (Regesta Imperii, Urkundenbücher)
2. Fachliteratur und Fachlexika (NDB, Historische Lexika Bayerns/Hessens, EBIDAT, Lexikon des Mittelalters)
3. Seriöse Überblicksseiten von Museen, Archiven, Universitäten
4. Wikipedia nur als Einstieg, nie als alleiniger Nachweis

## Bekannte Anachronismen (nie verwenden)

| Falsch | Richtig im Spiel |
|---|---|
| Sitz im Reichsfürstenrat | „Hoftag“, „Rat des Königs“ |
| „Reichsgraf“ als Stand | „Graf“ bzw. „reichsunmittelbar“ |
| „Grafenbare“ | „schöffenbarfrei“ bzw. „edelfrei“ |
| Ritterschlag um 1250 | Schwertleite (Ritterschlag erst ab etwa 1350) |
| Schenk und Mundschenk als zwei Ämter | ein Amt; Hofämter: Truchsess, Schenk, Marschall, Kämmerer |
| „Garnerbenburg“ | Ganerbenburg |
| Gulden um 1250; Fugger, Bardi, Peruzzi als Geldgeber | Pfennig/Heller; Kredit über Pfand, Rentenkauf, Städte, jüdische Geldgeber, Lombarden |
| Deutschorden 60 Hufen | Kulmer Handfeste 1233: 40 Hufen |
| Hans von Hundsberg | nicht nachweisbar, nicht verwenden |
| Graf als Niederadel | Grafen und edelfreie Herren zählten zum Hochadel |
| Primogenitur als Regel vor 1356 | Erbteilung; Primogenitur ab 1356 nur für Kurfürstentümer |

Neue Funde als Vorschlag in `docs/historie/korrekturen.md` eintragen.

## Vor Veröffentlichung prüfen

Angaben aus Sekundärquellen (z. B. Bestätigung der Falkensteiner durch Richard von Cornwall 1257) gegen
Löffler, *Die Herren und Grafen von Falkenstein (Taunus)*, Darmstadt 1994, und die Regesta Imperii abgleichen.
