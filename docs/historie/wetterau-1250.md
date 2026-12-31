# Wetterau 1250: Quellenauswertung für die Inhaltsdaten (T03/T09)

Stand: 13.12.2026, Agent `historiker`. Grundlage für `data/regionen/wetterau/` und `data/allgemein/haeuser.json`.
Heimatort ist **Trais** (Entscheidung des Menschen, offene Frage 9). Vorarbeit: `heimatort.md`.

## Ausgewertete Quellen

| Kürzel | Quelle | Zugang | Stufe |
|---|---|---|---|
| AUB | Ludwig Baur (Hg.): *Urkundenbuch des Klosters Arnsburg in der Wetterau*, Darmstadt 1849–1851. MDZ-Digitalisat bsb11697662, https://mdz-nbn-resolving.de/details:bsb11697662 | Volltextsuche und OCR über die IIIF-Schnittstelle des MDZ (die lokalen PDFs in `quellen-lokal/` sind mit über 100 MB für das Lesewerkzeug zu groß; eine Shell für `pdftotext` stand in dieser Sitzung nicht zur Verfügung) | 1 |
| RHB-F | Sven Rabeler: Falkenstein (A, B). In: *Höfe und Residenzen im spätmittelalterlichen Reich. Grafen und Herren* (Residenzenforschung 15.IV), Ostfildern 2012, S. 412–418 | PDF der AdW Göttingen | 2 |
| RHB-H | Uta Löwenstein: Hanau (A). Ebd., S. 550–552 | PDF der AdW Göttingen | 2 |
| RHB-I | Isenburg (A). Ebd., S. 704–707 | PDF der AdW Göttingen | 2 |
| NDB | Dieter Rübsamen: Münzenberg, Herren von. NDB 18 (1997), S. 551 f. | online | 2 |
| LAGIS | Historisches Ortslexikon Hessen, Trais (Ortskennziffer 440015040) | Textkopie des Menschen in `quellen-lokal/lagis-trais.txt` | 2 |
| Azzola | Friedrich Karl Azzola: Die frühe, hochmittelalterliche Kreuzplatte in der Sakristei der Kirche von Trais-Münzenberg. *Wetterauer Geschichtsblätter* 41 (1992), S. 57–67 | Sonderdruck als Scan in `quellen-lokal/`, ausgewertet in `trais-kreuzplatte.md` (Nachtrag 19.12.2026) | 2 |

`quellen-lokal/lagis-gambach.txt` enthält nur die Adresse (ID 12080), keinen Text. Gambach ist daher noch nicht über LAGIS geprüft.

**Seitenzählung AUB:** Im MDZ-Digitalisat gilt Druckseite = Scanseite − 10 (geprüft an S. 2, 39, 52, 54, 79, 103, 143, 212, 217).
Ab etwa S. 210 folgt ein Regestenteil mit eigener Nummernfolge; dort wird nach Seite und Datum zitiert.
Die OCR ist fehlerhaft (z. B. „Dreise“ für „Treise“, falsche Urkundennummern); alle Lesungen unten vor einer
Veröffentlichung am Scan prüfen.

## Funde im Arnsburger Urkundenbuch

Nur Fakten mit Fundstelle, keine Textwiedergabe.

