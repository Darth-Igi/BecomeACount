# Spielkonzept: Echtzeit-Aufbau- und Politikspiel im Reich 1250–1400

**Spieltitel: BecomeACount**

> Markdown-Fassung des Konzeptdokuments (Stand 07.12.2026) für die Agenten. Das Original liegt als Claude-Doc vor:
> https://claude.ai/artifact/6gRrU5ZXDDwd1a9dfHqscR. Änderungen am Konzept zuerst dort, dann hier nachziehen.
> Ergänzt um die Technikentscheidung vom 08.12.2026: **Godot 4 mit C#, realistisches 3D, Simulationskern in C#** (siehe `docs/adr/`).

## Überblick

Der Spieler führt eine erfundene, aber typische Familia über rund fünf Generationen vom Bauern oder unfreien
Dienstmann bis in den Grafen- bzw. Herrenstand. Das Spiel ist ein Echtzeit-Aufbau- und Politikspiel für den PC,
angesiedelt im Heiligen Römischen Reich zwischen 1250 und etwa 1400. Es entsteht als Indie-Projekt mit einem
Team von 2 bis 10 Personen; Singleplayer steht im Vordergrund.

**Kernprinzipien**

- **Aufstieg über Rechte, nicht über Masse:** Einkommen und Rang entstehen aus erworbenen Rechten (Bann, Zehnt, Gericht, Vogtei), nicht aus Massenproduktion.
- **Anwesenheit zählt:** Wo das Oberhaupt ist, greift es direkt ein. Anderswo handeln Verwalter. Reisen kostet Lebenszeit.
- **Die Blutlinie ist das Spiel:** Kinder, Heiraten und eine geregelte Nachfolge entscheiden über Erfolg und Niederlage.
- **Mehrere Wege führen zum Ziel:** Dienst, Heirat, Kirche, Geld, Fehde und ein städtischer Zweig greifen ineinander.
- **Authentisch, nicht dokumentarisch:** Regeln, Typen und der Ausgangszustand sind historisch belegt. Ab Spielstart entwickelt sich die Region frei.

**Abgrenzung:** Das Spiel ist kein Age-of-Empires-Klon. Kampf ist ein ernstes, aber seltenes Mittel; die meiste Zeit gilt dem Aufbau, der Politik und der Familia.

## Spielerrolle, Sieg und Spielende

Der reguläre Sieg ist die Anerkennung der Familia als hochadlig im Grafen- bzw. Herrenstand. Das entspricht dem belegten Weg der Herren von Falkenstein, die 1397 in den Grafenstand erhoben wurden.

**Spielerrolle**

- Gespielt wird immer das **Oberhaupt** der Familia.
- Startrollen 1250: **unfreier Ministerialer** im Dienst eines Adligen oder **wohlhabender Bauer**. Der Bauer braucht naturgemäß eine Generation länger.

**Siegbedingung (Rechtebündel plus Anerkennung)**

- Die Familia trägt gräfliche Rechte zusammen: Burg, Hochgericht, Vogteien, Wildbann, Geleit, Pfandschaften oder Landvogtei.
- Zusätzlich braucht sie Anerkennung als ebenbürtig: königliche Grafenerhebung oder Erbamt sowie Konnubium mit Grafen- und Edelfreienhäusern.
- Jeder Weg liefert diese Bausteine auf andere Art. Die meisten Spieler mischen die Wege.

**Legendäres Ziel:** Nach dem Sieg kann optional um den Reichsfürstenstand weitergespielt werden. Ein Aufstieg aus der Ministerialität in den Fürstenstand ist zwischen 1250 und 1400 nicht belegt. Realistisch ist das Ziel daher vor allem bei späteren Starts mit höherem Einstieg.

**Niederlage:** Die Partie ist nur verloren, wenn die Blutlinie erlischt. Eine ungeregelte Nachfolge führt zur gesetzlichen Erbfolge, aber nicht automatisch zum Spielende.

**Spielende ohne Sieg:** Um 1400 bzw. nach einer Generation in der kurzen Kampagne endet die Partie mit einem Epilog. Er ordnet das Erreichte historisch ein, etwa: „Ihre Familia gehört zur landsässigen Ritterschaft, wie die meisten Ministerialengeschlechter.“ Weiterspielen ist optional möglich.

**Chronik:** Am Ende steht eine gemalte Chronik mit Zeitstrahl, besonderen Ereignissen und einem Stammbaum, dessen Äste zeigen, welche Linie in welchem Stand angekommen ist. Während des Spiels wächst sie als Familienbuch mit und gibt Überblick über Stammbaum, Nebenlinien und Erbansprüche.

## Zeit, Karten und Darstellung

