# Nächste Schritte (Stand 31.12.2026, Feierabend)

Übergabe für die nächste Claude-Code-Sitzung. Nach Erledigung aktualisieren oder löschen.

## Stand

- **Plattform:** .NET 10, Godot 4.8 (ADR 0005). Windows-Export läuft.
- **Kern:** 237 Tests grün (lokal geprüft 31.12., nach den Datenänderungen; Godot-Prüfsumme unverändert). CI „sim-tests“ unter Ubuntu und Windows grün (15.12.): Prüfsummen auf Linux gleich.
- **Referenzprüfsummen:**
  - T02 (150 Jahre, Seed 42, mit Befehlen): `AAEA04BA05274737`.
  - Godot-Prüflauf `godot --headless --path game -- --tage=400 --verkauf=100`: `FAB50FE1240EA6B2`.
- **Frontend:** Prototyp-HUD (T04) mit Fenster ausprobiert (14.12.): Spiel startet, Knöpfe funktionieren.
- **Daten:** Wetterau 1250 (Format v1), Heimatort Trais. 9 Häuser, 13 Personen, 13 Rechte.
- **Lokale Quellen** (`quellen-lokal/`, nicht im Repo): Baur als Text (bis 1299); **neu** Küther 1959 (Scan und `kuether-1959-ocr.txt`; Fußnoten am Seitenbild prüfen); LAGIS-Auszüge Trais, Gambach, Ober-Hörgern, Münzenberg, Burg Münzenberg, Eberstadt, Heuchelheim, Nieder-Hörgern, Altenburg.

## Erledigt am 14.–23.12.

| Commit | Inhalt |
|---|---|
| `892df10` | Antworten zu Fragen 3, 10 (Variante b: kein festes Ereignis) und 18 (vorläufig) |
| `b2e8a9c` | CI grün, neue LAGIS-Auszüge vermerkt |
| `30a5401` | **ADR 0007 Datenformat v2 (vorgeschlagen)**; ADR 0004 N13 (Frage 4 endgültig), ADR 0006 N9 (Verstorbene bleiben) |
| `c912a3d` | Historie: `stand-der-haeuser.md`, `geschichte-nach-1250.md` (Kompendium), `familienbuch-vorbilder.md`, K5 |
| `93f1645` | Offene Fragen: Frage 7 ausführlich neu, Fragen 23–29 |
| `3191b35` | Design: `pflichten-mahnwesen.md`, `erbfolge-ki-anforderungen.md`, `gdd-vorschlaege.md` (G1–G3), Rechnungsmark und Mahnwerte in `werte.md`; Fragen 30–39 |
| `7cd10fd` | Tickets T20–T29, Übergabe 15.12. |
| `2903140` | Historie: `rechtsstand.md`, `ehen_zwischen_ständen.md`, `trais-kreuzplatte.md`, K6; Antworten zu Fragen 23/24, neue Fragen 40–49 |
| `2610307` | **ADR 0003, Nachtrag N1 (vorgeschlagen):** parametrische Gebäude per Blender-Skript; Ticket T30; `tools/assetgen/blender/` gehört dem `asset-produzent` |
| `9118235` | `asset-produzent`: Ausnahme für Blender-Skripte in T30, Werkzeuge Write und Edit |
| (dieser) | diese Übergabe |

Bis `2903140` ist alles gepusht; die Commits vom 23.12. pusht der Mensch.

## Erledigt am 30.12.

- Antworten des Menschen zu 14 Fragen geprüft und in `docs/design/offene-fragen.md` ergänzt; neue Fragen 50–57.
- ADR 0007 angenommen außer Abschnitt 6 (Rechtsstand); Anteile als Bruch, Bezug `haus` für `vogtei`, `kuechenmeister`.
  Nachträge ADR 0004 N14 und ADR 0006 N10.
- Neu: `docs/historie/grundhoerigkeit-hofaemter.md`, `docs/design/leihe-rechtsstand.md`; Mahnwesen, Erbfolge, Chronik,
  GDD-Vorschläge (G1 neu, G4, G5) und Werte angepasst.
