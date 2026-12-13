# Designwerte

Spielwerte, die keine Quellenwerte sind. Jede Zeile nennt Einheit, Begründung und Fundstelle im Code.

| Wert | Einheit | Stand | Begründung | Code |
|---|---|---|---|---|
| Verbrauch je Kopf | 1 Scheffel je 30 Spieltage | Platzhalter | Prototyp | `Simulation.VerbrauchTageJeScheffelUndKopf` |
| Ernte je Morgen | 2–4 Scheffel, Missernte 0–1 | Platzhalter | Prototyp | `Simulation.Ernte` |
| Missernte-Wahrscheinlichkeit | 100 Promille je Jahr | Platzhalter | Prototyp | `Simulation.Ernte` |
| Zins Startbauer | 60 Pfennig zu Martini | Platzhalter | Prototyp | `Simulation.CreatePrototype` |
| Mahnfrist (Mahnung bis Buße) | 14 Spieltage | Platzhalter | Prototyp, GDD-Stufenleiter | `MahnWerte.MahnfristTage` |
| Bußefrist (Buße bis Klage) | 30 Spieltage | Platzhalter | Prototyp | `MahnWerte.BussefristTage` |
| Buße | 500 Promille des Jahreszinses | Platzhalter | Prototyp | `MahnWerte.BussePromille` |
