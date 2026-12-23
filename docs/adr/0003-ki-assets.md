# ADR 0003: KI-Werkzeuge für 3D-Modelle und Grafiken

Datum: 08.12.2026 · Status: angenommen · Rechtlicher Hinweis: keine Rechtsberatung; vor Release prüfen lassen.

## Kontext

BecomeACount ist ein **nicht-kommerzielles Open-Source-Projekt** (Entscheidung vom 08.12.2026). Damit sind auch
Modelle mit nicht-kommerziellen Lizenzen nutzbar. Die Ampel unten gilt für diesen Fall. Sobald das Projekt
Geld einnimmt (Verkauf, Werbung, Spenden mit Gegenleistung, bezahlte Early-Access-Versionen), muss sie neu bewertet
werden; dafür hält das Manifest zu jedem Asset die Lizenz fest.

Das Team programmiert über KI-Agenten und hat keine eigenen 3D-Artists oder Illustratoren eingeplant.
Gebraucht werden realistische 3D-Modelle in Indie-Qualität (Gebäude, Requisiten, Vegetation, später Figuren)
und 2D-Grafiken im Buchmalerei-Stil (Porträts, Ortsszenen, Chronik, Karten, UI). Das Team sitzt in der EU.

## Entscheidung

1. **Zweistufiger Ablauf für 3D:** erst ein Konzeptbild mit einem Bildmodell (Stil `konzept3d`), dann Bild-zu-3D.
   Das gibt mehr Kontrolle über Stil und Epoche als Text-zu-3D.
2. **Alle Anbieter hinter einer Pipeline** (`tools/assetgen/`) mit austauschbaren Anbietern und Pflicht-Manifest.
3. **Standard:** Bilder lokal über ComfyUI mit FLUX.2 klein 9B; 3D über Meshy (Cloud), bis Ticket T11 zeigt, ob
   TRELLIS.2 lokal reicht. Cloud-Bildanbieter (OpenAI, Gemini, BFL) bleiben als Ausweichweg konfiguriert.
4. **Blender** (headless) normiert jedes Modell: Maßstab, Ursprung, Dreiecksbudget, Vorschaubild.

## Lizenz-Ampel

| Werkzeug | Art | Ort | Ampel | Begründung |
|---|---|---|---|---|
| Meshy (Bezahlplan) | Bild/Text → 3D | Cloud | grün | Bezahlpläne: private Nutzungsrechte ohne Namensnennung. Offizieller MCP-Server und API. |
| Meshy (Free-Plan) | Bild/Text → 3D | Cloud | grün | Ausgaben unter CC BY 4.0: Namensnennung in den Credits Pflicht (Manifest vermerkt sie automatisch). API-Zugang laut Meshy erst ab Pro. |
| Tripo | Bild/Text → 3D | Cloud | gelb | API vorhanden; offizieller MCP nur über Blender-Addon (Alpha). Lizenz des gewählten Plans prüfen. Über `--anbieter manuell` erfassbar. |
| Hunyuan3D (offene Gewichte 2.x, Omni) | Bild → 3D | lokal | **rot** | Lizenz gilt ausdrücklich nicht in EU, UK und Südkorea – unabhängig davon, ob kommerziell oder nicht. Nicht verwenden. |
| Hunyuan3D über Tencent Cloud API | Bild → 3D | Cloud | gelb | Dienst statt Download; es gelten die Vertragsbedingungen von Tencent Cloud. Vertrag prüfen. |
| TRELLIS.2 (Microsoft) | Bild → 3D | lokal | grün | Modell und Code unter MIT; die Abhängigkeiten nvdiffrast/nvdiffrec (NVIDIA, nur nicht-kommerziell) passen zu diesem Projekt. Braucht eine starke NVIDIA-GPU (Richtwert 24 GB VRAM). |
| OpenAI Images (gpt-image) | Text → Bild, Bearbeitung | Cloud | grün | API mit transparentem Hintergrund und Bildbearbeitung; Rechte laut Nutzungsbedingungen prüfen. |
| Google Gemini (Bildmodelle) | Text → Bild, Bearbeitung | Cloud | grün | Stark bei Referenzbildern und hoher Auflösung; Rechte laut Nutzungsbedingungen prüfen. |
| Black Forest Labs API (FLUX) | Text → Bild | Cloud | grün | Kommerzielle Rechte bei API-Nutzung enthalten. |
| FLUX.2 klein 4B | Text → Bild, Bearbeitung | lokal (ComfyUI) | grün | Apache 2.0: lokal kommerziell nutzbar. |
| FLUX.2 dev / klein 9B | Text → Bild, Bearbeitung | lokal (ComfyUI) | grün | FLUX-Non-Commercial-Lizenz: für ein nicht-kommerzielles Projekt erlaubt. FLUX.2 dev liefert lokal die beste Qualität, braucht aber viel VRAM; klein 9B ist der Mittelweg. |
| Blender | Nachbearbeitung | lokal | grün | Open Source; Ausgaben gehören dem Nutzer. |
| Blender-Skripte (parametrische Gebäude) | Code → 3D | lokal | **Vorschlag** | Siehe Nachtrag N1. Produktiv erst nach Ticket T30 und Freigabe durch den Menschen. |

## Nachtrag N1 (23.12.2026): Parametrische Gebäude per Blender-Skript

Status: **vorgeschlagen**. Der Standard für 3D (Entscheidung, Punkt 3) bleibt bis zur Freigabe unverändert.

