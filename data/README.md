# Inhaltsdaten

Alle Spielinhalte als JSON, damit neue Regionen und Startpunkte ohne Codeänderung entstehen.

**Verbindlich ist [ADR 0004](../docs/adr/0004-datenformat.md) (Format v1, angenommen 13.12.2026).** Die JSON-Schemas
liegen in [`schema/`](schema/); jede Datei verweist über `$schema` darauf, damit der Editor beim Schreiben prüft.
Quellenregeln: Skill `historische-quellen`. Recherchenotizen zu den Daten: `docs/historie/`.

## Ablage

```
data/
  schema/                 JSON-Schemas (werden vom Loader übersprungen)
  allgemein/haeuser.json  regionsübergreifende Häuser: haus-reich, haus-fulda
  regionen/wetterau/      Region Wetterau, Stichjahr 1250
    region.json  orte.json  haeuser.json  personen.json  rechte.json
```

- Jede Datei hat die Hülle `{ "$schema", "format": 1, "art", "eintraege": [...] }`. `art` bestimmt den Typ, nicht der Dateiname.
- Der Loader (kommt mit T03 Teil 2) liest **alle** `*.json` unter `data/` außer `schema/`. Deshalb hier keine anderen
  JSON-Dateien ablegen (z. B. kein Glossar), sonst meldet der Loader `D003`.
- Ids: `<typ>-<name>` in kebab-case, global eindeutig und stabil (nie umbenennen). Verweise nur über Ids.
- Herrschaft über einen Ort steht **nur** in `rechte.json` (Grundherrschaft, Gericht, Vogtei, Zehnt, Patronat …), nie am Ort.

## Herkunft jeder Angabe

- Jeder Eintrag: `quelle: "belegt"` mit mindestens einem `nachweis` oder `quelle: "ergaenzt"` mit `anmerkung`.
- `nachweis.art` nach Rangfolge: `edition`, `regest`, `fachliteratur`, `lexikon`, `ueberblick`, `wikipedia`.
  Nur Wikipedia reicht nie für `belegt`. Bei `ergaenzt` dürfen Nachweise stehen, wenn sie die Ableitung zeigen.
- Schätzwerte (Einwohner, Hufen) immer als Spanne mit eigenem `quelle`; unsichere Jahre als Objekt mit `unsicher`,
  `fruehestens`, `spaetestens` und eigener Herkunft.
- Zitierweise Arnsburger Urkundenbuch: `Baur, AUB Nr. …, S. …` mit Link auf die Seite im MDZ-Digitalisat
  (bsb11697662). Die PDF-Seitenzahl wird nicht zitiert. Inhalte aus `quellen-lokal/` nur als Fakt mit Fundstelle, nie als längeres Zitat.

## Konventionen für diesen Datenstand (Stand 13.12.2026)

- Daten beschreiben den Zustand im **Stichjahr**. Historische Todesjahre von Personen, die im Stichjahr leben, stehen
  nur in `anmerkung`, nicht in `gestorben`, weil sich die Region ab Spielstart frei entwickelt (offene Fragen 10 und 15).
  `gestorben` haben nur bereits Verstorbene, die für Abstammung und Erbansprüche gebraucht werden.
- Verheiratete Frauen stehen im Haus des Ehemanns; ihr Erbanspruch auf das Herkunftshaus ergibt sich aus `vater`.
- `stand` der KI-Häuser folgt einer vorläufigen Einstufung (offene Frage 5): Reichsministerialen mit Burg und
  Gericht als `herr` mit `dienstherr: haus-reich`; Ortsadel als `ritter`.
- Designwerte (Preise, Raten, Umrechnung von Mark Silber in Pfennig) gehören nicht hierher, sondern nach `docs/design/werte.md`.

## Prüfen

Schemaprüfung (Draft 2020-12), z. B. mit Python `jsonschema` und einem Registry-Eintrag für `common.schema.json`.
Die Regeln, die über das Schema hinausgehen (Verweise, Zyklen, Plausibilität, Codes D0xx/W0xx), prüft erst der Loader.
