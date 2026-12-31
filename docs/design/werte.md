# Designwerte

Spielwerte, die keine Quellenwerte sind. Jede Zeile nennt Einheit, Begründung und Fundstelle im Code.

| Wert | Einheit | Stand | Begründung | Code |
|---|---|---|---|---|
| Verbrauch je Kopf | 1 Scheffel je 30 Spieltage | Platzhalter | Prototyp | `Simulation.VerbrauchTageJeScheffelUndKopf` |
| Ernte je Morgen | 2–4 Scheffel, Missernte 0–1 | Platzhalter | Prototyp | `Simulation.Ernte` |
| Missernte-Wahrscheinlichkeit | 100 Promille je Jahr | Platzhalter | Prototyp | `Simulation.Ernte` |
| Zins Startbauer | 60 Pfennig zu Martini | Platzhalter | Prototyp | `Simulation.CreatePrototype` |
| Mahnfrist (Mahnung bis Buße) | 14 Spieltage | Platzhalter | Prototyp, GDD-Stufenleiter; bleibt in `pflichten-mahnwesen.md` | `MahnWerte.MahnfristTage` |
| Bußefrist (Buße bis Klage) | 30 Spieltage | Platzhalter | Prototyp; bleibt in `pflichten-mahnwesen.md` | `MahnWerte.BussefristTage` |
| Buße | 500 Promille des Jahreswerts der Pflicht (heute: des Jahreszinses) | Platzhalter | Prototyp; Jahreswert siehe `pflichten-mahnwesen.md` 3.3.3 | `MahnWerte.BussePromille` |
| Leistungsfrist `Geld`, `Naturalien`, `Erscheinen`, `Burghut`, `Fron` | 0 Spieltage | Platzhalter | fällig am Termin, wie im Prototyp (`pflichten-mahnwesen.md`) | – (nicht umgesetzt) |
| Leistungsfrist `Kriegsdienst` (Aufgebotsfrist) | 14 Spieltage | Platzhalter | Zeit zum Sammeln der Männer | – (nicht umgesetzt) |
| Mindestbuße | 12 Pfennig | Platzhalter | kleine Pflichten sollen spürbar kosten | – (nicht umgesetzt) |
| Gerichtskosten (Klage) | 30 Pfennig | Platzhalter | spürbar, unter der Buße | – (nicht umgesetzt) |
| Klagefrist (Klage bis Urteil) | 30 Spieltage | Platzhalter | etwa ein Gerichtstag im Monat | – (nicht umgesetzt) |
| Drohfrist (Drohung mit Lehnsentzug bis Entscheidung) | 60 Spieltage | Platzhalter | Zeit für eine Reise zum Herrn | – (nicht umgesetzt) |
| Räumungsfrist (Entzug bis streitig) | 30 Spieltage | Platzhalter | letzte Chance vor dem Streit | – (nicht umgesetzt) |
| Entscheidungsfrist Spieler als Gläubiger | 30 Spieltage | Platzhalter | 2,5 Minuten Echtzeit bei 1x | – (nicht umgesetzt) |
| Stundungsaufschub | 90 Spieltage | Platzhalter | eine Jahreszeit | – (nicht umgesetzt) |
| Stundungsaufschlag (Schadensgeld) | 100 Promille des offenen Rests | Platzhalter | Zinsverbot: Schadensersatz statt Zins | – (nicht umgesetzt) |
| Vergleichsfrist | 14 Spieltage | Platzhalter | | – (nicht umgesetzt) |
| Ersatzgeld Kriegsdienst / Burghut / Fron / Erscheinen | 240 Pfennig je Mann / 480 Pfennig je Mann und Jahr / 2 Pfennig je Arbeitstag / 120 Pfennig | Platzhalter | verpasster Dienst wird Geldschuld; Abgleich mit Söldnerlohn später | – (nicht umgesetzt) |
| Ablösepreis Naturalien | 6 Pfennig je Scheffel | Platzhalter | bis Marktpreise existieren | – (nicht umgesetzt) |
| Ablösung Kriegsdienst → Geld | 240 Pfennig je Mann | Platzhalter | wie Ersatzgeld, aber ohne Buße und Gunstverlust | – (nicht umgesetzt) |
| Minderung nach Missernte | 500 Promille der Leistung | Platzhalter | halbe Leistung | – (nicht umgesetzt) |
| Basischance Stundung / Ablösung / Minderung / Vergleich | 600 / 500 / 400 / 300 Promille | Platzhalter | Stundung übliche Bitte, Vergleich nach Urteil schwer | – (nicht umgesetzt) |
| Chance je Punkt Verhandlung über/unter 5 | 40 Promille | Platzhalter | Fähigkeit 0–10 | – (nicht umgesetzt) |
| Chance je Gunstpunkt | 1/5 Promille | Platzhalter | Gunst ±1000 wirkt ±200 | – (nicht umgesetzt) |
| Chancenabschlag je Stufe / je frühere Stundung | 100 / 200 Promille | Platzhalter | spätes Verhandeln ist schwerer | – (nicht umgesetzt) |
| Chancengrenzen | 50 bis 950 Promille | Platzhalter | nie sicher, nie aussichtslos | – (nicht umgesetzt) |
| Missernte-Zuschlag (Minderung) | 300 Promille | Platzhalter | | – (nicht umgesetzt) |
| Abschlag Verwalter (Stundungsbitte) | 200 Promille | Platzhalter | Anwesenheit zählt | – (nicht umgesetzt) |
| Abschlag Gesandter | 150 Promille | entschieden 30.12.2026, Frage 33 (`pflichten-mahnwesen.md` 3.4.8) | schlechter als das Oberhaupt, besser als die Bitte des Verwalters | – (nicht umgesetzt) |
| Gunstskala | −1000 bis +1000 Gunstpunkte, Start 0 | Platzhalter | bis zur Spezifikation Beziehungen | – (nicht umgesetzt) |
| Gunstverlust Mahnung / Buße / Klage / Drohung / Entzug | 20 / 50 / 100 / 150 / 300 Gunstpunkte | Platzhalter | wachsend mit der Stufe | – (nicht umgesetzt) |
| Gunstverlust Verweigerung (einmalig) | 100 Gunstpunkte | Platzhalter | bewusstes Verweigern wiegt schwerer als Unvermögen; bei Pflichtkollision entfällt er | – (nicht umgesetzt) |
| Gunstverlust Stundung gebrochen / Fehlschlag Verhandlung / Auferlegung Delegation | 50 / 10 / 50 Gunstpunkte | Platzhalter | | – (nicht umgesetzt) |
| Gunstgewinn pünktliche Leistung | 5 Gunstpunkte, höchstens bis 300 | Platzhalter | 20 Jahre Treue ≈ eine Klage; Treue allein macht keinen Günstling | – (nicht umgesetzt) |
| Herausgabe-Ausgleich | 150 Gunstpunkte | Platzhalter | Unterwerfung wird anerkannt | – (nicht umgesetzt) |
| Stundungsschwelle `nach_recht` / `nachsichtig` | 0 / −200 Gunstpunkte | Platzhalter | | – (nicht umgesetzt) |
| Entzugsschwelle KI-Gläubiger | −200 Gunstpunkte | Platzhalter | | – (nicht umgesetzt) |
| Ansehensverlust Felonie (Adel) | 100 Ansehenspunkte | Platzhalter | Skala folgt mit Ansehen | – (nicht umgesetzt) |
| Vorlauf Delegation | 14 Spieltage | Platzhalter | Zeit zum Nachbeschaffen vor dem Termin des Oberherrn | – (nicht umgesetzt) |
| Botenlaufzeit Anweisung, Reisezeit Gesandter | 0 Spieltage | Platzhalter | bis zum Reisesystem | – (nicht umgesetzt) |
| Botenlaufzeit mit Reisesystem | Entfernung / 40 km in Spieltagen, aufgerundet, mindestens 1 | Vorschlag (`pflichten-mahnwesen.md`) | Tagesstrecke eines Reiters | – (nicht umgesetzt) |
| Folgefrist Afterlehen (Bitte um Belehnung beim Oberherrn) | 407 Spieltage | entschieden 30.12.2026, Frage 31 (`pflichten-mahnwesen.md` 3.3.10) | sechs Wochen und ein Jahr (42 + 365) | – (nicht umgesetzt) |
| Rücklage / Wintervorrat (`vorrat_schonen`) | 120 Pfennig / Köpfe × 11 Scheffel | Platzhalter | Verbrauch Martini bis Michaelis | – (nicht umgesetzt) |
| Kaufpreisfaktor Anteile | 15 Jahreserträge | Vorschlag (`erbfolge-ki-anforderungen.md`) | Rentenkauf-Größenordnung, prüfen | – (nicht umgesetzt) |
| Kleinster Anteil je Titel | 1/64 der ganzen Sache | entschieden 30.12.2026, Frage 50 (`erbfolge-ki-anforderungen.md`, Abschnitt 9) | höchstens 64 Titel je Recht; 1/6 bleibt zweimal durch drei teilbar | – (nicht umgesetzt) |
| Leistungsfrist Abfindung bei ungeteiltem Erbe | 365 Spieltage | Regel entschieden 30.12.2026, Zahl Platzhalter (`erbfolge-ki-anforderungen.md`, Abschnitt 9) | ein Jahresertrag Zeit zum Ansparen | – (nicht umgesetzt) |
| Zins Erbleihe | 60 Pfennig je Hufe und Jahr | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | gleich dem Zins des Startbauern mit 30 Morgen | – (nicht umgesetzt) |
| Zins Zeitleihe | 12 Scheffel je Hufe und Jahr | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | 72 Pfennig zum Ablösepreis, etwas mehr als Erbleihe | – (nicht umgesetzt) |
| Laufzeit Zeitleihe / Kündigungsfrist bei neuem Grundherrn | 12 / 2 Spieljahre | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | kürzeste belegte Dauer / Vorbild 1241 | – (nicht umgesetzt) |
| Fuhren Erbleihe | 6 Arbeitstage je Hufe und Jahr | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | Ersatzgeld 12 Pfennig, unter dem Zins | – (nicht umgesetzt) |
| Besthaupt vom Hof (an den Grundherrn) | 80 Pfennig, Leistungsfrist 30 Spieltage | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | halbe Mark, solange Vieh nicht einzeln geführt wird | – (nicht umgesetzt) |
| Generationswechsel im Pool (für Besthaupt) | 25 Spieljahre | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | verteilt das Besthaupt gleichmäßig | – (nicht umgesetzt) |
| Leibzins / Heiratsabgabe / Todfall (an den Leibherrn) | 6 Pfennig je Jahr / 24 / 40 Pfennig | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | zusammen kleiner als der Hofzins | – (nicht umgesetzt) |
| Loskaufsumme `eigenmann` / je Kind | 240 / 60 Pfennig | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | etwa die Einnahmen einer Generation (268 Pfennig) | – (nicht umgesetzt) |
| Loskaufsumme `ministerial` / je Kind | 4.800 / 1.200 Pfennig | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | zehn Jahre Ersatzgeld Burghut | – (nicht umgesetzt) |
| Umwandlung Dienstgut in freies Lehen | 5 Jahreserträge | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | ein Drittel des Kaufpreisfaktors | – (nicht umgesetzt) |
| Angebot bei Verdienst oder Herrenfall | 500 Promille der Loskaufsumme | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | Gelegenheit soll sich lohnen | – (nicht umgesetzt) |
| Freilassung zum Seelenheil | höchstens 3 Personen | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | Geschenk, aber kein ganzer Hausstand | – (nicht umgesetzt) |
| Basischance Freilassung / Abschlag bei Amt oder Burglehen | 300 / 200 Promille | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | schwer wie ein Vergleich nach Urteil | – (nicht umgesetzt) |
| Gültigkeit Angebot Freilassung / Sperre nach Bitte | 90 / 365 Spieltage | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | Zeit zum Geldsammeln / kein Dauerbitten | – (nicht umgesetzt) |
| Gunstschwelle Freilassung bei Verdienst / Herrenfall / Heirat | 600 / 200 / 0 Gunstpunkte | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | über der Grenze durch Pflichttreue (300) / freundlich / nicht verstimmt | – (nicht umgesetzt) |
| Gunst nach Freilassung umsonst / Loskauf | +200 / +50 Gunstpunkte | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | Geschenk bindet stärker als Kauf | – (nicht umgesetzt) |
| Ansehen Kirche bei Freilassung zum Seelenheil | +20 Ansehenspunkte | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | Skala folgt mit Ansehen | – (nicht umgesetzt) |
| Vertragsschwelle Herrenvertrag | −200 Gunstpunkte | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | nur verfeindete Herren verweigern | – (nicht umgesetzt) |
| Ausgleich beim Tausch eines Ehepartners | 240 Pfennig | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | gleich der Loskaufsumme `eigenmann` | – (nicht umgesetzt) |
| Ehe ohne Zustimmung des Herrn | 48 Pfennig Buße, −50 Gunstpunkte | Regel entschieden 30.12.2026, Zahl Platzhalter (`leihe-rechtsstand.md`) | doppelte Heiratsabgabe | – (nicht umgesetzt) |
| Startgunst des Herrn, Eigenmann / freier Bauer | +100 / 0 Gunstpunkte | Regel entschieden 31.12.2026 (Frage 41), Zahl Platzhalter (`leihe-rechtsstand.md`, Abschnitt 10) | gleicht die Mehrlast des Eigenmanns aus | – (nicht umgesetzt) |
| Gunst für Aufnahme oder Ergebung / freien Dienst (Stufe 3) | 200 / 400 Gunstpunkte | Regel entschieden 31.12.2026 (Frage 41), Zahl Platzhalter (`leihe-rechtsstand.md`, Abschnitt 10) | durch Zinszahlen allein erst nach 20 (Eigenmann) oder 40 Jahren (freier Bauer), 400 gar nicht | – (nicht umgesetzt) |
| Ausrüstung für freien Dienst (Stufe 3) | 480 Pfennig | Regel entschieden 31.12.2026 (Frage 41), Zahl Platzhalter (`leihe-rechtsstand.md`, Abschnitt 10) | zwei Pfund für Pferd und Waffen, acht Jahre Hofzins | – (nicht umgesetzt) |
| Ebenbürtige Ehen für Stufe 8 und 9 | 2 von 3 Generationen der Stammfolge | Regel entschieden 31.12.2026 (Frage 57), Zahl Platzhalter (`leihe-rechtsstand.md`, Abschnitt 10.7) | eine gute Heirat ist Glück, zwei sind Anerkennung | – (nicht umgesetzt) |
| Berufungsfrist | 42 Spieltage | Vorschlag (`chronik.md`, Abschnitt 4 „Berufung“) | sechs Wochen, Reise zum Lehnsherrn | – (nicht umgesetzt) |
| Aufbewahrung Meldungsliste | 365 Spieltage | Vorschlag (`chronik.md`) | ein Spieljahr = 12 Minuten Echtzeit, ein Zins- und Erntezyklus | – (Frontend, nicht umgesetzt) |
| Höchstzahl Meldungsliste | 500 Meldungen | Vorschlag (`chronik.md`) | Schutz gegen Meldungsfluten | – (Frontend, nicht umgesetzt) |
| Sichtbarkeit in der Meldungsleiste | höchstens 30 Spieltage | Vorschlag (`chronik.md`) | Leiste bleibt kurz, Liste behält alles | – (Frontend, nicht umgesetzt) |
| Rückblick nach dem Laden | Chronik-Einträge der letzten 365 Spieltage | Vorschlag (`chronik.md`) | gleiche Spanne wie die Meldungsliste | – (Frontend, nicht umgesetzt) |
| Endchronik, Ereignisse im Zeitstrahl | höchstens 40 | Vorschlag (`chronik.md`) | lesbar auf einer Doppelseite, etwa 8 je Generation | – (nicht umgesetzt) |
| Endchronik, Zusatzereignisse je Amtszeit eines Oberhaupts | höchstens 6 | Vorschlag (`chronik.md`) | jede Generation bleibt vertreten | – (nicht umgesetzt) |
| Verweise je Chronik-Eintrag | höchstens 6 | Vorschlag (`chronik.md`) | größter Bedarf im Katalog (Missernte: Region und 5 Orte) | – (nicht umgesetzt) |
| Werte je Chronik-Eintrag | höchstens 4 | Vorschlag (`chronik.md`) | größter Bedarf im Katalog (Rechtsübergang mit Bruch, Seuche) | – (nicht umgesetzt) |
| Missernte, Schwelle für Regionseintrag | 300 Promille der Orte der Region | Vorschlag (`chronik.md`) | einzelne Missernten sind Alltag, regionale prägen ein Jahr | – (nicht umgesetzt) |
| Chronik, erwarteter Umfang | ≈ 2.000 Einträge in 150 Spieljahren | Schätzung (`chronik.md`, Abschnitt 6) | Abgleich mit Größenbudget ADR 0006 | – |
| Chronik, Warngrenze im Test | 20.000 Einträge | Vorschlag (`chronik.md`) | darüber stimmt eine Eintragsregel nicht | – (Test, nicht umgesetzt) |
| Anhalten bei wichtigen Ereignissen | Vorgabe an | Vorschlag (`chronik.md`) | Echtzeit: Wichtiges darf nicht unbemerkt vorbeiziehen | – (Frontend, nicht umgesetzt) |
| Anhalten im Familienbuch | Vorgabe an | Vorschlag (`chronik.md`) | Lesen soll keine Spielzeit kosten | – (Frontend, nicht umgesetzt) |

