"""Kommandozeile der Asset-Pipeline. Hilfe: python tools/assetgen/run.py --help"""

from __future__ import annotations

import argparse
import json
import shutil
import subprocess
import sys
import tomllib
from pathlib import Path

from . import images, manifest, models3d
from .util import ASSETS, REPO_ROOT, TOOL_ROOT, AssetGenError, info, load_config, load_env, rel

KINDS = ("gebaeude", "figur", "requisit", "vegetation", "portraet", "illustration", "ui", "textur", "karte")


def load_styles() -> dict:
    path = TOOL_ROOT / "styles.toml"
    with path.open("rb") as f:
        return tomllib.load(f)["stil"]


def cmd_neu(a: argparse.Namespace, cfg: dict) -> None:
    if manifest.get(a.id):
        raise AssetGenError(f"Asset {a.id} existiert bereits.")
    entry = manifest.upsert(a.id, art=a.art, titel=a.titel, brief=a.brief, auftrag=a.auftrag)
    print(json.dumps(entry, ensure_ascii=False, indent=2))


def cmd_bild(a: argparse.Namespace, cfg: dict) -> None:
    entry = manifest.get(a.id)
    if not entry:
        raise AssetGenError(f"Asset {a.id} unbekannt. Zuerst: run.py neu {a.id} --art … --titel … --brief …")
    styles = load_styles()
    if a.stil not in styles:
        raise AssetGenError(f"Stil '{a.stil}' unbekannt. Vorhanden: {', '.join(styles)}")
    style = styles[a.stil]
    brief = a.prompt or entry.get("brief", "")
    prompt = f"{style['praefix'].strip()} {brief.strip()} {style.get('suffix', '').strip()}".strip()
    width, height = style.get("groesse", [1024, 1024])
    provider = a.anbieter or cfg["standard"]["bildanbieter"]
    req = images.ImageRequest(prompt=prompt, negative=style.get("negativ", ""), width=width, height=height,
                              count=a.anzahl, seed=a.seed, transparent=bool(style.get("transparent", False)))
    result = images.generate(provider, cfg, req, ASSETS / "concepts" / a.id, a.id, dry_run=a.probelauf)
    if a.probelauf:
        print(prompt)
        return
    manifest.add_step(a.id, {
        "schritt": "bild", "stil": a.stil, "anbieter": result.provider, "modell": result.model,
        "prompt": prompt, "negativ": req.negative, "seed": a.seed, "lizenz": result.license,
        "namensnennung": result.attribution, "ki_generiert": True,
        "dateien": [rel(p) for p in result.files], **result.extra,
    })
    for p in result.files:
        print(rel(p))


def cmd_modell(a: argparse.Namespace, cfg: dict) -> None:
    if not manifest.get(a.id):
        raise AssetGenError(f"Asset {a.id} unbekannt.")
    image = (REPO_ROOT / a.bild).resolve() if a.bild else None
    provider = a.anbieter or cfg["standard"]["modellanbieter"]
    if provider != "manuell" and not a.probelauf and (image is None or not image.exists()):
        raise AssetGenError("--bild muss auf ein vorhandenes Konzeptbild zeigen (Pfad relativ zum Repo).")
    out_file = ASSETS / "raw" / a.id / f"{a.id}.glb"
    result = models3d.generate(provider, cfg, image or Path(), out_file, dry_run=a.probelauf, source_note=a.quelle)
    if a.probelauf:
        return
    manifest.add_step(a.id, {
        "schritt": "modell", "anbieter": result.provider, "modell": result.model, "lizenz": result.license,
        "namensnennung": result.attribution, "ki_generiert": provider != "manuell" or bool(a.ki),
        "eingabe": rel(image) if image else None, "dateien": [rel(out_file)], **result.extra,
    })
    print(rel(out_file))


