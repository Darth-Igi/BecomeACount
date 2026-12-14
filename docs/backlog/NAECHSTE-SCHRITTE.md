# Nächste Schritte (Stand 15.12.2026, Abend)

Übergabe für die nächste Claude-Code-Sitzung. Nach Erledigung aktualisieren oder löschen.

## Stand

- **Plattform:** .NET 10, Godot 4.8 (ADR 0005). Windows-Export läuft.
- **Kern:** 237 Tests grün. CI „sim-tests“ unter Ubuntu und Windows grün (15.12.): Prüfsummen auf Linux gleich.
- **Referenzprüfsummen:**
  - T02 (150 Jahre, Seed 42, mit Befehlen): `AAEA04BA05274737`.
  - Godot-Prüflauf `godot --headless --path game -- --tage=400 --verkauf=100`: `FAB50FE1240EA6B2`.
- **Frontend:** Prototyp-HUD (T04) mit Fenster ausprobiert (14.12.): Spiel startet, Knöpfe funktionieren.
- **Daten:** Wetterau 1250 (Format v1), Heimatort Trais. 9 Häuser, 13 Personen, 13 Rechte.
- **Lokale Quellen** (`quellen-lokal/`, nicht im Repo): Baur als Text (bis 1299); LAGIS-Auszüge Trais, Gambach, Ober-Hörgern, **neu** Münzenberg, Burg Münzenberg, Eberstadt, Heuchelheim, Nieder-Hörgern, Altenburg.

## Erledigt am 14./15.12.

| Commit | Inhalt |
|---|---|
| `892df10` | Antworten zu Fragen 3, 10 (Variante b: kein festes Ereignis) und 18 (vorläufig) |
| `b2e8a9c` | CI grün, neue LAGIS-Auszüge vermerkt |
| `30a5401` | **ADR 0007 Datenformat v2 (vorgeschlagen)**; ADR 0004 N13 (Frage 4 endgültig), ADR 0006 N9 (Verstorbene bleiben) |
| `c912a3d` | Historie: `stand-der-haeuser.md`, `geschichte-nach-1250.md` (Kompendium), `familienbuch-vorbilder.md`, K5 |
| `93f1645` | Offene Fragen: Frage 7 ausführlich neu, Fragen 23–29 |
| `3191b35` | Design: `pflichten-mahnwesen.md`, `erbfolge-ki-anforderungen.md`, `gdd-vorschlaege.md` (G1–G3), Rechnungsmark und Mahnwerte in `werte.md`; Fragen 30–39 |
| (dieser) | Tickets T20–T29, diese Übergabe |

Nichts davon ist gepusht.

## Für den Menschen

### Entscheiden (blockiert Arbeit)

1. **ADR 0007 annehmen** (`docs/adr/0007-datenformat-v2.md`, Frage 26), vorher:
   - **Frage 23:** Stufe der edelfreien Häuser (Hanau, Eppstein, Isenburg): Stufe 9 mit eigenem Wert ohne Grafentitel (z. B. `edelherr`) oder `herr`? Hängt mit **GDD-Vorschlag G1** (Stufenleiter neu fassen) zusammen.
   - **Frage 24:** Rechtsstand nur `frei`/`unfrei` (sim-architekt) oder `hoerig`/`frei`/`ministerial`/`edelfrei` (historiker)? Dazu Vererbung bei ungleicher Ehe, Freilassung, Bauer frei oder hörig.
   - **Lösung für D053:** Hofämter unterschieden über Feld `amt`.
   → blockiert T20–T24.
2. **Frage 36:** Anteile als Bruch statt Promille (Sechstel). Blockiert T28 und betrifft T14.
3. **Frage 18:** Ausdehnung der Region (du schaust noch nach). Blockiert T29 und Frage 28 (fehlende Münzenberger Erbinnen).
4. **Frage 7:** Pflichten an Rechten, jetzt ausführlich mit Varianten A/B/C (unten in `offene-fragen.md`). Empfehlung C (Mischform). Dazu drei Zusatzfragen.
5. **Fragen 30–31** (Haftung bei Delegation, Afterlehen nach Entzug) – blockieren T27.
6. **GDD-Vorschläge G1–G3** in `docs/design/gdd-vorschlaege.md` (Stufenleiter, Erbfall 1255 aus der Ereignistabelle, Rechnungsmark).
7. **CLAUDE.md:** Besitz eintragen – `data/glossar/` gehört historiker, `data/uebersetzungen/` ui-programmierer? (Vorschlag sim-architekt)

