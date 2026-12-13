# ComfyUI-Workflows

Für den lokalen Bildanbieter `comfyui` braucht die Pipeline einen Workflow im **API-Format**.

1. ComfyUI starten und einen funktionierenden Text-zu-Bild-Workflow bauen (empfohlen: FLUX.2 klein 4B, Apache 2.0).
2. Im Menü **Workflow → Export (API)** wählen und als `txt2img_api.json` in diesen Ordner speichern.
3. In der Datei die festen Werte durch Platzhalter ersetzen:

| Platzhalter | Wo | Hinweis |
|---|---|---|
| `"{{PROMPT}}"` | Text des positiven Prompt-Knotens | Zeichenkette |
| `"{{NEGATIVE}}"` | Text des negativen Prompt-Knotens | falls das Modell keinen Negativ-Prompt nutzt, weglassen |
| `"{{SEED}}"` | `seed` bzw. `noise_seed` des Samplers | wird als Zahl eingesetzt |
| `"{{WIDTH}}"`, `"{{HEIGHT}}"` | Knoten für die Bildgröße | werden als Zahl eingesetzt |

Beispiel-Ausschnitt:

```json
"6": { "class_type": "CLIPTextEncode", "inputs": { "text": "{{PROMPT}}", "clip": ["4", 1] } },
"3": { "class_type": "KSampler", "inputs": { "seed": "{{SEED}}", "steps": 4, "model": ["4", 0] } }
```

4. Probelauf: `python tools/assetgen/run.py bild <id> --anbieter comfyui --probelauf`

Für den Stil „Buchmalerei“ lohnt sich später ein eigener Workflow mit einer LoRA, die auf
gemeinfreien Handschriften (z. B. Digitalisate von Universitätsbibliotheken) trainiert ist.
Pro Workflow eine Datei anlegen und in `config.toml` als eigenen Anbieter-Abschnitt
(`[image.comfyui]`) mit passendem `model_label` und `license` eintragen.
