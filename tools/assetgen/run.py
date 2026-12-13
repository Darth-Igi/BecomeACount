#!/usr/bin/env python3
"""Startpunkt der Asset-Pipeline. Aus dem Repo-Wurzelverzeichnis: python tools/assetgen/run.py --help"""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

from assetgen.cli import main  # noqa: E402

if __name__ == "__main__":
    raise SystemExit(main())