Ein Spieljahr dauert 12 Minuten. Bei 150 Jahren ergibt das eine lange Kampagne von rund 30 Stunden; Pause und Zeitbeschleunigung verkürzen ruhige Phasen.

**Zeit**

- Das Jahr läuft in vier Jahreszeiten ab. Aussaat, Ernte und Zinstermine (etwa Martini, 11. November) gliedern es.
- Alle Karten laufen auf derselben Uhr.
- Im taktischen Schlachtmodus schaltet die Uhr auf echte Echtzeit um.
- Die 12 Minuten bleiben bewusst, damit Entscheidungen nicht zu viel Lebenszeit kosten.

**Kartentypen**

| Karte | Zweck | Darstellung |
|---|---|---|
| Detailkarte | Aufbau wie in Anno, je ausbaufähigem Besitzkomplex | realistisches 3D, eingeschränkte Kamera, keine Nahansichten |
| Regionalkarte | Politik, Reisen, Figuren und Aufgebote; Detailkarten sind markiert und per Klick erreichbar | gezeichnet wie eine illuminierte Landkarte |
| Ortsszenen | einzelne ferne Schauplätze: Hoftag, Gericht, Verhandlung, Markt | Buchmalerei-Stil |
| Reichsübersicht | Reisen zwischen Regionen und Ortsszenen, Überblick über Fernbesitz; am Rand Rom bzw. Avignon, Romzug, Pilgerziele | gezeichnet |
| Schlachtkarte (später) | taktische Feldschlachten, danach Burgsturm | realistisches 3D, gleiche Technik wie Detailkarte |

- Zwischen Karten wird gewechselt, es gibt keinen nahtlosen Zoom.
- Eine begehbare Regionalkarte gibt es nur dort, wo die Familia ausbaufähigen Besitz hat. Besitz außerhalb wird nur über Verwalter geführt und erscheint als Eintrag mit Erträgen, Pflichten und Ereignissen.
- Reisen zu fernen Zielen wie der Kurie dauern Monate. Von 1309 bis 1377 liegt die Kurie in Avignon statt in Rom.

**Anwesenheit:** Das Oberhaupt befindet sich immer an genau einem Ort. Dort greift es direkt ein, verhandelt persönlich und erzielt bessere Ergebnisse. Alternativ schickt es einen Boten oder Gesandten mit schlechteren Aussichten. Während es reist, läuft die Zeit zu Hause weiter.

**Darstellung:** Realistisches 3D und gezeichnete Ansichten brauchen eine verbindende Klammer aus Benutzeroberfläche, Farbpalette, Schrift und Rahmen. Porträts, Gerichtstage, Chronik und Menüs sind im Buchmalerei-Stil des 13. Jahrhunderts gehalten.

## Rechte, Pflichten, Stand und Ansehen

Das Beziehungssystem beruht auf dem Geben und Nehmen von Rechten und Pflichten: Der Spieler empfängt sie von oben und vergibt sie nach unten.

**Rechte und Besitz**

- Innerhalb des eigenen Besitzes baut man frei wie in Anno. Dörfer, Kloster, Burg und Markt anderer entwickeln sich durch die KI.
- Besitz wächst über Pacht, Kauf, Pfand, Lehen, Erbe, Heirat, Verträge, Rodung und Eroberung.
- Rechte steigern Einkommen und Stellung, etwa Mühlenbann, Zehnt, Marktrecht, Zoll und Geleit, Vogtei und Gerichtsbarkeit.

**Pflichten:** Typische Pflichten sind Abgaben an Zinsterminen, Frondienst, Kriegsdienst, Erscheinen bei Hof- und Gerichtstagen und Burghut. Jeder Herr und Vertragspartner hat ein Verhältnis (Gunst, Vertrauen) zur Familia. Unerfüllte Pflichten eskalieren stufenweise:

1. Mahnung
2. Buße
3. Klage vor Gericht
4. Lehnsentzug wegen Treubruch (Felonie)
5. Fehde

Pflichten lassen sich teils ablösen, etwa durch Geld statt Kriegsdienst oder einen Vertreter statt persönlichen Erscheinens. Wer Lehen von mehreren Herren hält, kann in widersprüchliche Pflichten geraten und muss sich entscheiden.

**Stand: feste Stufenleiter**

1. Höriger oder freier Bauer
2. Meier, Schultheiß, Dorfvogt
3. Dienstmann (Ministerialer): rechtlich unfrei, lehnsfähig, Heirat nur mit Erlaubnis des Herrn
4. Edelknecht oder Ritter: Schwertleite bis etwa 1350, danach Ritterschlag; der Edelknecht ist günstiger, kein Fehlschlag
5. Burgmann mit Burglehen bzw. Ganerbe
6. Amtmann, Vogt, Landvogt oder Pfandinhaber
7. Herr mit eigener Burg, Hochgericht, Vogteien, Wildbann, Geleit
8. Erbhofamt und Konnubium mit Grafenhäusern
9. Graf bzw. anerkannter Herrenstand (Sieg)