def cmd_nachbearbeiten(a: argparse.Namespace, cfg: dict) -> None:
    src = ASSETS / "raw" / a.id / f"{a.id}.glb"
    if a.eingabe:
        src = (REPO_ROOT / a.eingabe).resolve()
    if not src.exists():
        raise AssetGenError(f"Eingabe fehlt: {rel(src)}")
    out = ASSETS / "processed" / a.id / f"{a.id}.glb"
    preview = ASSETS / "processed" / a.id / f"{a.id}_vorschau.png"
    out.parent.mkdir(parents=True, exist_ok=True)
    blender = cfg.get("blender", {}).get("programm", "blender")
    script = TOOL_ROOT / "blender" / "postprocess.py"
    cmd = [blender, "-b", "--factory-startup", "--python", str(script), "--",
           "--input", str(src), "--output", str(out), "--height", str(a.hoehe),
           "--max-tris", str(a.max_dreiecke), "--rotate-z", str(a.drehen), "--preview", str(preview)]
    info("Starte Blender: " + " ".join(cmd))
    try:
        proc = subprocess.run(cmd, capture_output=True, text=True, timeout=1800)
    except FileNotFoundError:
        raise AssetGenError(f"Blender nicht gefunden ('{blender}'). Pfad in config.toml unter [blender] programm eintragen.") from None
    stats_line = next((line for line in proc.stdout.splitlines() if line.startswith("ASSETGEN_STATS ")), None)
    if proc.returncode != 0 or not stats_line or not out.exists():
        raise AssetGenError(f"Blender-Nachbearbeitung fehlgeschlagen:\n{(proc.stdout + proc.stderr)[-2000:]}")
    stats = json.loads(stats_line.split(" ", 1)[1])
    stats["vorschau"] = rel(preview) if preview.exists() else ""
    manifest.add_step(a.id, {"schritt": "nachbearbeitung", "anbieter": "blender", "ki_generiert": False,
                             "parameter": {"hoehe_m": a.hoehe, "max_dreiecke": a.max_dreiecke, "drehung": a.drehen},
                             "kennzahlen": stats, "dateien": [rel(out)]})
    print(json.dumps(stats, ensure_ascii=False, indent=2))


def cmd_einbinden(a: argparse.Namespace, cfg: dict) -> None:
    entry = manifest.get(a.id)
    if not entry:
        raise AssetGenError(f"Asset {a.id} unbekannt.")
    if entry.get("status") != "freigegeben" and not a.ungeprueft:
        raise AssetGenError("Nur freigegebene Assets werden eingebunden (Freigabe durch art-director). "
                            "Für Platzhalter im Prototyp: --ungeprueft.")
    candidates = [ASSETS / "processed" / a.id / f"{a.id}.glb"] + sorted((ASSETS / "concepts" / a.id).glob("*_v*.*"))
    src = (REPO_ROOT / a.datei).resolve() if a.datei else next((c for c in candidates if c.exists()), None)
    if not src or not src.exists():
        raise AssetGenError("Keine einbindbare Datei gefunden (--datei angeben).")
    folder = {"gebaeude": "models/gebaeude", "figur": "models/figuren", "requisit": "models/requisiten",
              "vegetation": "models/vegetation", "portraet": "art/portraets", "illustration": "art/illustrationen",
              "ui": "ui", "textur": "textures", "karte": "art/karten"}.get(entry.get("art", ""), "misc")
    target = REPO_ROOT / "game" / "assets" / folder / f"{a.id}{src.suffix}"
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(src, target)
    manifest.upsert(a.id, eingebunden=rel(target))
    print(rel(target))


def cmd_status(a: argparse.Namespace, cfg: dict) -> None:
    manifest.set_status(a.id, a.status, a.notiz, a.von)
    print(f"{a.id}: {a.status}")


def cmd_liste(a: argparse.Namespace, cfg: dict) -> None:
    for e in manifest.all_assets():
        if a.status and e.get("status") != a.status:
            continue
        print(f"{e['id']:<32} {e.get('art', ''):<12} {e.get('status', ''):<12} {e.get('titel', '')}")


def cmd_bericht(a: argparse.Namespace, cfg: dict) -> None:
    text = manifest.report()
    if a.datei:
        Path(REPO_ROOT / a.datei).write_text(text + "\n", encoding="utf-8")
        print(a.datei)
    else:
        print(text)


