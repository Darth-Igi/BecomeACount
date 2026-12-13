"""Gemeinsame Hilfsfunktionen: Pfade, .env, Konfiguration, HTTP mit Polling."""

from __future__ import annotations

import base64
import json
import os
import sys
import time
import tomllib
import urllib.error
import urllib.request
from pathlib import Path
from typing import Any, Callable

REPO_ROOT = Path(__file__).resolve().parents[3]
TOOL_ROOT = Path(__file__).resolve().parents[1]
ASSETS = REPO_ROOT / "assets"


class AssetGenError(RuntimeError):
    """Fehler, der dem Agenten als klare Meldung angezeigt wird."""


def load_env() -> None:
    """Liest REPO_ROOT/.env (KEY=VALUE je Zeile), ohne vorhandene Umgebungsvariablen zu überschreiben."""
    env_file = REPO_ROOT / ".env"
    if not env_file.exists():
        return
    for line in env_file.read_text(encoding="utf-8").splitlines():
        line = line.strip()
        if not line or line.startswith("#") or "=" not in line:
            continue
        key, value = line.split("=", 1)
        os.environ.setdefault(key.strip(), value.strip().strip('"').strip("'"))


def load_config() -> dict[str, Any]:
    path = TOOL_ROOT / "config.toml"
    if not path.exists():
        raise AssetGenError(f"Konfiguration fehlt: {path}")
    with path.open("rb") as f:
        return tomllib.load(f)


def require_env(name: str) -> str:
    value = os.environ.get(name, "")
    if not value:
        raise AssetGenError(
            f"Umgebungsvariable {name} fehlt. In .env eintragen (Vorlage: .env.example). "
            "Agenten lesen .env nie selbst aus."
        )
    return value


def http_json(method: str, url: str, headers: dict[str, str] | None = None,
              body: Any = None, timeout: int = 120) -> Any:
    data = None
    all_headers = {"Accept": "application/json"}
    if headers:
        all_headers.update(headers)
    if body is not None:
        data = json.dumps(body).encode("utf-8")
        all_headers["Content-Type"] = "application/json"
    request = urllib.request.Request(url, data=data, headers=all_headers, method=method)
    try:
        with urllib.request.urlopen(request, timeout=timeout) as response:
            raw = response.read()
            return json.loads(raw) if raw else None
    except urllib.error.HTTPError as e:
        detail = e.read().decode("utf-8", errors="replace")[:800]
        raise AssetGenError(f"HTTP {e.code} von {url}: {detail}") from None
    except urllib.error.URLError as e:
        raise AssetGenError(f"Keine Verbindung zu {url}: {e.reason}") from None


def download(url: str, target: Path, headers: dict[str, str] | None = None, timeout: int = 300) -> Path:
    target.parent.mkdir(parents=True, exist_ok=True)
    request = urllib.request.Request(url, headers=headers or {})
    try:
        with urllib.request.urlopen(request, timeout=timeout) as response:
            target.write_bytes(response.read())
    except urllib.error.HTTPError as e:
        raise AssetGenError(f"Download fehlgeschlagen (HTTP {e.code}): {url}") from None
    return target


def poll(fetch: Callable[[], Any], is_done: Callable[[Any], bool], is_failed: Callable[[Any], str | None],
         interval: float = 5.0, timeout: float = 1800.0, label: str = "Auftrag") -> Any:
    """Fragt fetch() wiederholt ab, bis is_done wahr ist, is_failed einen Fehlertext liefert oder die Zeit abläuft."""
    started = time.monotonic()
    while True:
        result = fetch()
        failure = is_failed(result)
        if failure:
            raise AssetGenError(f"{label} fehlgeschlagen: {failure}")
        if is_done(result):
            return result
        if time.monotonic() - started > timeout:
            raise AssetGenError(f"{label}: Zeitüberschreitung nach {int(timeout)} s")
        time.sleep(interval)


def image_to_data_uri(path: Path) -> str:
    mime = {".png": "image/png", ".jpg": "image/jpeg", ".jpeg": "image/jpeg", ".webp": "image/webp"}.get(
        path.suffix.lower())
    if not mime:
        raise AssetGenError(f"Bildformat nicht unterstützt: {path.suffix}")
    return f"data:{mime};base64,{base64.b64encode(path.read_bytes()).decode('ascii')}"


def info(message: str) -> None:
    print(message, file=sys.stderr)


def rel(path: Path) -> str:
    try:
        return str(path.resolve().relative_to(REPO_ROOT))
    except ValueError:
        return str(path)