Jede Stufe hat konkrete Bedingungen. Das Spiel zeigt jederzeit, was für den nächsten Schritt fehlt.

**Ansehen nach Gruppen:** Ansehen wird getrennt geführt beim Adel, bei der Kirche, bei den Städten, beim König bzw. Landesherrn und bei den eigenen Leuten. Handlungen wirken unterschiedlich: Handel stärkt das Ansehen bei den Städten und schadet beim Adel, Stiftungen stärken es bei der Kirche. Ein Domherrensitz oder ein Platz im adligen Damenstift dient als sichtbarer Gradmesser der Ebenbürtigkeit.

**Gerichtsbarkeit**

- Niedergericht (Dorfgericht, Bußen) ist oft das erste Gerichtsrecht eines Aufsteigers. Hochgericht (Blutgericht) ist Kern der Grafenrechte.
- An festen Gerichtstagen kommen einzelne Fälle zur Entscheidung, etwa Diebstahl, Grenzstreit, Totschlag oder ein Streit mit dem Kloster.
- Das Urteil finden die **Schöffen**. Sie sind Figuren und die eigentliche Stellschraube: Wer sie mit loyalen Leuten besetzt, beherrscht das Gericht, aber das fällt auf.
- Sitzt das Oberhaupt selbst vor, kann es das Urteil lenken. Sonst entscheidet Vogt oder Schultheiß nach Leitlinie (streng, milde, zum Vorteil der Familia).
- Urteile wirken auf Ansehen, Beziehungen und Einkommen. Folgen reichen bis zur Berufung beim Lehnsherrn oder zur Fehde des Verurteilten. Der Spieler kann auch selbst verklagt werden.

**Glaube**

- **Stiftungen und Seelgerät** kosten Besitz und bringen Ansehen und Fürsprache. Ein **Hauskloster** als Grablege ist ein sichtbares Langzeitziel und Bauprojekt.
- **Bann und Interdikt** sind Druckmittel der Kirche, etwa im Streit um Zehnt oder Vogtei. Verträge wackeln, Leute wenden sich ab, Heiraten scheitern.
- **Frömmigkeit** ist ein Charakterzug mit Wirkung auf Handeln und Ansehen.

## Familia: Figuren, Nachfolge, Sterblichkeit

Die Familia ist die Blutlinie der Stammeltern. Ehepartner werden Teil der Blutlinie, Kinder aus früheren Ehen eines Partners nicht.

**Figurenmodell (gilt für alle Personen, mit denen der Spieler zu tun hat)**

- Grunddaten: Name, Alter, Geschlecht, Gesundheit, Stellung
- Wenige Fähigkeiten: Kriegsführung, Verwaltung, Verhandlung, Gelehrsamkeit
- Zwei bis drei Charakterzüge, etwa fromm, jähzornig, verschwenderisch, ehrgeizig
- Loyalität zum Oberhaupt
- **Erziehung** prägt die Fähigkeiten: Pagen- und Knappendienst am fremden Hof (Ausbildung und Bündnis, aber weniger Kontrolle), Klosterschule, Lehre bei einem Kaufmann

**Verwalter:** Verwalter sind Figuren: Familienmitglieder, Dienstmannen oder angeworbene Meier und Vögte. Der Spieler gibt Leitlinien vor, etwa „Einkünfte maximieren“ oder „Frieden halten“, aber keine Einzelbefehle. Risiken sind Unterschlagung, Eigenmächtigkeit und vor allem der Versuch, das Amt erblich zu machen. So erlebt der Spieler den eigenen Aufstiegsweg später von der anderen Seite.

**Nachfolge zu Lebzeiten regeln**

- Vorzeitige Ausstattung von Kindern, auch als Lehen aus dem eigenen Besitz
- Geistliche Laufbahn für nachgeborene Söhne, Kloster oder Damenstift für Töchter
- Ganerbschaft (gemeinsamer Besitz) oder später ein Hausvertrag zur Unteilbarkeit
- Das Oberhaupt kann selbst in den geistlichen Stand treten. Die Führung geht dann an einen Nachfolger aus der Blutlinie.

**Gesetzliche Erbfolge (ohne Regelung)**