| Datum | Fundstelle (Druckseite) | Inhalt | Verwendung |
|---|---|---|---|
| 1174 | Nr. 1, S. 1 | Konrad/Kuno von Münzenberg und Frau Liukardis überlassen mit Zustimmung des Sohnes den Ort Aldinburg (Altenburg) den Brüdern | ort-arnsburg, haus-arnsburg |
| 1198 | Nr. 2, S. 1 f. | Abt Heinrich von Fulda beurkundet einen Tausch Arnsburgs mit Kuno d. Ä. von Münzenberg (drei Hufen in Gulle); Zeuge **Wernher von Trais mit seinen Söhnen**, daneben Siegfried von Muschenheim | haus-trais (ältester Beleg), Fuldaer Präsenz |
| 6.4.1250 | Nr. 56, S. 39 f. | Die Brüder von Klingenberg verkaufen Güter an Arnsburg (85 Mark Kölner Pfennige); **Konrad, Vogt von Trais**, ist einer der Bürgen; Zeugen u. a. Burggraf Erwin von Friedberg und Friedberger Schöffen; Einlager in Friedberg | recht-vogtei-trais, person-konrad-trais |
| April 1250 | Nr. 57, S. 40 | **Ulrich von Münzenberg** bestätigt eine Schenkung des Wigand Faber, **Schöffe in Münzenberg** | person-ulrich-2-muenzenberg, Stadt Münzenberg |
| 1258 | Nr. 78, S. 52 f. | **Philipp von Falkenstein und alle Miterben in Münzenberg** schlichten in ihrem Hof zu **Eberstadt** (berichtigt 31.12.2026, vorher „zu Münzenberg“) einen Streit Arnsburgs mit den Leuten von Eberstadt (Weizenabgabe statt Diensten); vermittelt durch die Burgmannen (castrenses) Werner von Colnhausen und Werner von Birklar; Zeuge **Konrad, Vogt von Trais** (OCR „Dreise“) | Gemeinherrschaft nach 1255; Burgmannen; person-konrad-trais |
| 25.1.1259 | Nr. 80, S. 53 f. | Engelhard und Konrad von Weinsberg, **Miterben in Münzenberg**, verkaufen Land bei Holzheim an Arnsburg; Zeuge u. a. **Werner von Bellersheim, Vogt von Trais** (berichtigt 31.12.2026, vorher irrtümlich Konrad) | Vogtei wechselt den Inhaber; Weinsberger 1259 noch Miterben (siehe K3) |
| Jan. 1259 | Nr. 81, S. 54 | **Philipp von Falkenstein, imperialis aule camerarius**, und alle Miterben in Münzenberg: Verkauf eines Hofes in Eberstadt an Arnsburg | Kämmereramt 1259 |
| 8.3.1270 | Nr. 125, S. 79 | Philipp d. Ä. von Falkenstein verkauft mit Zustimmung seiner Kinder Philipp und Wernher das Drittel am Hof Eberstadt an Arnsburg | Söhne Philipp II., Werner I. |
| 18.8.1270 | Nr. 126, S. 79 | Abt Bertho und Konvent von Fulda billigen den Verkauf; Eberstadt war Fuldaer Lehen | Fulda als Lehnsherr im Münzenberger Raum |
| Juli 1277 | S. 103 | Reinhard von Hanau als **nobilis vir**; Reitersiegel mit Löwenschild | Hanau edelfrei (K1) |
| 1287 | S. 143 | Zeuge **Konrad, Vogt von Trais**, neben Werner von Muschenheim und Schöffen von Münzenberg | Vogtei wieder bei der Familie (1259 war sie es nicht) |
| 25.4.1291 | S. 162 f. | **Arnold, Schultheiß in Gambach**, urkundet über seinen Hof in Gambach; Zeuge Winrich, Vizepleban in Gambach; ausgestellt in Gambach | Gericht und Pfarrei Gambach |
| 13.12.1272 | S. 212 (Regest) | Philipp und Wernher von Falkenstein beurkunden: **Elisabeth, Tochter des Vogts von Trais**, schenkt mit Zustimmung ihres Bruders, des **Ritters Wernher**, ihre Güter in Ober-Hörgern an Arnsburg; ihr Sohn Konrad ist Mönch dort; ihr Schwager ist Gerhard von Huftersheim | person-elisabeth-trais, person-wernher-trais |
| 18.12.1293 | Nr. 124, S. 217 (Regest) | **Werner, Ritter von Trais, Richter des Gerichts zu Kaichen**, entscheidet einen Güterstreit zu Heldenbergen | Aufstieg der Familie in Gerichtsämter |
| 1268 | Nr. 120, S. 77 | Ludwig von Gambach als Zeuge in Marburg | nur Namensbeleg |

**Weitere Treffer für später:** Regesten S. 213–228 nennen Urkunden Ulrichs von Münzenberg 1231–1254 (u. a. 1237 Verpfändung
des Zehnten vom Hof Gulle und von Muschenheim an Arnsburg) und von Hanau 1282 (Anteil am Hardwald bei Birklar). Der Pfandfall
1237 ist ein belegtes Vorbild für Zehntverpfändung an ein Kloster.

## Ergebnisse zu den Häusern

**Münzenberg (NDB):** Reichsministerialen, grafengleiche Stellung; Ulrich I. erwähnt 1211–1239, Ulrich II. 1231–1255, letzter
Mann. Ehefrauen beider nicht ermittelt.

