# Lizenz der Spielinhalte

| Bestandteil | Lizenz |
|---|---|
| Code (`sim/`, `game/**/*.cs`, `tools/`) | MIT, siehe `LICENSE` |
| Grafiken, 3D-Modelle, Texturen, Texte und Daten (`assets/`, `game/assets/`, `data/`, `docs/`) | [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.de) |

Begründung: Ein Teil der Inhalte entsteht mit KI-Modellen, die nur nicht-kommerziell genutzt werden dürfen
(z. B. FLUX.2 klein 9B, TRELLIS.2 mit NVIDIA-Abhängigkeiten). Die Lizenz CC BY-NC-SA gibt diese Einschränkung
an alle weiter, die die Inhalte übernehmen, und sorgt dafür, dass Bearbeitungen ebenfalls frei bleiben.

Einzelne Inhalte tragen zusätzliche Pflichten ihrer Quelle, etwa Namensnennung bei Meshy-Modellen aus dem
Free-Plan (CC BY 4.0). Die vollständige Liste erzeugt `python tools/assetgen/run.py bericht --datei CREDITS.md`.