- Standard ist die **Erbteilung** unter den erbberechtigten Söhnen. Primogenitur galt bis 1356 nicht und danach nur für Kurfürstentümer.
- Der Spieler führt eine Linie weiter. Die übrigen werden **KI-gesteuerte Nebenlinien**: Verbündete, Rivalen und Reserve-Erben.
- Lehen sind meist **Mannlehen** und fallen ohne Sohn an den Lehnsherrn zurück, außer er stimmt gegen Gunst oder Geld zu. Eigengut (Allod) können auch Töchter erben.

**Frauen als Oberhaupt**

- Erbtöchter und Witwen können die Familia selbst führen.
- Pflichten, die ihnen rechtlich verwehrt sind (Kriegsdienst, Gericht, Schlachtkommando), übernimmt ein **Lehnsträger bzw. Vormund**. Er gewinnt Einfluss, und seine Loyalität muss gepflegt werden.
- Eine Witwe kann wieder heiraten und ihren neuen Ehemann zum Oberhaupt machen. Gemeinsame Kinder führen die Blutlinie fort. Kinder aus erster Ehe können die Führung zurückfordern.
- Seltenes Ereignis: Ein unehelicher Sohn wird durch teure Legitimation (Papst oder König) erbfähig.

**Sterblichkeit**

- Standard ist historisch realistisch: Kindersterblichkeit (Schätzungen: ein Drittel bis die Hälfte), Tod im Kindbett, Seuchen, Unfälle, Kampf. Eine mildere Stufe ist einstellbar.
- Gesundheit lässt sich beeinflussen: Lebensführung, Vorräte in Hungerjahren, ein Medicus oder Bader, Vorsicht bei Reisen und Schlachten.
- Krankheiten kündigen sich meist an, damit die Nachfolge noch geregelt werden kann.

## Wege zum Ziel

Sechs Wege liefern die Bausteine der Siegbedingung jeweils auf eigene Art und mit eigenem Preis.

| Weg | Liefert | Preis bzw. Risiko |
|---|---|---|
| Dienst | Lehen, Hofamt, Burghut, Landvogtei, Gunst des Herrn | Pflichten, Abwesenheit von zu Hause, Abhängigkeit |
| Heirat und Erbe | Rechte, Allod, Ebenbürtigkeit, Bündnisse | Mitgift und Wittum, Gefahr, in einem mächtigeren Haus aufzugehen |
| Kirche | Fürsprache, Stiftslehen und Vogteien für Verwandte, Versorgung nachgeborener Kinder | keine Nachkommen aus dieser Linie; ein Bischofsstuhl ist persönlicher Rang, kein Sieg |
| Geld und Pfand | Pfandschaften auf Burg, Amt, Zoll oder Vogtei, Kauf von Anteilen | Münzverruf, Rückforderung (etwa Revindikation nach 1273), Ansehen beim Adel |
| Fehde und Eroberung | erzwungene Rechte und Sühneleistungen | Zerstörung der eigenen Wirtschaft, Landfriedensbündnisse gegen die Familia, Tod oder Gefangenschaft des Oberhaupts |
| Städtischer Zweig | Geld, Kredit, Handelsrechte über ein Familienmitglied als Bürger | keine Ebenbürtigkeit, „Krämertum“ schadet dem Ansehen beim Adel |

**Kirchliche Laufbahn:** Nachgeborene Söhne werden Domherren, Äbte oder Bischöfe, Töchter gehen in Kloster oder Damenstift. Ein Bischofsstuhl ist der stärkste Beschleuniger. Die Falkensteiner stellten mit Kuno II. und Werner hintereinander zwei Erzbischöfe von Trier.

**Städtischer Zweig:** Die Stadt läuft über Familienmitglieder, ohne eigene Aufbauebene. Ein Marktort auf der eigenen Detailkarte kann mit Marktrecht und später Stadtrecht selbst zur Stadt wachsen. Vollwertige Stadtmechaniken sind ein Add-on-Kandidat.

## Wirtschaft und Arbeitskräfte

Die Wirtschaft ist agrarisch mit kurzen Ketten. Die großen Einnahmen stammen aus Rechten, nicht aus Produktion.

**Waren und Ketten**

- Wenige Waren: Getreide, Vieh, Holz, Wein, Wolle, Eisen
- Kurze Ketten, etwa Getreide → Mühle → Mehl oder Holz → Bauholz
- Wald und Wasser als eigene Wirtschaftsräume: Holz, Schweinemast, Köhlerei, Fischerei, Wildbann
- Regionale Sonderressourcen, etwa Salzquellen (Wetterau: Bad Nauheim; Westfalen: Soest, Werl) oder Weinbau

**Einnahmen aus Rechten:** Bannrechte (Mühlenbann), Zehnt, Abgaben, Zoll und Geleit, Markt, Gerichtsbußen.

**Geld und Naturalien**