## Geld: eine Rechnungsmark für das ganze Spiel

Entscheidung des Menschen zu Frage 6 (13.12.2026): **Eine Umrechnung für das ganze Spiel**, nicht je Region oder Münzstätte,
damit der Spieler nicht rechnen muss. Rechen- und Speichereinheit im Kern ist der Pfennig (ganzzahlig, `long`). Historisch
schwankte die Mark je Gegend und Zeit (Kölner, Trierer, Wetterauer Mark); das Spiel bildet das bewusst nicht ab
(authentisch, nicht dokumentarisch). Münzverruf (GDD) entwertet Bargeld, ändert aber diese Umrechnung nicht.

| Einheit | in Pfennig | Stand | Begründung | Code |
|---|---|---|---|---|
| Heller | ½ (2 Heller = 1 Pfennig) | vorläufiger Designwert aus T12 | Heller als halber Pfennig; beim Umrechnen aus Daten wird abgerundet | `StartWerte.HellerJePfennig` |
| Schilling | 12 | vorläufiger Designwert aus T12 | Rechnungseinheit 12 Pfennig | `StartWerte.PfennigJeSchilling` |
| Pfund | 240 (20 Schilling) | vorläufiger Designwert aus T12 | Rechnungseinheit 20 Schilling | `StartWerte.PfennigJePfund` |
| Mark Silber | 160 (13 ⅓ Schilling) | vorläufiger Designwert aus T12, für das ganze Spiel einheitlich | Größenordnung einer Rechnungsmark; regional verschieden, hier bewusst eine | `StartWerte.PfennigJeMarkSilber` |
| Groschen, Gulden | – | offen | kommen um 1300 bzw. ab 1350 (GDD); Werte erst mit den späteren Startzeitpunkten | – |

Vorläufig heißt: Die Zahlen stammen aus der Umsetzung von T12 und sind vom `historiker` noch nicht als Größenordnung
bestätigt. Ändert sich ein Wert, ändern sich alle Startzustände mit Geldangaben in Mark und Pfund (neue Referenzprüfsummen).
Anzeige: Das Spiel zeigt Beträge in Pfennig, ab einem Pfund zusätzlich in Pfund, Schilling und Pfennig (z. B.
„1 Pfund 3 Schilling 4 Pfennig (280 Pfennig)“); Mark nur dort, wo Quellen- oder Vertragstexte sie nennen.
