---
name: asset-pipeline
description: Ablauf, um mit KI ein Asset für BecomeACount zu erzeugen (Konzeptbild, Bild-zu-3D, Blender-Nachbearbeitung, Prüfung, Einbindung in Godot) über tools/assetgen/run.py. Verwenden bei jedem Auftrag für 3D-Modelle, Texturen, Porträts, Karten oder UI-Grafiken.
---
# Asset-Pipeline

Alle Schritte laufen über `python tools/assetgen/run.py` im Repo-Wurzelverzeichnis. Jeder Schritt wird im
Manifest `assets/manifest.json` protokolliert (Anbieter, Modell, Prompt, Lizenz). Das ist Pflicht für die
Steam-Offenlegung und für Namensnennungen.

## 3D-Objekt (Gebäude, Requisite, Vegetation)

```bash
R="python tools/assetgen/run.py"
# 1. Briefing anlegen (art-director)
$R neu bauernhaus-wetterau-01 --art gebaeude --titel "Bauernhaus, Wetterau" \
   --brief "small single-storey timber-framed farmhouse with wattle and daub walls and a steep thatched roof" --auftrag T07
# 2. Konzeptbilder (erst Probelauf)
$R bild bauernhaus-wetterau-01 --stil konzept3d --anzahl 4 --probelauf
$R bild bauernhaus-wetterau-01 --stil konzept3d --anzahl 4
# 3. art-director wählt ein Bild (Read-Werkzeug auf assets/concepts/<id>/…)
# 4. Bild zu 3D
$R modell bauernhaus-wetterau-01 --bild assets/concepts/bauernhaus-wetterau-01/bauernhaus-wetterau-01_v02.png
# 5. Nachbearbeiten: Höhe in Metern, Dreiecksbudget, ggf. drehen (Vorderseite nach -Y in Blender = +Z in Godot)
$R nachbearbeiten bauernhaus-wetterau-01 --hoehe 6.5 --max-dreiecke 12000
# 6. Vorschaubild ansehen: assets/processed/<id>/<id>_vorschau.png
$R status bauernhaus-wetterau-01 in_pruefung --von asset-produzent
# 7. Freigabe (art-director), dann einbinden
$R status bauernhaus-wetterau-01 freigegeben --von art-director --notiz "Silhouette und Material passen"
$R einbinden bauernhaus-wetterau-01
```

Godot erzeugt beim Import automatisch LOD-Stufen. Kollisionsformen legt der `godot-programmierer` in der Szene an.

## Richtwerte

| Art | Höhe | Dreiecke (max.) |
|---|---|---|
| Bauernhaus, Scheune | 5–8 m | 8.000–15.000 |
| Burg, Kirche, Kloster (Einzelteile) | 10–30 m | 20.000–40.000 je Teil |
| Requisite (Karren, Zaun, Brunnen) | 1–3 m | 1.000–4.000 |
| Baum, Strauch | 2–15 m | 2.000–6.000 |

Starke Dreiecksreduktion zerreißt runde Formen: Wenn die Vorschau Zacken oder Löcher zeigt, Budget erhöhen
oder Meshy mit kleinerem `target_polycount` neu erzeugen statt in Blender stark zu reduzieren.

## 2D (Porträt, Illustration, Karte, UI)

```bash
$R neu portraet-kaplan-01 --art portraet --titel "Alter Kaplan (Ratgeber)" \
   --brief "elderly chaplain with tonsure, dark habit, holding a small book, kind expression"
$R bild portraet-kaplan-01 --stil portraet --anzahl 4
```

Stile: `konzept3d`, `textur`, `buchmalerei`, `portraet`, `karte`, `ui` (siehe `tools/assetgen/styles.toml`).

## Anbieter wählen

- Bilder: `--anbieter openai | gemini | bfl | comfyui` (lokal). Standard steht in `tools/assetgen/config.toml`.
- 3D: `--anbieter meshy | command` (lokales Modell) `| manuell` (Datei von Hand abgelegt, dann `--quelle "Anbieter, Modell, Plan"` und ggf. `--ki`).
- Nur Anbieter aus der Lizenz-Ampel in `docs/adr/0003-ki-assets.md`.

## Fehler

`FEHLER: Umgebungsvariable … fehlt` bedeutet: Schlüssel fehlt in `.env`. Nicht selbst nachsehen, an den Lead melden.