- Abgaben kommen teils in Geld, teils in Naturalien. Naturalien müssen gelagert, verbraucht oder verkauft werden.
- Um 1250 gilt der silberne Pfennig bzw. Heller; Mark Silber, Pfund und Schilling sind Rechnungseinheiten. Groschen kommen um 1300, Goldgulden ab etwa 1350, als Standard ab 1386.
- Der **Münzverruf** (im 13. Jahrhundert oft jährlich, häufig 12 alte gegen 9 neue Pfennige) entwertet Bargeld. Er drängt zur Investition in Land und Rechte. Städte können sich durch einen „ewigen Pfennig“ freikaufen.
- **Kredit** läuft wegen des kirchlichen Zinsverbots meist über Pfand oder Rentenkauf. Kreditgeber sind Städte, jüdische Geldgeber und Lombarden.
- **Messen und Fernhandel:** Die Frankfurter Herbstmesse liegt vor der Haustür der Wetterau.

**Ernte und Krisen:** Ernten schwanken, Missernten und die große Hungersnot 1315–1317 verlangen Vorratshaltung, Vorräte verderben. Nach der Pest steigen Löhne, Leute wandern in die Städte ab, Land wird billig.

**Arbeitskräfte**

- Gewöhnliche Knechte, Mägde und Bauern bilden einen **Pool**.
- **Schlüsselpersonen** sind Figuren nach dem Figurenmodell: Schmied, Müller, Meier, Vogt, Burgmann, Kaplan, Hauptmann, Medicus oder Bader.
- Freie Schlüsselstellen besetzt das Spiel automatisch mit einer durchschnittlichen Kraft. Wer mehr will, wirbt einen Meister an, wirbt beim Nachbarn ab oder schickt einen Sohn in die Lehre.

**Standeskosten**

- Benanntes Gefolge (Burgmannen, Hauptmann, Kaplan, Schreiber) kostet echten Lohn bzw. Unterhalt.
- Die übrige standesgemäße Lebensführung wird pauschal je Stand berechnet, mit der Stellschraube „sparsam / standesgemäß / prachtvoll“. Sie wägt Kosten gegen Ansehen beim Adel ab.
- Wer die Kosten nicht trägt, verliert Ansehen und riskiert auf Dauer den Abstieg.
- Große Schritte kosten zusätzlich einmalig, etwa Schwertleite oder Grafenerhebung.

## Kampf und Fehde

Kampf ist ein ernstes, aber seltenes Mittel: Fehden folgen einem festen Verfahren, und Feldschlachten bleiben wenige gewichtige Momente pro Generation.

**Fehdeverfahren** (nach dem Mainzer Reichslandfrieden von 1235)

1. Klage vor Gericht
2. Rechtsverweigerung
3. Absage durch Fehdebrief
4. Drei Tage Frist
5. Schadenszüge und Belagerung
6. Sühne oder Schiedsspruch

Missbrauch der Fehde löst Landfriedensbündnisse gegen die Familia aus. Geschützt sind Geistliche, Kaufleute, Frauen, Bauern bei der Arbeit, Juden und Kirchen.

**Darstellung**

- **Schadenszüge und Einschließung** laufen auf der Strategieebene in Echtzeit und sind grob steuerbar, etwa mit „plündern“, „Burg einschließen“ oder „zurückziehen“.
- **Feldschlachten und Burgstürme** wechseln in den taktischen Modus, in dem Einheiten aktiv bewegt und befehligt werden, ähnlich wie bei Total War.
- Selbst führen kann nur, wer ein Familienmitglied vor Ort hat. Sonst entscheidet der Hauptmann und das Ergebnis wird berechnet. Die Berechnung ist immer wählbar.
- Das Oberhaupt kämpft besser, wenn es selbst führt, riskiert aber Gefangenschaft (Lösegeld) oder Tod.
- Fehden außerhalb kartierter Regionen werden abstrakt aufgelöst.
- Im Multiplayer werden Schlachten immer berechnet.

**Ausbaustufen:** Zum Start werden alle Schlachten berechnet. Der taktische Modus wird nachgeliefert, zuerst für Feldschlachten, danach für den Burgsturm.

**Rüstung im Wandel:** Um 1250 Kettenpanzer und Topfhelm, erste Plattenröcke. Um 1300 bis 1350 Plattenrock, Arm- und Beinschienen, Beckenhaube. Ab etwa 1360 Brustplatten, um 1400 der geschlossene Plattenharnisch. Steigende Kosten treiben viele Familien zum günstigeren Edelknecht-Stand.

## Historischer Rahmen

Der Ausgangszustand jeder Partie ist historisch belegt. Ab Spielstart ist die Regionalebene offen und veränderbar, die Reichsebene bleibt Kulisse.

