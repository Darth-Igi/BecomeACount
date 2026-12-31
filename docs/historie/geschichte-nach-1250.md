# Historischer Verlauf nach 1250: Grundlage für das Kompendium (offene Fragen 10 und 15)

Stand: 15.12.2026, Agent `historiker`.

**Entscheidung des Menschen (15.12.2026):** Der Münzenberger Erbfall 1255 und die Anteilskäufe Falkensteins sind keine
Ereignisse in den Daten. Der Erbfall ergibt sich aus der Erbfolge, wenn Ulrich II. ohne Sohn stirbt; die Käufe sind
Handlungen der KI. Historische Todesjahre nach dem Startjahr sind nicht bindend, sollen aber im Kompendium
richtiggestellt werden („wie es wirklich war“). Das Datenformat dafür legt der `sim-architekt` fest. Diese Datei
sammelt den Inhalt.

Kürzel der Quellen wie in `wetterau-1250.md` und `stand-der-haeuser.md` (AUB, NDB-M, RHB-F, RHB-H, RHB-E, RHB-I).
**Unsicher** = nur Wikipedia oder widersprüchlich; vor Veröffentlichung prüfen.

## Prüfung: Setzen Daten oder Notizen den Verlauf voraus?

| Stelle | Befund | Maßnahme |
|---|---|---|
| `data/regionen/wetterau/personen.json` | Todesjahre nach 1250 nur in `anmerkung`, `gestorben` nicht gesetzt | passt, keine Änderung |
| `data/regionen/wetterau/region.json`, `beschreibung` | „sein Tod 1255 löst die Münzenberger Erbteilung aus“ klang wie ein festes Ereignis | umformuliert: Erbfall als Folge der Erbfolge, 1255 als historische Angabe |
| `data/regionen/wetterau/haeuser.json` (Falkenstein, Hanau), `orte.json` (Münzenberg, Gambach, Ober-Hörgern, Trais) | `beschreibung` enthält Zukunftswissen (Käufe bis 1285/86, Palas um 1260, Teilung 1271, Pfarrei 1364, Lösung Münzenbergs von Trais 1376) | nicht geändert, weil keine Mechanik daran hängt. **Empfehlung:** Sobald das Kompendium-Format steht, diese Sätze dorthin verschieben und `beschreibung` auf den Stand 1250 kürzen |
| `docs/historie/heimatort.md`, Übertragungsvorlage `ereignisse_historisch` | Erbfall und Käufe 1256/1272/1286 als Ereignisse, Jahre veraltet (K3) | als überholt markiert |
| `docs/historie/wetterau-1250.md`, „Nicht angelegt, aber für den Erbfall 1255 nötig“ | Die Schwestern Ulrichs II. und ihre Ehemänner fehlen in den Daten | **Bleibt wichtig:** Da der Erbfall aus der Erbfolge entsteht, braucht die Simulation die übrigen Erbinnen (mit `vater` Ulrich I.) und ihre Häuser, sonst erben nur Hanau und Falkenstein. Anlage wartet auf Frage 18 (Ausdehnung) und das Format für Häuser außerhalb der Region |

## Münzenberger Erbfall

| Angabe | Wert | Quelle |
|---|---|---|
| Tod Ulrichs II. von Münzenberg | 1255, ohne männliche Erben | NDB-M; RHB-F S. 415 |
| Erbberechtigte | sechs Schwestern; eine siebte, Lucardis, Äbtissin von Patershausen | RHB-F S. 415 („sieben Erbtöchter“ bei RHB-H S. 550) |
| Ehemänner der Erbinnen | Philipp I. von Falkenstein, Reinhard I. von Hanau, Engelhard von Weinsberg, Konrad von Weinsberg, Heinrich von Pappenheim, Konrad von Schöneberg | RHB-F S. 415 |
| Namen der Erbinnen | Isengard (Falkenstein), Adelheid (Hanau) belegt; Mechtild (Engelhard von Weinsberg), Irmengard (Konrad von Weinsberg), Agnes (Schöneberg), Hedwig (Pappenheim) **unsicher** | RHB-F S. 415; RHB-H S. 550; übrige nach Wikipedia „Münzenberger Erbschaft“ (Demandt 1972, Löwenstein 2014) |
| Gemeinsam verwaltete Herrschaften | Münzenberg, Assenheim, Dreieichenhain, mit Landgericht Assenheim, Wildbann Dreieich und Burg Hain | RHB-F S. 415 |
| Real geteilt | u. a. Burg und Ort Babenhausen 1255 ungeteilt an Hanau | RHB-H (Babenhausen) S. 553 |
| Miterben handeln gemeinsam | 1258 Philipp von Falkenstein „und alle Miterben in Münzenberg“ schlichten in Eberstadt; 25.1.1259 Engelhard und Konrad von Weinsberg als Miterben | AUB S. 52 f.; Nr. 80, S. 53 f. |
| Rechtsform | Burg Münzenberg 1255 wohl Eigen (Wikipedia: Allod); 1294 gelten Burg und Altstadt als Eigen, Neustadt und zugehörige Dörfer als Lehen | Reimer I 747, nach Küther 1959, S. 38 zitiert, nicht eingesehen; mit Löffler 1994 prüfen |

