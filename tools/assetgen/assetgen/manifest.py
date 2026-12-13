"""Asset-Manifest: eine Zeile Herkunft für jedes Asset.

Pflicht für alle KI-erzeugten Inhalte, weil
- Steam die Offenlegung KI-erzeugter Inhalte verlangt, die Spieler sehen oder hören,
- manche Anbieter-Lizenzen eine Namensnennung fordern (z. B. Meshy Free: CC BY 4.0),
- wir jederzeit wissen müssen, welches Asset mit welchem Modell und welcher Lizenz entstand.
"""

from __future__ import annotations

import datetime as dt
import json
from pathlib import Path
from typing import Any

from .util import ASSETS, AssetGenError

MANIFEST = ASSETS / "manifest.json"
STATUSES = ("entwurf", "in_pruefung", "freigegeben", "abgelehnt")


def _load() -> dict[str, Any]:
    if not MANIFEST.exists():
        return {"version": 1, "assets": {}}
    return json.loads(MANIFEST.read_text(encoding="utf-8"))


def _save(data: dict[str, Any]) -> None:
    MANIFEST.parent.mkdir(parents=True, exist_ok=True)
    data["assets"] = dict(sorted(data["assets"].items()))
    MANIFEST.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def now() -> str:
    return dt.datetime.now(dt.timezone.utc).replace(microsecond=0).isoformat()


def get(asset_id: str) -> dict[str, Any] | None:
    return _load()["assets"].get(asset_id)


def upsert(asset_id: str, **fields: Any) -> dict[str, Any]:
    data = _load()
    entry = data["assets"].setdefault(asset_id, {
        "id": asset_id,
        "status": "entwurf",
        "erstellt": now(),
        "schritte": [],
    })
    entry.update({k: v for k, v in fields.items() if v is not None})
    entry["geaendert"] = now()
    _save(data)
    return entry


def add_step(asset_id: str, step: dict[str, Any]) -> None:
    """Protokolliert einen Erzeugungsschritt (Anbieter, Modell, Prompt, Lizenz, Dateien)."""
    data = _load()
    if asset_id not in data["assets"]:
        raise AssetGenError(f"Asset {asset_id} ist nicht im Manifest. Zuerst 'neu' ausführen.")
    entry = data["assets"][asset_id]
    step = {"zeit": now(), **step}
    entry["schritte"].append(step)
    if step.get("ki_generiert"):
        entry["ki_generiert"] = True
    if step.get("namensnennung"):
        entry.setdefault("namensnennungen", [])
        if step["namensnennung"] not in entry["namensnennungen"]:
            entry["namensnennungen"].append(step["namensnennung"])
    entry["geaendert"] = now()
    _save(data)


def set_status(asset_id: str, status: str, note: str | None = None, by: str | None = None) -> None:
    if status not in STATUSES:
        raise AssetGenError(f"Status muss einer von {STATUSES} sein.")
    data = _load()
    if asset_id not in data["assets"]:
        raise AssetGenError(f"Asset {asset_id} unbekannt.")
    entry = data["assets"][asset_id]
    entry["status"] = status
    entry.setdefault("pruefungen", []).append({"zeit": now(), "status": status, "notiz": note, "von": by})
    entry["geaendert"] = now()
    _save(data)


def all_assets() -> list[dict[str, Any]]:
    return list(_load()["assets"].values())


def report() -> str:
    """Übersicht für die Steam-Offenlegung und die Credits."""
    assets = all_assets()
    ki = [a for a in assets if a.get("ki_generiert") and a.get("status") == "freigegeben"]
    lines = ["# KI-Asset-Bericht", "", f"Freigegebene Assets gesamt: {sum(1 for a in assets if a.get('status') == 'freigegeben')}",
             f"Davon KI-generiert: {len(ki)}", ""]
    by_kind: dict[str, list[str]] = {}
    providers: set[str] = set()
    credits: set[str] = set()
    for a in ki:
        by_kind.setdefault(a.get("art", "unbekannt"), []).append(a["id"])
        for s in a.get("schritte", []):
            if s.get("ki_generiert"):
                providers.add(f"{s.get('anbieter')} / {s.get('modell')}")
        credits.update(a.get("namensnennungen", []))
    lines.append("## Nach Art")
    for kind, ids in sorted(by_kind.items()):
        lines.append(f"- {kind}: {len(ids)} ({', '.join(sorted(ids)[:10])}{' …' if len(ids) > 10 else ''})")
    lines += ["", "## Verwendete Anbieter und Modelle"] + [f"- {p}" for p in sorted(providers)]
    lines += ["", "## Pflicht-Namensnennungen (Credits)"] + ([f"- {c}" for c in sorted(credits)] or ["- keine"])
    if not ki:
        lines += ["", "Keine freigegebenen KI-Inhalte: für vorab generierte Inhalte ist derzeit keine Steam-Offenlegung nötig."]
        return "\n".join(lines)
    lines += ["", "## Vorschlag für die Steam-Offenlegung (vorab generierte Inhalte)",
              "Teile der 3D-Modelle, Texturen und Illustrationen wurden mit generativer KI erstellt "
              "und anschließend von unserem Team geprüft, überarbeitet und in das Spiel eingebunden. "
              "Das Spiel erzeugt während des Spielens keine Inhalte mit KI.",
              "", "(Text vor Veröffentlichung an den tatsächlichen Stand anpassen.)"]
    return "\n".join(lines)
