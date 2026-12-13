"""Bildanbieter. Jeder Anbieter liefert gespeicherte Dateien plus Metadaten für das Manifest.

Unterstützt:
  openai   – OpenAI Images API (gpt-image-*), Cloud
  gemini   – Google Gemini API (Bildmodelle), Cloud
  bfl      – Black Forest Labs API (FLUX), Cloud, kommerzielle Rechte laut BFL inklusive
  comfyui  – lokales ComfyUI mit eigenem Workflow (z. B. FLUX.2 klein 4B, Apache 2.0)
"""

from __future__ import annotations

import base64
import copy
import json
import os
import urllib.parse
import uuid
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

from .util import REPO_ROOT, AssetGenError, download, http_json, info, poll, require_env


@dataclass
class ImageRequest:
    prompt: str
    negative: str
    width: int
    height: int
    count: int
    seed: int | None
    transparent: bool = False


@dataclass
class ImageResult:
    files: list[Path]
    provider: str
    model: str
    license: str
    attribution: str | None = None
    extra: dict[str, Any] = field(default_factory=dict)


def generate(provider: str, cfg: dict[str, Any], req: ImageRequest, out_dir: Path, stem: str,
             dry_run: bool = False) -> ImageResult:
    try:
        pcfg = cfg["image"][provider]
    except KeyError:
        raise AssetGenError(f"Bildanbieter '{provider}' ist in config.toml nicht konfiguriert.") from None
    fn = {"openai": _openai, "gemini": _gemini, "bfl": _bfl, "comfyui": _comfyui}.get(provider)
    if fn is None:
        raise AssetGenError(f"Unbekannter Bildanbieter: {provider}")
    out_dir.mkdir(parents=True, exist_ok=True)
    return fn(pcfg, req, out_dir, stem, dry_run)


def _next_paths(out_dir: Path, stem: str, count: int, suffix: str = ".png") -> list[Path]:
    existing = sorted(out_dir.glob(f"{stem}_v*.*"))  # Versionen über alle Dateiendungen zählen
    start = len(existing) + 1
    return [out_dir / f"{stem}_v{start + i:02d}{suffix}" for i in range(count)]


def _dry(provider: str, payload: Any, model: str, license_: str) -> ImageResult:
    info(f"[Probelauf] {provider}: " + json.dumps(payload, ensure_ascii=False)[:1500])
    return ImageResult(files=[], provider=provider, model=model, license=license_, extra={"probelauf": True})


# --- OpenAI ---------------------------------------------------------------

def _openai(c: dict[str, Any], req: ImageRequest, out_dir: Path, stem: str, dry: bool) -> ImageResult:
    model = c.get("model", "gpt-image-2")
    prompt = req.prompt + (f"\nAvoid: {req.negative}" if req.negative else "")
    payload: dict[str, Any] = {"model": model, "prompt": prompt, "n": req.count,
                               "size": c.get("size", f"{req.width}x{req.height}"),
                               "quality": c.get("quality", "high")}
    if req.transparent:
        payload["background"] = "transparent"
    if dry:
        return _dry("openai", payload, model, c.get("license", ""))
    key = require_env(c.get("api_key_env", "OPENAI_API_KEY"))
    resp = http_json("POST", c.get("base_url", "https://api.openai.com/v1") + "/images/generations",
                     {"Authorization": f"Bearer {key}"}, payload, timeout=600)
    paths = _next_paths(out_dir, stem, len(resp.get("data", [])))
    for item, path in zip(resp.get("data", []), paths):
        if item.get("b64_json"):
            path.write_bytes(base64.b64decode(item["b64_json"]))
        elif item.get("url"):
            download(item["url"], path)
    return ImageResult(paths, "openai", model, c.get("license", ""))


# --- Google Gemini ---------------------------------------------------------

def _gemini(c: dict[str, Any], req: ImageRequest, out_dir: Path, stem: str, dry: bool) -> ImageResult:
    model = c.get("model", "")
    if not model:
        raise AssetGenError("config.toml: [image.gemini] model ist leer. Aktuelles Gemini-Bildmodell eintragen.")
    prompt = req.prompt + (f"\nAvoid: {req.negative}" if req.negative else "")
    payload = {"contents": [{"parts": [{"text": prompt}]}],
               "generationConfig": {"responseModalities": ["TEXT", "IMAGE"]}}
    if dry:
        return _dry("gemini", payload, model, c.get("license", ""))
    key = require_env(c.get("api_key_env", "GEMINI_API_KEY"))
    base = c.get("base_url", "https://generativelanguage.googleapis.com/v1beta")
    files: list[Path] = []
    for _ in range(req.count):
        resp = http_json("POST", f"{base}/models/{model}:generateContent", {"x-goog-api-key": key}, payload, timeout=600)
        for cand in resp.get("candidates", []):
            for part in cand.get("content", {}).get("parts", []):
                inline = part.get("inlineData") or part.get("inline_data")
                if inline and inline.get("data"):
                    path = _next_paths(out_dir, stem, 1)[0]
                    path.write_bytes(base64.b64decode(inline["data"]))
                    files.append(path)
    if not files:
        raise AssetGenError("Gemini hat kein Bild geliefert (evtl. Inhaltsfilter oder falsches Modell).")
    return ImageResult(files, "gemini", model, c.get("license", ""))