**Falkenstein (RHB-F, S. 412–417):**
- Philipp I. von Falkenstein ist Philipp IV. von Bolanden; er nennt sich spätestens 1233 nach der Burg Falkenstein **am Donnersberg** (Pfalz). Gestorben 1270/72.
- Er ist 1246–1253 als **Reichstruchsess** erwähnt. Reichskämmerer war 1246–1250 sein Verwandter Philipp V. von Bolanden (= Philipp I. von Hohenfels). **1257 vergab König Richard von Cornwall das Kämmereramt an Philipp I. von Falkenstein.** Das ist die im GDD erwähnte „Bestätigung durch Richard von Cornwall 1257“; genauer ist es eine Vergabe des Amtes. AUB Nr. 81 (1259) bestätigt den Titel.
- Erbteilung: Isengard war mit Philipp I. verheiratet; auf ihn entfiel zunächst ein Sechstel. **Seine Söhne kauften 1270 die beiden Weinsberger Anteile, 1282 den Schöneberger, 1285/86 den Pappenheimer.** Abweichung zu Wikipedia (1256, 1272, 1286), siehe K3.
- Söhne: Philipp II. (gest. 1293, Linie Butzbach), Werner I. (gest. 1298/1300, Linie Lich). Erste Teilung durch Philipp I. 1266, Teilung zwischen den Söhnen 1271.
- Rechtlich blieben die Falkensteiner bis zur Grafenerhebung 1397 unfreie Ministerialen, hatten aber Konnubium mit edelfreien und gräflichen Häusern.

**Hanau (RHB-H, S. 550):**
- Die Burg Hanau (Hagenowe) am unteren Kinzigufer stammt von den Herren von Buchen und fiel an die Herren von Dorfelden. Reinhard (I.) wählte den Namen bei einer 1234 mit seinem Bruder Heinrich vereinbarten, aber nicht vollzogenen Erbteilung.
- Reinhard I. heiratete **zwischen 1243 und 1245** Adelheid, eine von **sieben** Erbtöchtern der Münzenberger.
- König Rudolf entließ **1273 Adelheid aus dem Ministerialenstand und erklärte sie „gleich ihm“ für frei**. Reinhard war also frei (edelfrei); die Vorfahren hatten den Staufern gedient. Bestätigt K1.
- 1269 belehnt Erzbischof Werner von Mainz Reinhard I. mit dem (Mainzer) Truchsessenamt; 1275 ist er Landvogt in der Wetterau.

**Isenburg / Kleeberg (RHB-I, S. 707):** Heinrich I. von Isenburg-Grenzau erhielt über seine Frau Irmgard von Cleeberg Teile des
Erbes der Grafen von Mörle-Peilstein in der Wetterau. 1258 teilten Gerlach (Limburg) und Heinrich II. (Grenzau) den Isenburger
Besitz. Das erklärt die Angabe des Ortsvereins, Gambach sei 1258 bei der Teilung des Kleeberger Besitzes an Limburg gekommen.
Gambach als Kleeberger Gut ist aber nur beim Ortsverein (Stufe 3) belegt.

## Ergebnisse zu Trais aus LAGIS

- Koordinaten 50.465505 N, 8.788994 O; 155 m ü. NN; 14,5 km nordöstlich von Friedberg.
- Kirche im 10. Jahrhundert; Patrozinien Maria, Pankratius (1461).
- **1323 eigenständige Pfarrei mit den Filialen Eberstadt und Münzenberg.**
- Patronat: 10. Jh. Teile der Kirche im Besitz Fuldas; 1. Hälfte 14. Jh. fuldisches Lehen der Herren von Hanau; 1323 Schenkung an Arnsburg durch Hanau.
- Erzbistum Mainz, Archidiakonat Mariengreden (St. Maria ad Gradus), Dekanat Friedberg, Sendbezirk Trais-Münzenberg.
- Fläche 1854: 1803 Morgen, davon 1427 Acker, 187 Wiesen, 190 Wald (Grundlage der Hufenschätzung).
- Ehemals römischer Gutshof im Bereich der heutigen Autobahn.
- LAGIS nennt **keine** Ersterwähnung 790 und keine Mühle. Beides ist inzwischen über Küther 1959 (S. 21, 23) nach dem Codex Laureshamensis belegt.

## Entscheidungen beim Übertragen in `data/`