- Vorschläge zu den Fragen 28, 31, 33, 44, 45, 48 (Freilassung), 50 vom Menschen angenommen.
- Fragen 41, 48 (Startstand) und 52: Befund in `docs/historie/aufstieg-und-hausrechte.md`, Vorschlag in
  `docs/design/leihe-rechtsstand.md` Abschnitt 10, `schirm` in ADR 0007 Abschnitt 4.
- Backlog: T14 in T20 aufgegangen, T20 startbar, T21/T22/T27/T28 neu zugeschnitten.

## Erledigt am 31.12.

- Küther 1959 ausgewertet (`docs/historie/kuether-1959.md`), Trais-Daten berichtigt, Fragen 58–62 entschieden (`f55100a`).
- Fragen 40, 51, 53, 54, 55, 56 vom Menschen beantwortet.
- Fragen 41, 48, 57, 63 geklärt und angenommen: Bauer startet als **Eigenmann der Münzenberger** ohne Wahl; keine
  Freiheitsbedingung ab Stufe 4; neue Stufentexte 1, 3, 4, 8, 9; ebenbürtige Ehen in 2 von 3 Generationen; Zins und Besthaupt
  teilen sich anteilig. Grundlage: `docs/historie/freiheit-und-dienst.md`, `docs/design/leihe-rechtsstand.md` Abschnitt 10.
- Neue Fragen 64 (sim-architekt) und 65 (historiker).

## Für den Menschen

### Entscheiden (blockiert Arbeit)

1. **GDD-Übernahme:** G4 und G5 sind inhaltlich entschieden (zuerst Claude-Doc, dann `docs/GDD.md`). G1–G3 sind noch offen.
2. **Fragen 42, 43, 47:** Feld `titel`, Werteliste Rechtsstand, `zensual`. Blockieren T21 und T22 (b).
3. **Frage 52:** neue Rechtsart `schirm`, am besten vor oder mit T20. **Frage 35:** Vertretung bei Gleichstand, blockiert T28. **Frage 7:** Pflichten an Rechten, Empfehlung C.
4. **Frage 18:** Ausdehnung der Region (vorläufig: nördliche Wetterau). Blockiert T29.
5. **CLAUDE.md:** Besitz eintragen – `data/glossar/` historiker, `data/uebersetzungen/` ui-programmierer? Dazu „Bruch“ in
   der Kurzfassung Determinismus und im Skill `determinismus` (Anteile stehen dort noch als Promille).

### Entscheiden (blockiert nichts sofort)

- **Chronik E1–E5** (`docs/design/chronik.md`, Abschnitt 12), Empfehlung: E1 kein vollständiges Protokoll, E2 Ereignisse der KI-Häuser der Region, E3 Geburt/Tod/Heirat aus `PersonState`, E4 Meldungen 1 Spieljahr / höchstens 500, E5 Endchronik automatisch. Beantwortet auch **Frage 13**.
- **Frage 12**, Teilfrage: Bleibt eine Partie nach Inhaltsabgleich „wahre Chronik“?
- **Fragen 34, 37:** Pfändung (für den Eigenmann-Start gebraucht), Heimfall ans Reich.
- **ADR 0003, Nachtrag N1:** erst nach dem Vergleich in T30.

### Besorgen / prüfen

- Titel und Herausgeber der Eppsteiner Lehnsverzeichnisse (Paul Wagner) prüfen (`haus-eppstein`).
- Küther 1959 ist ausgewertet (31.12., `docs/historie/kuether-1959.md`; Entscheidungen: Fragen 58–62). Er schweigt zu Hufenzahl, Bauernstand, Leihe, Mühlenbann und Geleit.
- Löffler 1994 Band 2 (Fernleihe, noch nicht beschafft), Löwenstein 2014 – nötig für Geleit Münzenbergs und Rechte Hanaus (Frage 11).
- T11: lokale Modelle einrichten (`docs/pipeline/LOKAL-EINRICHTEN.md`). Blockiert auch T30.
- Weitere Literatur nach Frage 49 (Freigericht Kaichen, Kleines Kaiserrecht, Weistümer, Adamy 1895).
- Commits vom 30. und 31.12. pushen (`c663934` und alle späteren fehlen laut lokalem Stand auf `origin/main`).

