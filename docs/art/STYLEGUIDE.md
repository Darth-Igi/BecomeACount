# Styleguide BecomeACount

Verantwortlich: `art-director`. Prompt-Bausteine dazu: `tools/assetgen/styles.toml`.

## Leitidee

Zwei Bildwelten, eine Klammer: **realistisches 3D in solider Indie-Optik** auf Detail- und Schlachtkarte,
**gezeichnete Buchmalerei** für Regionalkarte, Reichsübersicht, Ortsszenen, Porträts, Chronik und Menüs.
Die Klammer bilden Rahmen, Schrift, Farbpalette und Initialen der Oberfläche: Auch über der 3D-Karte liegt
das Pergament-und-Gold-UI.

## Epoche und Region

- Zeit: 1250–1400, Schwerpunkt im Prototyp 1250–1300. Region: Wetterau (Rhein-Main), später Westfalen.
- Bauten: Fachwerk mit Lehmflechtwerk, Stroh- oder Schindeldach, Bruchstein für Kirchen, Burgen, Mühlen.
  Keine Glasfenster in Bauernhäusern, keine Backsteinschornsteine, keine barocken oder Renaissance-Formen.
- Kleidung nach Stand: Bauern in ungefärbter Wolle und Leinen, Ministeriale und Adel mit gefärbten Stoffen,
  Rüstung nach der Tabelle „Rüstung im Wandel“ im GDD.
- Bei Unsicherheit entscheidet der `historiker` (über den Lead).

## 3D (Detailkarte)

| Merkmal | Vorgabe |
|---|---|
| Kamera | erhöht, schräg (35–60°), keine Nahansichten; Silhouetten müssen aus 30–80 m lesbar sein |
| Materialien | PBR, gedeckte Naturtöne, sichtbare Alterung, keine Hochglanzflächen |
| Maßstab | 1 Godot-Einheit = 1 m; Türhöhe 1,8–2,0 m |
| Budget | siehe Skill `asset-pipeline` (Richtwerte je Art) |
| Licht | natürliches Tageslicht mit Jahreszeiten; Farbtemperatur und Nebel tragen die Stimmung |

## Buchmalerei (2D)

| Merkmal | Vorgabe |
|---|---|
| Vorbilder | deutsche gotische Buchmalerei des 13. und frühen 14. Jahrhunderts (nur gemeinfreie Handschriften als Referenz) |
| Perspektive | flach, Bedeutungsgröße erlaubt, keine Zentralperspektive |
| Linie | kräftige dunkle Konturen |
| Grund | Blattgold mit eingeprägtem Muster oder Pergament |
| Palette | Zinnober, Azurit, Malachit, Bleiweiß, Ocker, Gold |
| Schrift | gotische Textura nur für Überschriften und Initialen; Fließtext in gut lesbarer Antiqua |

## Farbpalette der Oberfläche

| Rolle | Farbe | Hex |
|---|---|---|
| Pergament (Grund) | warmes Hellbeige | `#EFE3C8` |
| Tinte (Text) | Eisengallustinte, fast Schwarz | `#2B2118` |
| Zinnober (Hervorhebung, Warnung) | Rot | `#B5341F` |
| Azurit (Auswahl, Links) | Blau | `#2F4F8F` |
| Malachit (Erfolg, Ertrag) | Grün | `#3F6B45` |
| Gold (Rang, Rahmen) | Blattgold | `#C9A13B` |

Kontrast Text/Grund mindestens WCAG AA. Zustände nie nur über Farbe zeigen.

## Verbote

- Keine Namen lebender Künstler oder geschützter Werke in Prompts; keine Nachbildung bekannter Spiele- oder Filmästhetik.
- Keine Schrift in generierten Bildern (Texte setzt die UI).
- Keine erkennbaren realen lebenden Personen.
- Wappen realer Häuser nur nach Prüfung durch den `historiker`.