| Punkt | Festlegung | Grund |
|---|---|---|
| Trais: Lehen oder Allod | Grundherrschaft und Zehnt als Fuldaer Lehen Münzenbergs, Gericht und Mühlenbann als Eigen | Fuldaer Rechte an Kirche und Zehnt belegt; Dorf als Fuldaer Lehen ab 1273 belegt (Küther S. 41), für 1250 Rückschluss; Form von Gericht und Mühle entscheidet Küther nicht; alles `ergaenzt` |
| Vogtei Trais (geändert 31.12.2026) | Herren von Trais, **Amt** unter Münzenberg, vorher Lehen | Vogt Konrad 1250 als „advocatus noster“ belegt; Form erschlossen aus dem Wechsel 1259 (Küther S. 46) |
| Patronat Trais (geändert 31.12.2026) | Münzenberg als Fuldaer Lehen, vorher Fulda unmittelbar | Rückschluss aus dem Münzenberger Erbe (Küther S. 40–42), `ergaenzt` |
| Falkenstein | Haus der Wetterau ohne Stammsitz | Stammburg am Donnersberg liegt außerhalb; Schwerpunkt nach 1255 in der Wetterau |
| Hanau | ohne `dienstherr` | edelfrei nach RHB-H |
| Isenburg | Haus ohne Region und Personen | nur als Grundherr von Gambach nötig |
| Todesjahre nach 1250 | nur in `anmerkung` | Daten beschreiben das Stichjahr; Erbfall frei (offene Fragen 10, 15) |
| Reichstruchsess Philipp I. | nur in `anmerkung` | Hofamt ohne Orts- oder Regionsbezug in Format v1 nicht abbildbar (offene Frage 17) |

## Nachtrag 13.12.2026: LAGIS Gambach und Ober-Hörgern, Baur-OCR

Quellen: `quellen-lokal/lagis-gambach.txt`, `lagis-ober-hörgern.txt` (Textkopien des Menschen) und `baur-ocr.txt`.
Die OCR-Datei deckt Heft 1 (bis 1299) samt Regestenteil ab; spätere Teile (14. Jh., z. B. AUB 3 Nr. 286, 357) fehlen.

| Befund | Fundstelle | Umsetzung |
|---|---|---|
| Konrad von Trais Zeuge 1220 | AUB Nr. 9, S. 6 | Nachweis haus-trais |
| **Konrad, Pfarrer (plebanus) in Trais**, 6.6.1242 | AUB Nr. 32, S. 21 | neue Person `person-konrad-pfarrer-trais` |
| Ulrich „junior“ von Münzenberg urkundet 1.12.1247 und März 1248; Konrad Vogt von Trais in der Zeugengruppe der **milites**; Werner Schultheiß in Münzenberg | AUB S. 36 f.; Nr. 53, S. 37 | Stand `ritter` gestützt (seit 31.12.2026 `burgmann`, Küther S. 46, 55); Sterbejahr Ulrichs I. auf 1239–1249 erweitert |
| Gambach: Ersterwähnung 798 (CL III Nr. 2917 = 3762d), genaue Koordinate, 1266 Güter des G. von Limburg, Patronat 1289–1304 Limburg, Kirche 1289, Pfarrei 1364, Wüstungen Altstadt und Bockenheim | LAGIS Gambach | Ersterwähnung belegt; Limburg-Nachweise an den Rechten; **`pfarrei` für 1250 entfernt** |
| Ober-Hörgern: Ersterwähnung 1222; Gericht 1271 bei der Falkensteiner Teilung; **1250/60 halber Zehnt zu Hörgern Eppsteiner Lehen Eberwin Cranichs von Kransberg** | LAGIS Ober-Hörgern, nach Wagner, Eppsteinsche Lehensverzeichnisse S. 61 Nr. 72 | neuer Ort, Haus Eppstein, Person Eberwin Cranich, zwei Rechte |

**Ulrich I. von Münzenberg, Sterbejahr:** Die NDB nennt Erwähnungen bis 1239. Baur nennt 1247/48 den Aussteller „Vlricus junior“.
Das kann einen lebenden Vater anzeigen, ist aber als weitergeführte Unterscheidung ebenso möglich; 1250 heißt er nur „Vlricus“.
Entscheidung: Wert 1240 nach NDB, Spanne bis 1249. Für den Start 1250 ändert sich nichts. Klärung über Löffler oder die NDB-Vorlage.

