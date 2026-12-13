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
| Aufbewahrung Meldungsliste | 365 Spieltage | Vorschlag (`chronik.md`) | ein Spieljahr = 12 Minuten Echtzeit, ein Zins- und Erntezyklus | – (Frontend, nicht umgesetzt) |
| Höchstzahl Meldungsliste | 500 Meldungen | Vorschlag (`chronik.md`) | Schutz gegen Meldungsfluten | – (Frontend, nicht umgesetzt) |
| Sichtbarkeit in der Meldungsleiste | höchstens 30 Spieltage | Vorschlag (`chronik.md`) | Leiste bleibt kurz, Liste behält alles | – (Frontend, nicht umgesetzt) |
| Rückblick nach dem Laden | Chronik-Einträge der letzten 365 Spieltage | Vorschlag (`chronik.md`) | gleiche Spanne wie die Meldungsliste | – (Frontend, nicht umgesetzt) |
| Endchronik, Ereignisse im Zeitstrahl | höchstens 40 | Vorschlag (`chronik.md`) | lesbar auf einer Doppelseite, etwa 8 je Generation | – (nicht umgesetzt) |
| Endchronik, Zusatzereignisse je Amtszeit eines Oberhaupts | höchstens 6 | Vorschlag (`chronik.md`) | jede Generation bleibt vertreten | – (nicht umgesetzt) |
| Verweise je Chronik-Eintrag | höchstens 6 | Vorschlag (`chronik.md`) | größter Bedarf im Katalog (Missernte: Region und 5 Orte) | – (nicht umgesetzt) |
| Werte je Chronik-Eintrag | höchstens 3 | Vorschlag (`chronik.md`) | größter Bedarf im Katalog | – (nicht umgesetzt) |
| Missernte, Schwelle für Regionseintrag | 300 Promille der Orte der Region | Vorschlag (`chronik.md`) | einzelne Missernten sind Alltag, regionale prägen ein Jahr | – (nicht umgesetzt) |
| Chronik, erwarteter Umfang | ≈ 2.000 Einträge in 150 Spieljahren | Schätzung (`chronik.md`, Abschnitt 6) | Abgleich mit Größenbudget ADR 0006 | – |
| Chronik, Warngrenze im Test | 20.000 Einträge | Vorschlag (`chronik.md`) | darüber stimmt eine Eintragsregel nicht | – (Test, nicht umgesetzt) |
| Anhalten bei wichtigen Ereignissen | Vorgabe an | Vorschlag (`chronik.md`) | Echtzeit: Wichtiges darf nicht unbemerkt vorbeiziehen | – (Frontend, nicht umgesetzt) |
| Anhalten im Familienbuch | Vorgabe an | Vorschlag (`chronik.md`) | Lesen soll keine Spielzeit kosten | – (Frontend, nicht umgesetzt) |