**Grundsatz für Inhalte:** Was belegt ist, wird übernommen. Was nicht belegt ist, wird plausibel ergänzt und intern als Ergänzung gekennzeichnet.

**Regionen**

| Region | Lage um 1250 | Spielcharakter | Status |
|---|---|---|---|
| Wetterau / Rhein-Main | dichtes Reichsgut, Reichsministerialen (Münzenberg, Falkenstein, Hanau), Erzbistum Mainz; Münzenberger Erbfall 1255 | beste Region für den Ministerialen-Start, Burgmannenstellen, Pfandschaften | erste Version |
| Westfalen | Erzbischof von Köln als Herzog, Bischöfe, Grafen von der Mark; Schulten-Großhöfe | günstig für den Bauern-Start, Konflikt Köln gegen die Grafen (Worringen 1288) | erste Version |
| Schwaben | Zerfall der Stauferherrschaft, Herzogtum erlischt 1268 | Machtvakuum, viel Chaos und viele Chancen | Erweiterung |
| Thüringen / Hessen | Erbfolgekrieg 1247–1264 | Parteiwahl gleich zu Beginn | Erweiterung |
| Franken | Hochstifte Würzburg und Bamberg, Reichsland um Nürnberg | Bischofsdienst als stabile Laufbahn, Erbämter | Erweiterung |

**Reale Orte und Häuser**

- Detail- und Regionalkarten bilden reale Orte ab. Der Spieler startet als Niemand mit einer Parzelle in einem bestehenden Lehen.
- Reale Geschlechter der Region (etwa Münzenberg, Falkenstein, Hanau, Kloster Arnsburg) sind vollwertige KI-Häuser. Zum Start stimmen sie historisch, danach entwickeln sie sich frei und können verdrängt werden.
- Könige, Kaiser und die großen Fürsten bleiben Stimmungselemente ohne direkte Interaktion.
- **KI-Regel:** Häuser auf der eigenen Regionalkarte spielen nach denselben Regeln wie der Spieler. Entfernte Häuser werden vereinfacht simuliert, mit Stand, Beziehungen und Personen, aber ohne Wirtschaftsdetails.

**Ereignisse**

- Reichs- und Großereignisse sind fest, aber unscharf: Naturereignisse und Ereignisse ohne Personenbindung verschieben sich pro Partie um bis zu ±4 Jahre, ihre Heftigkeit schwankt je Region. Personengebundene Ereignisse bleiben so stimmig wie nötig.
- Regionale Ereignisse (Erbfälle, Fehden, Heiraten realer Häuser) entstehen frei aus der Simulation.

| Jahr | Ereignis |
|---|---|
| 1250 | Tod Friedrichs II., Beginn des Zerfalls der Zentralgewalt |
| 1254 | Tod Konrads IV., Rheinischer Bund |
| 1255 | Münzenberger Erbfall (regional, frei) |
| 1257 | Doppelwahl Richard von Cornwall und Alfons von Kastilien |
| 1264 | Ende des thüringisch-hessischen Erbfolgekriegs |
| 1268 | Hinrichtung Konradins |
| 1273 | Wahl Rudolfs von Habsburg, Revindikation des Reichsguts |
| 1288 | Schlacht von Worringen |
| 1292 | Hessen wird Reichsfürstentum |
| 1309–1377 | Kurie in Avignon |
| 1315–1317 | Große Hungersnot |
| 1348–1351 | Pest und Pogrome, danach Folgewellen |
| 1356 | Goldene Bulle |
| 1360er–1390er | Adelsgesellschaften (Martinsvögel, Schlegler) |
| 1386 | Rheinischer Münzverein |
| 1389 | Landfriede von Eger |
| 1397 | Grafenerhebung der Falkensteiner |
| 1400 | Absetzung König Wenzels |

**Korrekturen am Quell-PDF „Vom Unfreien zum Reichsfürsten“**

| Angabe im PDF | Befund |
|---|---|
| Sitz im Reichsfürstenrat | anachronistisch: entsteht erst Ende des 15. Jh.; im Spiel „Hoftag“, „Rat des Königs“ |
| „Reichsgraf“ als Stand | frühneuzeitlich; im Spiel „Graf“ bzw. „reichsunmittelbar“ |
| „Grafenbare“ | kein Quellenbegriff; stattdessen „schöffenbarfrei“ bzw. „edelfrei“ |
| Ritterschlag um 1250 | anachronistisch; um 1250 Schwertleite |
| Schenk und Mundschenk als zwei Ämter | dasselbe Amt; die vier Hofämter sind Truchsess, Schenk, Marschall, Kämmerer |
| „Garnerbenburg“ | richtig: Ganerbenburg |
| Gulden um 1250, Fugger, Bardi und Peruzzi | anachronistisch bzw. für den deutschen Adel ohne Bedeutung |
| Deutschorden 60 Hufen | falsch: Kulmer Handfeste 1233 nennt 40 Hufen |
| Hans von Hundsberg | nicht nachweisbar, nicht verwenden |
| Graf als Niederadel | Grafen und edelfreie Herren zählten zum Hochadel |
| Aufstieg bis zum Reichsfürsten | für Ministerialen 1250–1400 nicht belegt |