## Anteilskäufe Falkensteins

| Kauf | Jahr nach Rabeler | Jahr nach Wikipedia | Quelle |
|---|---|---|---|
| beide Weinsberger Sechstel | 1270 | 1256 | RHB-F S. 415; AUB Nr. 80 (Weinsberger 1259 noch Miterben) stützt Rabeler |
| Schöneberger Sechstel | 1282 | 1272 | RHB-F S. 415 |
| Pappenheimer Sechstel | 1285/86 | 1286 | RHB-F S. 415 |
| Ergebnis | Falkenstein 5/6, Hanau 1/6 | gleich | RHB-F S. 415 |

Käufer waren nach Rabeler die Söhne Philipps I. (Philipp II. und Werner I.), nicht Philipp I. selbst. Korrektur K3.

## Lebensdaten nach 1250 (historisch, nicht bindend)

| Person (Daten-Id) | Angabe nach 1250 | Quelle |
|---|---|---|
| Ulrich II. von Münzenberg (`person-ulrich-2-muenzenberg`) | gest. 1255 ohne Sohn | NDB-M |
| Philipp I. von Falkenstein (`person-philipp-1-falkenstein`) | 1257 Reichskämmerer (Vergabe durch Richard von Cornwall); 1259 *imperialis aule camerarius*; 1266 erste Teilung; 8.3.1270 Verkauf in Eberstadt mit Zustimmung der Söhne; gest. 1270/72 | RHB-F S. 413; AUB Nr. 81, S. 54; Nr. 125, S. 79 |
| Isengard von Münzenberg (`person-isengard-muenzenberg`) | Todesjahr nicht ermittelt | – |
| Philipp II. von Falkenstein (`person-philipp-2-falkenstein`) | 1271 Teilung mit dem Bruder, Linie Butzbach (Münzenberg); gest. 1293 | RHB-F S. 413, 415 |
| Werner I. von Falkenstein (`person-werner-1-falkenstein`) | 1271 Linie Lich; begründet die Burg Lich als neuen Mittelpunkt; gest. 1298/1300 | RHB-F S. 413, 417 |
| Reinhard I. von Hanau (`person-reinhard-1-hanau`) | 1269 Mainzer Truchsessenamt; 1275 Landvogt in der Wetterau; gest. 1281 **unsicher** | RHB-H S. 550; Todesjahr nur Wikipedia |
| Adelheid von Münzenberg (`person-adelheid-muenzenberg`) | 1273 durch König Rudolf aus dem Ministerialenstand entlassen; 1283 Bestätigung mit Einbeziehung des Sohnes Ulrich | RHB-H S. 550 |
| Konrad, Vogt von Trais (`person-konrad-trais`) | 1258 zuletzt als Vogt bezeugt; am 25.1.1259 ist Werner von Bellersheim Vogt; gest. vor 13.12.1272. 1287 und 1295 wieder ein Konrad, Vogt von Trais (Nachfahre oder Verwandter) | AUB Nr. 78, 80; S. 143; Küther 1959, S. 46 f. |
| Elisabeth von Trais (`person-elisabeth-trais`) | 13.12.1272 Schenkung in Ober-Hörgern an Arnsburg, Genuss auf Lebenszeit vorbehalten | AUB S. 212 |
| Wernher von Trais (`person-wernher-trais`) | 1272 Ritter; 1292 mit Frau Elisabeth Verkauf in Langgöns; 18.12.1293 Richter des Gerichts zu Kaichen; gest. vor 9.4.1312 | AUB S. 212; Nr. 246; S. 217; Küther 1959, S. 47 |
| Eberwin Cranich von Kransberg (`person-eberwin-cranich`) | vor 1258 Verkauf von Gütern in Eberstadt an Arnsburg | AUB S. 52 f. |