## Für das Team (Lead verteilt)

| Reihenfolge | Ticket | Agent | Startbar? |
|---|---|---|---|
| 1 | **T20** Format 2 (mit T14, Bruch) oder **T25** Pflichten und Forderungen | sim-programmierer, danach qa-tester | **ja**, nacheinander, nie parallel; T25 braucht neue Referenzprüfsumme T02 |
| 2 | **T18** ADR 0008 „Im Spiel entstehende Objekte“ | sim-architekt | **ja** (Frage 19 beantwortet) |
| 3 | Nacharbeit aus `freiheit-und-dienst.md` Abschnitt 6: `rechtsstand.md` E3, `ehen_zwischen_ständen.md`, Stufen von Hanau (7), Eppstein und Isenburg (8) in `stand-der-haeuser.md` und `haeuser.json` prüfen | historiker | **ja** |
| 3a | historische Fragen 34, 38, 39, 65 klären | historiker | **ja**, nach OK des Menschen |
| 3b | Frage 55: Spezifikation königliche Erhebung | game-designer | **ja** |
| 3c | Frage 64: halbe Hufen; Antworten 51 und 54 in ADR 0007/0008 übernehmen | sim-architekt | **ja**, 54 mit T18 |
| 4 | **T26** Spielerbefehle Pflichten | sim-programmierer | nach T25 |
| 5 | **T22 (a)**, **T23**, **T24** Daten, Glossar | historiker, ui-programmierer | nach T20 |
| 6 | **T05/T06** Detail- und Regionalkarte, **T16** Speichern/Laden im Frontend, danach **T19** | godot-, ui-programmierer | ja |
| 7 | **T21**, **T22 (b)** Rechtsstand | sim-programmierer, historiker | nach Fragen 42, 43, 47 |
| 8 | **T27, T28, T29** | siehe Backlog | wartet auf Fragen |
| 9 | **T07/T08/T11** Asset-Pipeline, **T10** Prototyp-Bericht | art-director, asset-produzent, qa-tester | T11 durch den Menschen |
| 10 | **T30** Vergleich Bauernhaus: Blender-Skript gegen Meshy | asset-produzent, art-director | nach T11 (Meshy-Bauernhaus) |
| – | Frage 22 erledigt; Chronik umsetzen nach E1–E5 | sim-programmierer | nach Entscheidung |

## Merkposten

- **Einstieg nächste Sitzung:** T20 starten; parallel die Nacharbeit des `historiker` (Zeile 3), aber nicht gleichzeitig in `haeuser.json` (T20 migriert die Daten).
- `rechtsstand.md` ist in zwei Punkten überholt: Besthaupt (`grundhoerigkeit-hofaemter.md` 3.7) und freier Startbauer
  (`aufstieg-und-hausrechte.md`).
- Der Blender-MCP-Server ließ sich am 23.12. nicht verbinden („Connection closed“). Für T30 nicht nötig (Blender headless).
- ADR-Nummern: 0007 = Datenformat v2, **0008** = Im Spiel entstehende Objekte (T18).
- Format 2 ist brechend; Migration aller Daten per Skript unter `tools/` (T20).
- Godot-Läufe von Agenten können hängen bleiben: nach einem Auftrag Godot-Prozesse prüfen, Editor des Menschen unangetastet lassen.
- Subagenten, die mit „wartet auf eigene Hintergrundarbeit“ enden, liefern keinen zweiten Bericht.
- Export: `build/windows/` vorher anlegen; Release-Export enthält Debug-Symbole.
- Start aus `data/` im Spiel braucht eine Entscheidung `res://` oder `user://`.
- xunit.v3-Wechsel als eigenes Ticket, nicht dringend.
- Spielstand-Leistung leicht über Budget, bis T19 hingenommen.