**Vorschlag:** Modulare Gebäude (Fachwerk, Dächer, Mauern, Palisaden) erzeugen Python-Skripte in Blender
(headless), die ein KI-Agent schreibt. Maße und Varianten sind Parameter, das Ergebnis ist GLB. Organische und stark
detaillierte Objekte (Vegetation, Figuren) bleiben bei Bild-zu-3D (Meshy bzw. TRELLIS.2, siehe T11).

- **Erwarteter Nutzen:** reproduzierbar, Varianten ohne Kosten je Modell, Dreiecksbudget und Maßstab direkt steuerbar,
  keine Cloud, Bauteile wiederverwendbar.
- **Risiken:** Aufwand für die Skripte; Ergebnis kann zu sauber und gleichförmig wirken; UVs und Alterung der Oberflächen
  müssen gelöst werden. Texturen kommen aus der bestehenden Pipeline (Stil `textur`).
- **Manifest:** Pflicht wie bei jedem Asset. Für den Vergleich über `run.py modell <id> --anbieter manuell --ki --quelle "…"`
  (KI-geschriebener Code, vorsorglich als KI-Inhalt vermerkt). Ein eigener Anbieter in der Pipeline folgt erst nach Freigabe.
- **Entscheidung:** nach dem Vergleich in Ticket T30.

## Lizenzen des Spiels selbst

Code unter MIT (wie Godot), Inhalte unter CC BY-NC-SA 4.0 (siehe `LICENSE-ASSETS.md`). Die NC-Klausel gibt die
Einschränkung der nicht-kommerziellen Modelle an alle weiter, die Inhalte übernehmen. Namensnennungen
(z. B. Meshy Free, CC BY 4.0) stehen in `CREDITS.md`, erzeugt mit `run.py bericht`.

## Lokale Ausstattung

RTX 4080 Super (16 GB): Bilder lokal mit FLUX.2 klein 9B (FP8) in ComfyUI als Standard. TRELLIS.2 nennt offiziell
24 GB; ob es mit Sparmaßnahmen auf 16 GB brauchbar läuft, klärt Ticket T11. Bis dahin bleibt Meshy der Standard für 3D.
Anleitung: `docs/pipeline/LOKAL-EINRICHTEN.md`.

Neue Werkzeuge kommen erst nach Eintrag in diese Tabelle (durch den Lead nach Rücksprache mit dem Menschen) in die Pipeline.

## Anbindung an Claude Code

| Weg | Wofür | Wie |
|---|---|---|
| Pipeline-Skript (Standard) | reproduzierbare Produktion mit Manifest | `python tools/assetgen/run.py …`, Schlüssel in `.env` |
| Blender-MCP | interaktive Nacharbeit in einer laufenden Blender-Sitzung | `.mcp.json` (Server `blender`, Paket `mcp-for-blender`); Addon in Blender aktivieren, Telemetrie in den Addon-Einstellungen abschalten |
| Godot-MCP | Szenen starten, Fehlerausgabe lesen | `.mcp.json` (Server `godot`), `GODOT_PATH` setzen |
| Meshy-MCP (optional) | Einzelstücke im Gespräch erzeugen | `claude mcp add meshy -e MESHY_API_KEY=… -- npx -y @meshy-ai/meshy-mcp-server`; Ergebnis danach mit `run.py modell --anbieter manuell` ins Manifest |
| ComfyUI-MCP (optional) | lokale Bildmodelle im Gespräch steuern | z. B. `comfyui-mcp` (Claude-Code-Plugin) oder Comfy Cloud MCP; Ergebnisse ebenfalls ins Manifest |

## Steam

Steam verlangt seit Januar 2024 eine Offenlegung KI-generierter Inhalte und hat das Formular im Januar 2026 präzisiert:
Offenlegen muss man Inhalte, die Spieler sehen, hören oder mit denen sie interagieren (vorab generiert oder live),
nicht dagegen KI-Werkzeuge zur Effizienzsteigerung wie Coding-Assistenten. `run.py bericht` erzeugt die Grundlage.

## Quellen

- [Hunyuan3D-2 Lizenz (Hugging Face)](https://huggingface.co/tencent/Hunyuan3D-2/blob/main/LICENSE)
- [TRELLIS.2-4B Modellkarte (MIT)](https://huggingface.co/microsoft/TRELLIS.2-4B/blob/main/README.md)
- [CGWorld zu TRELLIS.2 und der nvdiffrast-Lizenz](https://cgworld.jp/flashnews/01-202601-TRELLIS2.html)
- [Meshy: Nutzungsrechte nach Plan](https://docs.meshy.ai/pricing), [Meshy MCP und API](https://docs.meshy.ai/api/ai)
- [FLUX [dev] Non-Commercial License v2.0](https://bfl.ai/legal/non-commercial-license-terms), [BFL zu FLUX.2 klein lokal](https://help.bfl.ai/articles/7108141705-can-i-run-or-fine-tune-flux-2-klein-locally)
- [Blender MCP](https://github.com/ahujasid/blender-mcp), [Godot MCP](https://github.com/Coding-Solo/godot-mcp), [Tripo MCP](https://github.com/VAST-AI-Research/tripo-mcp), [Comfy MCP](https://comfy.org/mcp)
- [Steam: Präzisierung der KI-Offenlegung, Januar 2026 (PC Gamer)](https://www.pcgamer.com/software/ai/steam-updates-ai-disclosure-form-to-specify-that-its-focused-on-ai-generated-content-that-is-consumed-by-players-not-efficiency-tools-used-behind-the-scenes/)