## Weitere Ereignisse der Region bis 1400 (Auswahl)

| Jahr | Ereignis | Quelle |
|---|---|---|
| 1257 | Richard von Cornwall vergibt das Reichskämmereramt an Philipp I. von Falkenstein; danach erblich in der Butzbacher Linie bis 1407 | RHB-F S. 413 |
| 1258 | Teilung des Isenburger Besitzes zwischen Gerlach (Limburg) und Heinrich II. (Grenzau) | RHB-I S. 707 (nach `wetterau-1250.md`) |
| um 1260 | Falkensteiner Palas auf Burg Münzenberg; die Söhne Philipps I. bevorzugen Münzenberg als Sitz seit den 1270er Jahren | RHB-F S. 417; Datierung „um 1260“ nach Schlösser und Gärten Hessen (`heimatort.md` Q2) |
| 1259–1284 | Werner von Eppstein Erzbischof von Mainz | RHB-E S. 378 |
| 1280 | Eppstein erwirbt ein Viertel des Cleeberger Erbes mit Anteilen an den Burgen Cleeberg und Obermörlen | RHB-E S. 379 |
| 1289–1305 | Gerhard (II.) von Eppstein Erzbischof von Mainz | RHB-E S. 378 |
| 1308–1320 | Butzbach geht von Hanau an Falkenstein; Stadtrecht 1321 | RHB-F (Butzbach) S. 418 |
| 1323 | Trais eigene Pfarrei mit Filialen Eberstadt und Münzenberg; Hanau gibt Dorf, Zehnt und Kirche an Arnsburg, behält aber Gerichtsbarkeit und Herbergsrecht; 30.8. Inkorporation der Kirche | LAGIS Trais (`wetterau-1250.md`); Küther 1959, S. 42, 44 |
| 1345 | Die Vogtei Trais ist erblich: Konrad Vogt weist seiner Frau darin ihr Wittum an | Küther 1959, S. 48 |
| 1360/61 | Eberstadt wird eigene Pfarrei (Entfernung, Hochwasser der Wetter) | Küther 1959, S. 35; LAGIS Eberstadt (1361) |
| 1364–1366 | Reichskrieg gegen Philipp VI. von Falkenstein als Landfriedensbrecher (Ulrich III. von Hanau Landvogt, Wetterauer Städte unter Frankfurt) | RHB-F S. 415 f. |
| 1374 | Reifenberger Fehde, Erstürmung Königsteins, Lösegeld 10.500 Gulden | RHB-F S. 416 |
| 1376 | Münzenberg eigene Pfarrei, Lösung von Trais; Zeitpunkt **strittig** (Küther: um 1200, zweite Etappe im 14. Jh.; Send bis zur Reformation bei Trais) | LAGIS Münzenberg; Küther 1959, S. 34, 39 f. |
| bis 1380 | Kloster Arnsburg Grablege der Herren von Hanau | RHB-H S. 551 |
| 1397 | König Wenzel erhebt Philipp VII. von Falkenstein in den Grafenstand; Ende der Ministerialität | RHB-F S. 413 |
| 1418 | Falkenstein erlischt im Mannesstamm (Erzbischof Werner von Trier) | RHB-F S. 414, 416 |

## Noch zu prüfen

1. Löffler 1994, Bd. 2 (Regesten): Kaufjahre, Teilungen 1266/1271, Todesjahre der Falkensteiner.
2. Regesta Imperii V für die Vergabe des Kämmereramts 1257 und die Freilassung 1273/1283.
3. Todesjahr Reinhards I. von Hanau (1281) gegen Löwenstein 2014 bzw. Reimer, *Hanauer Urkundenbuch*.