### Entscheiden (blockiert nichts sofort)

- **Chronik E1–E5** (`docs/design/chronik.md`, Abschnitt 12), Empfehlung: E1 kein vollständiges Protokoll, E2 Ereignisse der KI-Häuser der Region, E3 Geburt/Tod/Heirat aus `PersonState`, E4 Meldungen 1 Spieljahr / höchstens 500, E5 Endchronik automatisch. Beantwortet auch **Frage 13**.
- **Frage 21** (Verweisarten der Chronik), Empfehlung steht in der Frage.
- **Frage 12**, Teilfrage: Bleibt eine Partie nach Inhaltsabgleich „wahre Chronik“?
- **Fragen 25, 27, 29, 32–35, 37–39** (Details in `offene-fragen.md`). Viele gehen an den historiker und brauchen nur dein OK zur Weitergabe.

### Besorgen / prüfen

- Titel und Herausgeber der Eppsteiner Lehnsverzeichnisse (Paul Wagner) prüfen (`haus-eppstein`).
- Küther 1959 (bestellt, ca. 20.12.), Löffler 1994 Band 2 (Fernleihe), Löwenstein 2014 – nötig für Geleit Münzenbergs und Rechte Hanaus (Frage 11).
- T11: lokale Modelle einrichten (`docs/pipeline/LOKAL-EINRICHTEN.md`).
- Bei Gelegenheit pushen.

## Für das Team (Lead verteilt)

| Reihenfolge | Ticket | Agent | Startbar? |
|---|---|---|---|
| 1 | **T25** Pflichten und Forderungen im Kern | sim-programmierer, danach qa-tester | **ja**, neue Referenzprüfsumme T02 nötig |
| 2 | **T18** ADR 0008 „Im Spiel entstehende Objekte“ | sim-architekt | **ja** (Frage 19 beantwortet) |
| 3 | historische Fragen 30, 31, 34, 38, 39 klären | historiker | **ja**, nach OK des Menschen |
| 4 | **T26** Spielerbefehle Pflichten | sim-programmierer | nach T25 |
| 5 | **T14** Anteilsprüfung Afterlehen | sim-programmierer | besser nach Frage 36 |
| 6 | **T05/T06** Detail- und Regionalkarte, **T16** Speichern/Laden im Frontend, danach **T19** | godot-, ui-programmierer | ja |
| 7 | **T20–T24** Format 2, Daten, Glossar | sim-programmierer, historiker, ui-programmierer | nach Annahme ADR 0007 |
| 8 | **T27, T28, T29** | siehe Backlog | wartet auf Fragen |
| 9 | **T07/T08/T11** Asset-Pipeline, **T10** Prototyp-Bericht | art-director, asset-produzent, qa-tester | T11 durch den Menschen |
| – | Frage 22 erledigt; Chronik umsetzen nach E1–E5 | sim-programmierer | nach Entscheidung |

## Merkposten

- ADR-Nummern: 0007 = Datenformat v2, **0008** = Im Spiel entstehende Objekte (T18).
- Format 2 ist brechend; Migration aller Daten per Skript unter `tools/` (T20).
- Godot-Läufe von Agenten können hängen bleiben: nach einem Auftrag Godot-Prozesse prüfen, Editor des Menschen unangetastet lassen.
- Subagenten, die mit „wartet auf eigene Hintergrundarbeit“ enden, liefern keinen zweiten Bericht.
- Export: `build/windows/` vorher anlegen; Release-Export enthält Debug-Symbole.
- Start aus `data/` im Spiel braucht eine Entscheidung `res://` oder `user://`.
- xunit.v3-Wechsel als eigenes Ticket, nicht dringend.
- Spielstand-Leistung leicht über Budget, bis T19 hingenommen.
