# Lokale KI-Modelle auf der RTX 4080 Super (16 GB)

Ziel: Bilder vollständig lokal und kostenlos erzeugen; 3D lokal versuchen und Meshy als Ausweichweg behalten.

## Was auf 16 GB passt

| Aufgabe | Modell | Passt auf 16 GB? | Einsatz |
|---|---|---|---|
| Konzeptbilder, Porträts, Karten, UI | FLUX.2 klein 9B (FP8, destilliert) | ja, laut BFL-Doku ist 16 GB das Minimum | **Standard** |
| schnelle Entwürfe, Bildbearbeitung | FLUX.2 klein 4B | ja, rund 8 GB | Iteration, Varianten |
| höchste Bildqualität | FLUX.2 dev (32B) | nicht allein (quantisiert ab etwa 18 GB); mit Auslagerung in die 64 GB Arbeitsspeicher nutzbar, aber deutlich langsamer | Einzelbilder, bei denen Wartezeit egal ist |
| Bild → 3D | TRELLIS.2-4B | knapp: offiziell 24 GB; mit Niedrig-Speicher-Modus und kleinerer Auflösung erprobt | Versuch in T11, sonst Meshy |

## 1. ComfyUI mit FLUX.2 klein 9B

1. ComfyUI Desktop oder Portable installieren (aktuelle Version).
2. Unter *Workflow → Vorlagen* die offizielle Vorlage **FLUX.2 Klein 9B: Text to Image** öffnen. Die fehlenden Modelle
   lädt ComfyUI vor; für das Diffusionsmodell vorher auf Hugging Face die BFL-Lizenz akzeptieren.
   Dateien: `flux-2-klein-9b-fp8.safetensors`, `qwen_3_8b_fp8mixed.safetensors`, `flux2-vae.safetensors`.
3. Ein Bild erzeugen, um zu prüfen, dass alles läuft.
4. *Workflow → Export (API)* und als `tools/assetgen/workflows/txt2img_api.json` speichern, Platzhalter einsetzen
   (siehe `tools/assetgen/workflows/README.md`). Destillierte Klein-Modelle nutzen keinen Negativ-Prompt; dann `{{NEGATIVE}}` weglassen.
5. Test: `python tools/assetgen/run.py bild <id> --anbieter comfyui`

**Optional FLUX.2 dev:** Den Rechner gibt es mit 16 GB Grafikspeicher und 64 GB Arbeitsspeicher. ComfyUI lagert
Modellteile automatisch in den Arbeitsspeicher aus, wenn der Grafikspeicher nicht reicht. Für FLUX.2 dev eine
quantisierte Fassung (FP8 oder GGUF) nehmen, eigenen Workflow `txt2img_dev_api.json` exportieren und in `config.toml`
als zweiten ComfyUI-Abschnitt mit eigenem `model_label` eintragen. Nur für einzelne Schlüsselbilder verwenden,
Massenproduktion bleibt bei klein 9B.

ComfyUI muss laufen, während die Agenten Bilder erzeugen (Standard-Adresse `http://127.0.0.1:8188`).
Wenn Agenten in WSL2 arbeiten und ComfyUI unter Windows läuft, in `config.toml` die Windows-Adresse eintragen.

## 2. TRELLIS.2 (Ticket T11)

Das offizielle Repository ist nur unter Linux getestet. Unter Windows deshalb WSL2 mit Ubuntu verwenden.

```bash
# in WSL2 / Linux
git clone --recursive https://github.com/microsoft/TRELLIS.2.git && cd TRELLIS.2
. ./setup.sh --new-env --basic --flash-attn --nvdiffrast --nvdiffrec --cumesh --o-voxel --flexgemm
```

Dann in `tools/assetgen/config.toml`:

```toml
[standard]
modellanbieter = "command"

[model3d.command]
command = "conda run -n trellis2 --cwd /pfad/zu/TRELLIS.2 python /pfad/zu/becomeacount/tools/assetgen/local/trellis2_to_glb.py --image {input} --output {output}"
```

Wenn der Lauf am Grafikspeicher scheitert: Andere Programme mit GPU-Last schließen, `--texture 1024` setzen.
Reicht das nicht, gibt es ComfyUI-Erweiterungen für TRELLIS.2 mit Niedrig-Speicher-Modus und kleinerer Auflösung
(512³ statt 1024³); damit wird die Geometrie gröber, für die Indie-Optik der Detailkarte meist ausreichend.
Ergebnis aus ComfyUI dann mit `run.py modell <id> --anbieter manuell --ki --quelle "TRELLIS.2-4B, ComfyUI, 512"` erfassen.

**Ausweichweg:** Meshy Pro (rund 20 $ im Monat, API, private Rechte). Sinnvoll auch für wenige aufwendige Assets (Burg, Kirche).

## Ticket T11 – Lokale Modelle einrichten und vergleichen

Agent: `asset-produzent` mit Unterstützung des Menschen (Installation). Drei Assets (Bauernhaus, Ochsenkarren, Linde)
je einmal mit TRELLIS.2 lokal und mit Meshy erzeugen und nachbearbeiten.

Akzeptanz: `docs/qa/T11.md` mit Laufzeit, Speicherbedarf, Fehlern und Vorschaubildern je Weg; Empfehlung für den Standard
in `config.toml`; der `art-director` bewertet die Qualität.