**Gambach, Pfarrei:** Widerspruch zwischen Ortsverein/Wikipedia (Lösung von Trais um 1200) und LAGIS (Kirche 1289, Pfarrei 1364).
LAGIS Trais nennt 1323 nur Eberstadt und Münzenberg als Filialen. Für 1250 bleibt die Zugehörigkeit offen; prüfen über Kleinfeldt, Kirchenorganisation, S. 21.
Küther (S. 34) setzt die Trennung bis Ende des 13. Jh. an, ohne ein Jahr zu nennen.

## Nachtrag 15.12.2026: Antworten zu den Fragen 5, 10, 15 und 22

- Einstufung der Häuser und Rechtsstand: `stand-der-haeuser.md` (Korrektur K5).
- Historischer Verlauf nach 1250 für das Kompendium (Erbfall, Käufe, Todesjahre): `geschichte-nach-1250.md`.
- Vorbilder für das Familienbuch und Datierung nach dem Festkalender: `familienbuch-vorbilder.md`.
- Die Tabelle „Todesjahre nach 1250 nur in `anmerkung`“ oben gilt weiter (Entscheidung des Menschen zu Frage 15).

## Nachtrag 19.12.2026: Azzola 1992 (Kreuzplatte Trais)

Einzelheiten in `trais-kreuzplatte.md`.
- **Belegt:** In der Kirche von Trais lag in der 1. Hälfte des 12. Jh. (stilkritisch, am ehesten um 1125) eine Grabplatte mit schlichtem Kreuz. Sie ist heute die Mensa des Altars in der Sakristei. Die Kirche war also schon vor 1150 Begräbnisort eines Vornehmen.
- **Nur vermutet:** Die Herren von Hagen-Arnsburg könnten die Kirche als Fuldaer Lehen gehabt und dort ihre Grablege gehabt haben. Azzola nennt das selbst Spekulation, eine Verbindung sei nicht fassbar. Daraus folgt nichts für Patronat oder Lehnsform 1250. `recht-patronat-trais` bekam damals nur einen Hinweis in der `anmerkung`; geändert wurde es erst am 31.12.2026 nach Küther 1959.
- **Genealogie Hagen-Arnsburg:** Azzola folgt Küther: Kuno 1057, Gertrud ∞ Eberhard von Hagen, Konrad I., Konrad II. Seine Datierungen weichen von der NDB ab (Konrad II.: 1129 statt 1138). Außerdem nennt er Konrad I. einmal „Kuno I.“. In den Daten gilt die Zählung der NDB.
- **Seitenzahl Küther 1959:** S. 17–66, am Band geprüft (31.12.2026). Die Angabe der Wikipedia (S. 6–66) ist falsch. Zu Konrad II. 1129/1138 sagt der Aufsatz nichts.

## Nachtrag 31.12.2026: Küther 1959

Auswertung, Entscheidungen des Menschen und Stand der Umsetzung in `kuether-1959.md`.

## Nicht angelegt, aber für den Erbfall 1255 nötig

Die übrigen Münzenberger Erbinnen und ihre Ehemänner: Mechtild (Engelhard von Weinsberg), Irmengard (Konrad von Weinsberg),
Agnes (Konrad von Schöneberg), Hedwig (Heinrich von Pappenheim), dazu Lucardis (Äbtissin von Patershausen). RHB-F nennt sechs
erbberechtigte Schwestern und eine siebte als Äbtissin. Ob sie angelegt werden, hängt an offener Frage 10.

## Noch zu beschaffen bzw. zu prüfen

1. ~~**Küther 1959**~~: erledigt (31.12.2026), siehe `kuether-1959.md`. Hufen, Bauernstand und Mühlenbann bleiben offen.
2. **LAGIS Gambach** als Textkopie (Datei enthält nur die Adresse), dazu LAGIS Münzenberg und Ober-Hörgern.
3. **Löffler 1994**, Bd. 2 (Regesten): Ankaufsjahre der Anteile (K3), Falkensteiner Genealogie, Heirat Isengard.
4. Regesta Imperii V (Richard von Cornwall) für die Vergabe des Kämmereramts 1257.
5. Am Scan prüfen: AUB S. 52–54 (Vogt von Trais 1258 Konrad, 1259 Werner von Bellersheim), S. 143 (Urkundennummer 1287), S. 162 f. (Gambach 1291).
6. Codex Laureshamensis (Glöckner) für Trais 790 (Nr. 2983 = 3756c, nach Küther) und Gambach 798.