# --- Black Forest Labs (FLUX) ---------------------------------------------

def _bfl(c: dict[str, Any], req: ImageRequest, out_dir: Path, stem: str, dry: bool) -> ImageResult:
    endpoint = c.get("endpoint", "")
    if not endpoint:
        raise AssetGenError("config.toml: [image.bfl] endpoint fehlt (z. B. aktuelles FLUX-Pro-Modell).")
    payload: dict[str, Any] = {"prompt": req.prompt, "width": req.width, "height": req.height}
    if req.seed is not None:
        payload["seed"] = req.seed
    if dry:
        return _dry("bfl", payload, endpoint, c.get("license", ""))
    key = require_env(c.get("api_key_env", "BFL_API_KEY"))
    base = c.get("base_url", "https://api.bfl.ai/v1")
    files: list[Path] = []
    for i in range(req.count):
        if req.seed is not None:
            payload["seed"] = req.seed + i
        job = http_json("POST", f"{base}/{endpoint}", {"x-key": key}, payload)
        polling_url = job.get("polling_url") or f"{base}/get_result?id={job['id']}"
        result = poll(lambda: http_json("GET", polling_url, {"x-key": key}),
                      is_done=lambda r: r.get("status") == "Ready",
                      is_failed=lambda r: r.get("status") if r.get("status") in
                      ("Error", "Failed", "Content Moderated", "Request Moderated", "Task not found") else None,
                      interval=2.0, timeout=600, label="FLUX-Bild")
        path = _next_paths(out_dir, stem, 1, ".jpg" if c.get("output_format", "jpeg") == "jpeg" else ".png")[0]
        download(result["result"]["sample"], path)
        files.append(path)
    return ImageResult(files, "bfl", endpoint, c.get("license", ""))


# --- Lokales ComfyUI -------------------------------------------------------

def _fill(node: Any, values: dict[str, Any]) -> Any:
    """Ersetzt Platzhalter wie {{PROMPT}} in allen Zeichenketten eines ComfyUI-API-Workflows."""
    if isinstance(node, dict):
        return {k: _fill(v, values) for k, v in node.items()}
    if isinstance(node, list):
        return [_fill(v, values) for v in node]
    if isinstance(node, str):
        stripped = node.strip()
        if stripped.startswith("{{") and stripped.endswith("}}") and stripped[2:-2] in values:
            return values[stripped[2:-2]]  # ganzer Wert -> Typ bleibt erhalten (int für SEED usw.)
        for k, v in values.items():
            node = node.replace("{{" + k + "}}", str(v))
        return node
    return node


def _comfyui(c: dict[str, Any], req: ImageRequest, out_dir: Path, stem: str, dry: bool) -> ImageResult:
    workflow_path = REPO_ROOT / c.get("workflow", "tools/assetgen/workflows/txt2img_api.json")
    if not workflow_path.exists():
        raise AssetGenError(
            f"ComfyUI-Workflow fehlt: {workflow_path}. In ComfyUI den Workflow über 'Export (API)' speichern "
            "und Platzhalter {{PROMPT}}, {{NEGATIVE}}, {{SEED}}, {{WIDTH}}, {{HEIGHT}} einsetzen "
            "(siehe tools/assetgen/workflows/README.md).")
    template = json.loads(workflow_path.read_text(encoding="utf-8"))
    model_label = c.get("model_label", "ComfyUI-Workflow")
    base = c.get("base_url", "http://127.0.0.1:8188").rstrip("/")
    seed0 = req.seed if req.seed is not None else int.from_bytes(os.urandom(4), "little")
    files: list[Path] = []
    for i in range(req.count):
        wf = _fill(copy.deepcopy(template), {"PROMPT": req.prompt, "NEGATIVE": req.negative,
                                             "SEED": seed0 + i, "WIDTH": req.width, "HEIGHT": req.height})
        if dry:
            return _dry("comfyui", {"workflow": workflow_path.name, "seed": seed0}, model_label, c.get("license", ""))
        job = http_json("POST", f"{base}/prompt", None, {"prompt": wf, "client_id": str(uuid.uuid4())})
        prompt_id = job["prompt_id"]

        def fetch() -> Any:
            return http_json("GET", f"{base}/history/{prompt_id}").get(prompt_id)

        def failed(h: Any) -> str | None:
            if h and h.get("status", {}).get("status_str") == "error":
                return "ComfyUI meldet einen Fehler im Workflow"
            return None

        hist = poll(fetch, is_done=lambda h: bool(h) and h.get("status", {}).get("completed", False),
                    is_failed=failed, interval=2.0, timeout=1800, label="ComfyUI")
        for node_out in hist.get("outputs", {}).values():
            for img in node_out.get("images", []):
                if img.get("type") != "output":
                    continue
                query = urllib.parse.urlencode({"filename": img["filename"], "subfolder": img.get("subfolder", ""),
                                                "type": img["type"]})
                path = _next_paths(out_dir, stem, 1)[0]
                download(f"{base}/view?{query}", path)
                files.append(path)
    return ImageResult(files, "comfyui", model_label, c.get("license", ""), extra={"seed_start": seed0})
