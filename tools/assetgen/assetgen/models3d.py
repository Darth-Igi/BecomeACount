"""3D-Anbieter: Bild -> texturiertes 3D-Modell (GLB).

Unterstützt:
  meshy    – Meshy Image-to-3D API (Cloud). Bezahlplan: private Rechte; Free-Plan: CC BY 4.0 mit Namensnennung.
  command  – beliebiges lokales Modell über einen Kommandozeilenaufruf (z. B. TRELLIS.2). Lizenz selbst prüfen.
  manuell  – kein Automatismus: Datei wird von Hand (z. B. aus Tripo Studio oder einer Hunyuan-Cloud-API)
             unter assets/raw/<id>/<id>.glb abgelegt; das Werkzeug trägt nur die Herkunft ein.
"""

from __future__ import annotations

import shlex
import subprocess
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

from .util import AssetGenError, download, http_json, image_to_data_uri, info, poll, require_env


@dataclass
class ModelResult:
    file: Path | None
    provider: str
    model: str
    license: str
    attribution: str | None = None
    extra: dict[str, Any] = field(default_factory=dict)


def generate(provider: str, cfg: dict[str, Any], image: Path, out_file: Path, dry_run: bool = False,
             source_note: str | None = None) -> ModelResult:
    try:
        pcfg = cfg["model3d"][provider]
    except KeyError:
        raise AssetGenError(f"3D-Anbieter '{provider}' ist in config.toml nicht konfiguriert.") from None
    out_file.parent.mkdir(parents=True, exist_ok=True)
    if provider == "meshy":
        return _meshy(pcfg, image, out_file, dry_run)
    if provider == "command":
        return _command(pcfg, image, out_file, dry_run)
    if provider == "manuell":
        return _manual(pcfg, out_file, source_note)
    raise AssetGenError(f"Unbekannter 3D-Anbieter: {provider}")


def _meshy(c: dict[str, Any], image: Path, out_file: Path, dry: bool) -> ModelResult:
    base = c.get("base_url", "https://api.meshy.ai/openapi/v1").rstrip("/")
    payload = {
        "image_url": image_to_data_uri(image) if not dry else f"<data-uri von {image.name}>",
        "ai_model": c.get("ai_model", "latest"),
        "should_texture": True,
        "enable_pbr": bool(c.get("enable_pbr", True)),
        "should_remesh": bool(c.get("should_remesh", True)),
        "topology": c.get("topology", "triangle"),
        "target_polycount": int(c.get("target_polycount", 15000)),
    }
    plan = c.get("plan", "pro").lower()
    attribution = "Model created with Meshy – CC BY 4.0 License" if plan == "free" else None
    license_ = c.get("license_free" if plan == "free" else "license_paid", "")
    if dry:
        info("[Probelauf] meshy: " + str(payload))
        return ModelResult(None, "meshy", payload["ai_model"], license_, attribution, {"probelauf": True})
    key = require_env(c.get("api_key_env", "MESHY_API_KEY"))
    headers = {"Authorization": f"Bearer {key}"}
    created = http_json("POST", f"{base}/image-to-3d", headers, payload)
    task_id = created.get("result") or created.get("id")
    if not task_id:
        raise AssetGenError(f"Meshy hat keine Auftrags-ID geliefert: {created}")
    info(f"Meshy-Auftrag {task_id} gestartet …")
    task = poll(lambda: http_json("GET", f"{base}/image-to-3d/{task_id}", headers),
                is_done=lambda t: t.get("status") == "SUCCEEDED",
                is_failed=lambda t: (t.get("task_error") or {}).get("message") or t.get("status")
                if t.get("status") in ("FAILED", "CANCELED") else None,
                interval=10.0, timeout=3600, label="Meshy")
    glb = (task.get("model_urls") or {}).get("glb")
    if not glb:
        raise AssetGenError("Meshy-Ergebnis enthält keine GLB-Datei.")
    download(glb, out_file)
    return ModelResult(out_file, "meshy", payload["ai_model"], license_, attribution,
                       {"auftrag": task_id, "credits": task.get("consumed_credits")})


def _command(c: dict[str, Any], image: Path, out_file: Path, dry: bool) -> ModelResult:
    template = c.get("command", "")
    if not template:
        raise AssetGenError("config.toml: [model3d.command] command ist leer. Lokalen Aufruf eintragen, "
                            "z. B. python /pfad/run_trellis.py --image {input} --output {output}")
    args = [part.format(input=str(image), output=str(out_file)) for part in shlex.split(template)]
    if dry:
        info("[Probelauf] command: " + " ".join(args))
        return ModelResult(None, "command", c.get("model_label", "lokal"), c.get("license", ""), extra={"probelauf": True})
    info("Starte lokales 3D-Modell: " + " ".join(args))
    proc = subprocess.run(args, capture_output=True, text=True, timeout=int(c.get("timeout", 3600)))
    if proc.returncode != 0 or not out_file.exists():
        raise AssetGenError(f"Lokales 3D-Modell fehlgeschlagen (Code {proc.returncode}): {proc.stderr[-1500:]}")
    return ModelResult(out_file, "command", c.get("model_label", "lokal"), c.get("license", ""))


def _manual(c: dict[str, Any], out_file: Path, source_note: str | None) -> ModelResult:
    if not out_file.exists():
        raise AssetGenError(f"Datei {out_file} fehlt. Von Hand ablegen und Befehl wiederholen "
                            "(mit --quelle 'Anbieter, Modell, Plan').")
    if not source_note:
        raise AssetGenError("Bei manueller Ablage --quelle angeben (Anbieter, Modell, Plan/Lizenz).")
    return ModelResult(out_file, "manuell", source_note, c.get("license", "manuell geprüft"))