Vor Veröffentlichung prüfen: Angaben aus Sekundärquellen, etwa die Bestätigung der Falkensteiner durch Richard von Cornwall 1257, gegen Anette Löffler, *Die Herren und Grafen von Falkenstein (Taunus)* (Darmstadt 1994) und die Regesta Imperii abgleichen. Bevölkerungs- und Pestzahlen sind Schätzungen.

## Spielmodi, Einstieg, Speichern, Sprache

Es gibt zwei Kampagnenlängen und drei Startzeitpunkte; die erste Version enthält den Start 1250.

**Kampagnen**

- **Lange Kampagne:** 1250 bis etwa 1400, rund 30 Stunden. Kluges Spiel kann früher zum Sieg führen.
- **Kurze Kampagne:** eine Generation, im Singleplayer und später im Multiplayer.

**Startzeitpunkte**

| Start | Einstieg | Lage | Status |
|---|---|---|---|
| 1250 | Bauer oder Ministerialer | Interregnum, Ende der Staufer | erste Version |
| um 1300 | Ritterfamilie mit Burgsitz | Revindikation, Plattenrock | später |
| um 1350 | Edelknecht- oder Herrenfamilie | nach der Pest: billiges Land, teure Rüstung, Goldgulden; legendäres Fürstenziel realistisch | später |

Die Schwierigkeit ergibt sich vorerst aus Startrolle, Region und Startzeitpunkt sowie der Sterblichkeitsstufe.

**Einstieg für neue Spieler**

- Empfohlener Einstieg ist die kurze Kampagne, Start 1250, als Ministerialer in der Wetterau.
- Ein abschaltbarer **Ratgeber in der Spielwelt** (alter Kaplan oder Schreiber) erklärt Rechte, Pflichten und Termine beim ersten Auftreten.
- Fachbegriffe sind anklickbar und führen in ein **Glossar**, aus dem später das Kompendium wächst.
- Ein eigenes Tutorial folgt nur, wenn Tests es nötig machen.

**Speichern**

- Standard: freies Speichern.
- Optional: **Chronik-Modus** mit einem automatisch gesicherten Spielstand; jede Entscheidung ist endgültig. Solche Partien gelten als „wahre Chronik“.

**Sprache:** Deutsch und Englisch zum Start. In der englischen Fassung bleiben zentrale Fachbegriffe im Original und werden im Glossar erklärt (*Ministeriale*, *Schöffe*, *Ganerbe*). Allgemeine Begriffe werden übersetzt (*Fehde* → *feud*, *Lehen* → *fief*).

**Multiplayer (später)**

- Kurze und lange Kampagne, mehrere Familiae in derselben Region.
- Schlachten werden immer berechnet, damit die Zeit für alle gleich läuft.
- Verlässt ein Spieler die Partie, wird für alle pausiert.
- Voraussetzung ist eine deterministische Simulation von Anfang an.

**Kompendium (optional, später):** erklärt den realen historischen Verlauf, etwa wenn die Pest in einer Partie zeitlich verschoben ist.

## Umfang und technische Weichen

Die erste Version ist ein vollständiges Singleplayer-Spiel mit zwei Regionen und berechneten Schlachten. Alles Weitere wird schrittweise nachgeliefert.

**Erste Version**

- Singleplayer, lange und kurze Kampagne
- Start 1250, Startrollen Bauer und Ministerialer
- Regionen Wetterau und Westfalen mit realen Häusern und Orten
- Detailkarte, Regionalkarte, Ortsszenen, Reichsübersicht inklusive Rom bzw. Avignon und Romzug
- Rechte und Pflichten, Gerichtstage, Stand und Ansehen, Figurenmodell, Verwalter, Erbfolge mit Nebenlinien
- Fehdeverfahren, Schadenszüge, berechnete Schlachten
- Wirtschaft, Arbeitskräfte und Standeskosten, Glaube
- Ratgeber und Glossar, Chronik, Chronik-Modus
- Deutsch und Englisch

**Später**

1. Taktischer Schlachtmodus: zuerst Feldschlachten, dann Burgsturm
2. Startpunkte um 1300 und um 1350
3. Regionen Schwaben, Thüringen/Hessen, Franken; weitere wählbare Detailkarten je Region
4. Multiplayer
5. Kompendium, weitere Sprachen, bei Bedarf Tutorial