def build_parser() -> argparse.ArgumentParser:
    p = argparse.ArgumentParser(prog="assetgen", description="BecomeACount Asset-Pipeline")
    sub = p.add_subparsers(dest="befehl", required=True)

    s = sub.add_parser("neu", help="Asset im Manifest anlegen")
    s.add_argument("id", help="kebab-case, z. B. bauernhaus-wetterau-01")
    s.add_argument("--art", required=True, choices=KINDS)
    s.add_argument("--titel", required=True)
    s.add_argument("--brief", required=True, help="inhaltliche Beschreibung auf Englisch (für die Prompts)")
    s.add_argument("--auftrag", help="Ticket-Nummer aus docs/backlog")
    s.set_defaults(fn=cmd_neu)

    s = sub.add_parser("bild", help="Konzeptbild oder 2D-Grafik erzeugen")
    s.add_argument("id")
    s.add_argument("--stil", default="konzept3d", help="Schlüssel aus tools/assetgen/styles.toml")
    s.add_argument("--anbieter", help="openai | gemini | bfl | comfyui (Standard aus config.toml)")
    s.add_argument("--anzahl", type=int, default=1)
    s.add_argument("--seed", type=int)
    s.add_argument("--prompt", help="überschreibt den Brief aus dem Manifest")
    s.add_argument("--probelauf", action="store_true", help="nur Anfrage anzeigen, nichts senden")
    s.set_defaults(fn=cmd_bild)

    s = sub.add_parser("modell", help="3D-Modell aus Konzeptbild erzeugen")
    s.add_argument("id")
    s.add_argument("--bild", help="Pfad zum freigegebenen Konzeptbild")
    s.add_argument("--anbieter", help="meshy | command | manuell")
    s.add_argument("--quelle", help="nur bei manuell: Anbieter, Modell, Plan")
    s.add_argument("--ki", action="store_true", help="nur bei manuell: Datei ist KI-generiert")
    s.add_argument("--probelauf", action="store_true")
    s.set_defaults(fn=cmd_modell)

    s = sub.add_parser("nachbearbeiten", help="Blender: skalieren, Ursprung, Dreiecke reduzieren, Vorschau")
    s.add_argument("id")
    s.add_argument("--hoehe", type=float, required=True, help="Zielhöhe in Metern")
    s.add_argument("--max-dreiecke", type=int, default=15000)
    s.add_argument("--drehen", type=float, default=0.0, help="Grad um die Hochachse")
    s.add_argument("--eingabe", help="anderer Eingabepfad als assets/raw/<id>/<id>.glb")
    s.set_defaults(fn=cmd_nachbearbeiten)

    s = sub.add_parser("status", help="Prüfstatus setzen (entwurf, in_pruefung, freigegeben, abgelehnt)")
    s.add_argument("id")
    s.add_argument("status", choices=manifest.STATUSES)
    s.add_argument("--notiz")
    s.add_argument("--von", help="Rolle, z. B. art-director")
    s.set_defaults(fn=cmd_status)

    s = sub.add_parser("einbinden", help="freigegebenes Asset nach game/assets kopieren")
    s.add_argument("id")
    s.add_argument("--datei", help="bestimmte Datei statt automatischer Wahl")
    s.add_argument("--ungeprueft", action="store_true", help="nur für Prototyp-Platzhalter")
    s.set_defaults(fn=cmd_einbinden)

    s = sub.add_parser("liste", help="Assets auflisten")
    s.add_argument("--status", choices=manifest.STATUSES)
    s.set_defaults(fn=cmd_liste)

    s = sub.add_parser("bericht", help="Bericht für Steam-KI-Offenlegung und Credits")
    s.add_argument("--datei", help="Ausgabedatei relativ zum Repo, z. B. docs/ki-assets-bericht.md")
    s.set_defaults(fn=cmd_bericht)
    return p


def main(argv: list[str] | None = None) -> int:
    load_env()
    args = build_parser().parse_args(argv)
    try:
        cfg = load_config()
        args.fn(args, cfg)
        return 0
    except AssetGenError as e:
        print(f"FEHLER: {e}", file=sys.stderr)
        return 2