**Add-on-Kandidat:** vollwertige Stadtmechaniken.

**Technische Weichen, die früh gestellt werden müssen**

- **Deterministische Simulation:** gleiche Eingaben ergeben immer dasselbe Ergebnis. Sonst ist der Multiplayer nicht nachrüstbar.
- **Datengetriebene Inhalte:** Regionen, Karten, Häuser, Ereignisse und Startpunkte als austauschbare Daten, nicht fest im Code. Das macht jede weitere Region und jeden Startpunkt billiger.
- **Gemeinsame 3D-Technik** für Detail- und Schlachtkarte.

**Kürzungsoption bei Zeitdruck:** Erscheinen mit der Wetterau allein, Westfalen als erste Erweiterung. Die datengetriebene Bauweise bleibt dennoch Pflicht.

## Offene Punkte und nächste Schritte

Das Spieldesign ist in seinen Grundzügen entschieden. Offen sind Produktionsfragen und Detailausarbeitungen.

**Produktionsfragen**

- [x] Engine wählen → Godot 4 mit C#, Simulationskern in C# (ADR 0001, 0002); Test im Prototyp (Backlog T01–T10)
- [ ] Teamzusammensetzung festlegen (Rollen für Simulation, 3D, Illustration, historische Recherche) → Agentenrollen in `.claude/agents/`; menschliche Rollen offen
- [ ] Finanzierung klären
- [ ] Plattform und Vertrieb festlegen

**Detailausarbeitung**

- [ ] Konkrete Bedingungen je Standesstufe und Standeskosten-Werte festlegen (Designwerte, keine Quellenwerte)
- [ ] Startwerte je Startrolle definieren, etwa Hufen, Vieh, Bargeld, Ausrüstung
- [ ] Heimatort in der Wetterau auswählen und um 1250 rekonstruieren (Dörfer, Burgen, Rechte, Wüstungen)
- [ ] Westfalen ebenso
- [ ] Katalog der Gerichtsfälle und Ereignisse anlegen
- [ ] Verbindende Gestaltung zwischen realistischem 3D und Buchmalerei-Stil entwerfen
- [ ] Offene Quellenangaben an Löffler (1994) und den Regesta Imperii prüfen

**Quellen (Auswahl aus der Recherche)**

- [Herren von Falkenstein, NDB](https://www.deutsche-biographie.de/sfz75096.html)
- [Kuno I. von Münzenberg, NDB](https://www.deutsche-biographie.de/sfz67139.html)
- [Falkensteiner Grafenerhebung 1397, EBIDAT](https://www.ebidat.de/cgi-bin/ebidat.pl?id=2999)
- [Ministerialität, Historisches Lexikon des Fürstentums Liechtenstein](https://historisches-lexikon.li/Ministerialit%C3%A4t_(Dienstmannschaft))
- [Hofämter in Bayern, Historisches Lexikon Bayerns](https://www.historisches-lexikon-bayerns.de/Lexikon/Hof%C3%A4mter_(Herzogtum/Kurf%C3%BCrstentum_Bayern))
- [Schenken von Limpurg, Historisches Lexikon Bayerns](https://www.historisches-lexikon-bayerns.de/Lexikon/Limpurg,_Schenken_von)
- [Städtebünde, Historisches Lexikon Bayerns](https://www.historisches-lexikon-bayerns.de/Lexikon/St%C3%A4dteb%C3%BCnde_(Mittelalter/Fr%C3%BChe_Neuzeit))
- [Landfriede im Spätmittelalter, Historisches Lexikon Bayerns](https://www.historisches-lexikon-bayerns.de/Lexikon/Landfriede_(Sp%C3%A4tmittelalter))
- [Erhebungen in den Reichsfürstenstand, Universität Marburg](https://archiv.ub.uni-marburg.de/eb/2012/0048)
- [Mainzer Reichslandfriede 1235, Text bei Köbler](https://www.koeblergerhard.de/Fontes/LandfriedeFriedrichsII(MainzerReichslandfriede)1235.htm)
- [Heerschild, Mittelalter-Lexikon](https://www.mittelalter-lexikon.de/wiki/Heerschild)
- [Münzverrufung, Münzkabinett Berlin](https://ikmk.smb.museum/object?id=18205034)
- [Hufenmaße, Franz Engel (PDF)](http://www.thz-historia.de/_downloads/Engel_Hufenmasse.pdf)
- Eingangsquellen des Projekts: Text zu Ständen und Aufstiegswegen sowie das PDF „Vom Unfreien zum Reichsfürsten“ (mit den oben genannten Korrekturen)
