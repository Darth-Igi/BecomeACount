# Chronik, Familienbuch und Meldungen

Stand: 30.12.2026 (Fragen 21 und 36 eingearbeitet) · Status: Vorschlag, wartet auf Entscheidung (offene Frage 13) · Bezug: GDD „Spielerrolle, Sieg und
Spielende“ (Chronik), „Familia“, „Speichern“ (Chronik-Modus); ADR 0006 (Spielstandformat), ADR 0004 (Datenmodell)

## 1. Ziel

Die Geschichte der Familia bleibt über 150 Jahre nachlesbar, im Spiel als Familienbuch und am Ende als gemalte
Endchronik. Dafür hält der Kern **nur die Ereignisse dauerhaft fest, die die Geschichte der Blutlinie und ihrer Rechte
erzählen**. Alles andere sind flüchtige Meldungen, die das Frontend nach einem Spieljahr vergisst.

## 2. Zweck und Abgrenzung

| | Chronik | Familienbuch | Meldungen |
|---|---|---|---|
| Was | strukturierte, dauerhafte Einträge (Art, Zeitpunkt, Verweise, Zahlen), kein Text | Ansicht im Spiel: Stammbaum, Lebensläufe, Rechte-Geschichte, Chronik-Zeitleiste, Erbansprüche | Hinweise und Warnungen zum laufenden Spiel („Ernte eingefahren“, „Zins bezahlt“, „Mahnung“) |
| Wo | `SimState.Chronik`, gespeichert und im Hash (ADR 0006) | Frontend, liest Chronik **und** den übrigen Zustand (Personen, Häuser, Rechte) | Frontend-Ringpuffer, gespeist aus `SimState.Events`; **nicht** im Spielstand |
| Lebensdauer | ganze Partie, wächst nur | – (abgeleitet) | höchstens 365 Spieltage bzw. 500 Meldungen |
| Wer schreibt | Systeme des Kerns, nur anhängen | niemand | Kern erzeugt Events, Frontend formuliert sie |
| Wer liest | Frontend, Endchronik-Auswahl, Tests; **kein System als Eingabe** | Spieler | Spieler |

Was **nicht** in die Chronik gehört, weil es schon an anderer Stelle im Zustand steht (eine Tatsache, ein Ort):

- **Lebensdaten**: Geburt, Tod (mit Todesursache), Ehen (Beginn, Ende) stehen in `PersonState`. Das Familienbuch
  zeigt sie als *abgeleitete Einträge* in denselben Zeitleisten wie die Chronik. Sie kosten keinen zusätzlichen Platz.
- **Aktueller Besitz und Stand**: stehen in `RechtState` und `HausState`. Die Chronik hält nur die **Übergänge** fest,
  weil der Zustand nur den letzten Stand kennt.
- **Erbansprüche**: werden vom Kern aus Personen und Rechten berechnet (Abfrage ohne Zustandsänderung), nie gespeichert.
  Ihre Regeln sind nicht Teil dieser Spezifikation (eigene Spezifikation Erbrecht, später).
- **Offene Entscheidungen und Pflichten** (laufende Mahnung, angekündigte Krankheit): sind Zustand des jeweiligen Systems.
  Eine Meldung darf nie der einzige Ort sein, an dem der Spieler erfährt, dass er handeln muss.

## 3. Regeln

### 3.1 Der Chronik-Eintrag

1. Ein Eintrag hat genau diese Felder:
   - `id` (ganzzahlig, fortlaufend ab 1, aus dem Zähler `NaechsteChronikId` im Zustand und im Hash),
   - `tick` (Spieltag, an dem der Eintrag entsteht),
   - `art` (Aufzählung `ChronikArt`, fester Zahlenwert aus der Tabelle in Abschnitt 4),
   - `kreis` (1 = Familia, 2 = Region, 3 = Reich),
   - `wichtigkeit` (1 = Hauptereignis, 2 = Familienbuch, 3 = Einzelheit),
   - `bezuege`: 0 bis 6 Verweise, je (`rolle`, `RefKind`, `id`),
   - `werte`: 0 bis 4 Ganzzahlen (`long`), Bedeutung je Art laut Tabelle.
2. Der Eintrag enthält **keinen Text**. Das Frontend erzeugt Text aus `art`, `bezuege` und `werte` über Vorlagen je
   Sprache (Deutsch, Englisch), Schlüssel `chronik.<schluessel>`. Namen werden beim Anzeigen aus Katalog und Zustand
   gelesen.
3. Rollen der Verweise (Aufzählung `ChronikRolle`): 1 `haupt` (handelnde oder betroffene Hauptperson bzw. Haupthaus),
   2 `gegenueber` (Partner, Gegner, Empfänger), 3 `dritter` (Herr, Schiedsrichter, Verleiher, Vormund), 4 `recht`,
   5 `ort`, 6 `region`, 7 `ereignis`. Verweise stehen in der Reihenfolge der Rollennummer; gleiche Rollen in der
   Reihenfolge, in der das System sie übergibt.
4. Verweise werden über `IStateWriter.Ref` geschrieben (ADR 0006, Abschnitt 5), damit sie einen Inhaltsabgleich
   überstehen. `werte` enthalten **nie** Ids, nur Mengen (Pfennig, Scheffel, Anzahl, Promille), Zähler und Nenner eines
   Anteils, Aufzählungswerte und die Fehdenummer. Welche Gegenstände einen Verweis bekommen (Frage 21, entschieden
   30.12.2026):
   - Reichsereignisse: Verweis `RefKind.Ereignis`, sobald das Format von `data/ereignisse` feststeht.
   - Burgen, Mühlen, Klöster: Verweis `ort`. Kleinere Bauwerke: Aufzählung in `werte` mit Verweis auf den Ort.
   - Vogtei, Landvogtei, Hofamt, Burglehen: Verweis `recht`; nur die Art des Dienstes ist eine Aufzählung.
   - Fehden: fortlaufende Fehdenummer aus einem Zähler im Zustand. Gerichtsfälle: **keine** Id und keine Fallnummer.
5. Jede Art hat Pflichtverweise und Pflichtwerte (Tabelle Abschnitt 4). Ein System, das einen Eintrag ohne Pflichtfeld
   schreibt, löst im Debug-Build eine Ausnahme aus; im Release wird der Eintrag trotzdem geschrieben (keine Abweichung
   zwischen Builds im Zustand).
6. Die Chronik ist eine Liste, nach `id` sortiert. Einträge werden nur angehängt, nie geändert, nie gelöscht, auch nicht
   bei Weiterspielen nach dem Sieg.
7. Kein System liest die Chronik als Eingabe für Spielregeln. Braucht eine Regel ein früheres Ereignis (z. B. „hat schon
   einmal Felonie begangen“), führt das zuständige System ein eigenes Zustandsfeld. Erlaubt sind reine Auswertungen ohne
   Rückwirkung auf den Zustand (Endchronik-Auswahl, Familienbuch-Abfragen).
8. Personen, Häuser, Orte und Rechte, auf die ein Eintrag verweist, bleiben im Zustand erhalten (mindestens mit den
   Grunddaten, die die Anzeige braucht). Eine spätere Bereinigung des Zustands muss das beachten (offene Frage 20).
9. Wird ein Eintrag geschrieben, erzeugt der Kern im selben Tick das Event `ChronikEintrag` mit `Value` = Eintrags-Id.
   So erfährt das Frontend davon, ohne die Chronik zu durchsuchen.
10. Eine neue `ChronikArt` oder `ChronikRolle` ist eine Änderung des Spielstandformats (`SaveFormat.Version` + 1), weil
    ein älterer Build die Art nicht kennt. Zahlenwerte werden nie neu vergeben.

### 3.2 Kreis und Wichtigkeit

11. **Familia** sind die Personen der Blutlinie der Stammeltern und ihre Ehepartner (GDD), dazu alle Häuser, deren
    Oberhaupt zur Blutlinie gehört (Hauptlinie und Nebenlinien).
12. Der `kreis` wird beim Schreiben festgelegt: 1, wenn mindestens ein Verweis auf Familia zeigt; sonst 2, wenn ein
    Verweis auf ein Haus, einen Ort oder eine kartierte Region zeigt; sonst 3. `reichsereignis` (99) hat immer Kreis 3.
    Der Kreis wird später nicht angepasst (ein
    Haus, das erst durch Heirat verwandt wird, erscheint mit seinen älteren Einträgen weiter unter „Region“).
13. Ereignisse entfernter, vereinfacht simulierter Häuser werden nur festgehalten, wenn die Familia beteiligt ist
    (dann Kreis 1).
14. Die `wichtigkeit` steht als Grundwert in der Tabelle je Art und Kreis. Zwei Anpassungen, in dieser Reihenfolge:
    - Betrifft der Eintrag eine **Nebenlinie** (Rolle `haupt` ist Person oder Haus einer Nebenlinie, nicht der
      Hauptlinie), wird er um eine Stufe herabgesetzt (höchstens bis 3). Ausnahme: `linie-gegruendet`, `linie-erloschen`.
    - Ist die Person in Rolle `haupt` zum Zeitpunkt das **Oberhaupt** der Familia, wird er auf 1 gesetzt. Das gilt nur
      für persönliche Ereignisse: `geistlicher-stand` (15), `gefangenschaft` (19), `schwertleite` (31), `dienst` (80),
      `reise` (82). Rechtsakte des Oberhaupts (Belehnung, Urteil, Rechtsübergang) behalten ihre Grundwichtigkeit.
15. Arten ohne Zeile für einen Kreis werden in diesem Kreis nicht festgehalten.

### 3.3 Meldungen (flüchtig)

16. Jedes `SimEvent` hat eine Meldungsstufe: `still` (nur für Anzeigen wie Kalender, keine Meldung), `info`,
    `hinweis`, `warnung`. Die Zuordnung steht im Frontend je `SimEventType`.
17. Das Frontend hält einen Ringpuffer der Meldungen: höchstens **500** Meldungen und höchstens **365 Spieltage** alt.
    Was älter ist, fällt heraus. Der Puffer ist nicht Teil des Spielstands.
18. Neue Meldungen erscheinen in der Meldungsleiste, bis der Spieler sie liest, höchstens **30 Spieltage** lang; danach
    stehen sie nur noch in der Meldungsliste.
19. Ein Chronik-Eintrag der Wichtigkeit 1 und jede `warnung` hält das Spiel an, wenn die Einstellung „Bei wichtigen
    Ereignissen anhalten“ an ist (Vorgabe: an).
20. **Nach dem Laden** füllt das Frontend die Meldungsliste aus den Chronik-Einträgen (Kreis 1 und 2) der letzten
    365 Spieltage, gekennzeichnet als „aus der Chronik“, und aus den aktuellen Warnzuständen (offene Mahnungen,
    angekündigte Krankheiten). Die Meldungsliste ist damit nach dem Laden nie leer, auch ohne gespeicherte Meldungen.
21. Der bisherige `SimState.Log` (Fertigtexte) ist nur noch Debug-Ausgabe (ADR 0006); kein Spielinhalt hängt daran.

### 3.4 Kein Vollprotokoll

22. Es gibt **kein** vollständiges Protokoll aller Meldungen über die Partie, weder im Spielstand noch daneben
    (Begründung und Alternativen in Abschnitt 7, Entscheidung E1).

### 3.5 Endchronik

23. Die Endchronik erscheint, wenn die Partie endet (`partie-ende`: Sieg, Epilog um 1400 bzw. nach einer Generation,
    Erlöschen der Blutlinie). Sie ist danach aus dem Familienbuch jederzeit wieder aufrufbar.
24. Die Auswahl der Ereignisse für den Zeitstrahl ist eine reine, deterministische Funktion des Zustands im Kern
    (`EndchronikAuswahl`), damit `qa-tester` sie prüfen kann:
    1. **Pflichtmenge**: alle Einträge der Arten `partie-beginn`, `partie-ende`, `standeswechsel` (Kreis 1, Hauptlinie),
       `oberhaupt-wechsel` (Kreis 1), `linie-gegruendet`, `linie-erloschen` (Kreis 1).
    2. **Je Amtszeit eines Oberhaupts** (von einem `oberhaupt-wechsel` bis zum nächsten): bis zu **6** weitere
       Einträge mit Kreis 1 und Wichtigkeit 1, geordnet nach Endchronik-Rang der Art (Tabelle, kleiner zuerst), dann
       `tick`, dann `id`.
    3. **Auffüllen** bis zusammen **40** Einträge aus den übrigen Einträgen mit Kreis 1 und Wichtigkeit 1, gleiche
       Ordnung.
    4. Ist die Pflichtmenge allein größer als 40, wird sie vollständig gezeigt und nichts aufgefüllt.
    5. Angezeigt wird chronologisch (`tick`, `id`).
25. Einträge mit Kreis 3 (Reich) erscheinen in der Endchronik als eigenes schmales Zeitband über dem Zeitstrahl und
    zählen nicht zur Grenze von 40.

## 4. Katalog der Eintragsarten

Spalten: **Nr.** fester Zahlenwert · **Bezüge** Rolle: Typ, `?` = optional · **Werte** in Reihenfolge ·
**W F/R/X** Grundwichtigkeit für Kreis Familia / Region / Reich, `–` = nicht festgehalten · **Rang** für die
Endchronik (nur relevant bei Wichtigkeit 1) · **P** im Prototyp.

### Partie

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 1 | `partie-beginn` | Start der Partie, Tick 0 | haupt: Haus der Familia (Prototyp: Haushalt), haupt?: Person Oberhaupt, ort: Heimatort?, region | Startrolle (1 Bauer, 2 Ministerialer), Kampagnenlänge (1 lang, 2 kurz), Chronik-Modus (0/1) | 1/–/– | Pflicht | ja |
| 2 | `partie-ende` | Sieg, Epilog, Erlöschen der Blutlinie, Fürstenstand erreicht | haupt: Haus der Familia | Ausgang (1 Sieg, 2 Epilog, 3 erloschen, 4 Fürstenstand), erreichter Stand | 1/–/– | Pflicht | nein |

### Familia, Nachfolge, Personen

Geburt, Tod und Heirat sind abgeleitete Einträge aus `PersonState` (Abschnitt 2), keine Chronik-Arten.

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 10 | `oberhaupt-wechsel` | neues Oberhaupt eines Hauses (Tod, geistlicher Stand, Rückforderung durch Kind erster Ehe, Witwe macht neuen Ehemann zum Oberhaupt, gesetzliche Erbfolge) | haupt: Haus, gegenueber: neues Oberhaupt, dritter?: bisheriges Oberhaupt | Grund (1 Tod, 2 geistlicher Stand, 3 Rückforderung, 4 Wiederheirat, 5 sonstiges), geregelt (1) oder gesetzlich (0) | 1/2/– | Pflicht | nein |
| 11 | `nachfolge-geregelt` | Ausstattung zu Lebzeiten, Ganerbschaft, Hausvertrag, Bestimmung eines Erben | haupt: Person (Oberhaupt), gegenueber?: Begünstigter, recht?: ausgestattetes Recht | Regelung (1 Ausstattung, 2 Ganerbschaft, 3 Hausvertrag Unteilbarkeit, 4 Erbe bestimmt) | 2/–/– | 5 | nein |
| 12 | `linie-gegruendet` | Erbteilung oder Ausstattung lässt eine Nebenlinie entstehen | haupt: neues Haus, gegenueber: Begründer, dritter: Stammhaus | Anzahl Rechte der neuen Linie | 1/2/– | Pflicht | nein |
| 13 | `linie-erloschen` | letzte männliche bzw. erbfähige Person eines Hauses stirbt | haupt: Haus, gegenueber?: letzte Person | Anzahl heimgefallener Rechte | 1/1/– | Pflicht | nein |
| 14 | `erziehung` | Beginn von Pagen- und Knappendienst, Klosterschule, Lehre | haupt: Person, gegenueber?: Haus des Hofs bzw. Lehrherr, ort? | Art (1 Page/Knappe, 2 Klosterschule, 3 Lehre Kaufmann) | 3/–/– | – | nein |
| 15 | `geistlicher-stand` | Eintritt in Kloster, Stift, Domkapitel; auch Oberhaupt tritt ein | haupt: Person, gegenueber: geistliches Haus, ort? | Art (1 Kloster, 2 Damenstift, 3 Domkapitel, 4 Weltgeistlicher) | 2/–/– | 6 | nein |
| 16 | `kirchenamt` | Wahl oder Einsetzung als Domherr, Propst, Abt, Äbtissin, Bischof, Erzbischof | haupt: Person, gegenueber: geistliches Haus | Amt (1 Domherr, 2 Propst, 3 Abt/Äbtissin, 4 Bischof, 5 Erzbischof) | 2 (Bischof, Erzbischof: 1)/2 (nur 4, 5)/– | 3 | nein |
| 17 | `legitimation` | unehelicher Sohn wird erbfähig | haupt: Person, dritter: Haus des Legitimierenden (Reich bzw. Kurie) | Kosten Pfennig | 1/–/– | 4 | nein |
| 18 | `vormundschaft` | Lehnsträger oder Vormund eingesetzt bzw. Ende | haupt: Mündel bzw. Oberhaupt, gegenueber: Vormund | Phase (1 Beginn, 2 Ende) | 2/–/– | 7 | nein |
| 19 | `gefangenschaft` | Person gefangen genommen bzw. freigekommen | haupt: Person, gegenueber: Haus des Gegners, ort? | Phase (1 gefangen, 2 frei gegen Lösegeld, 3 frei ohne), Lösegeld Pfennig | 2/–/– | 4 | nein |
| 20 | `ebenbuertige-ehe` | Heirat einer Person der Familia mit einem Grafen- oder Edelfreienhaus (Siegbaustein Konnubium) | haupt: Person, gegenueber: Ehepartner, dritter: Haus des Partners | Mitgift Pfennig | 1/–/– | 2 | nein |

### Stand

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 30 | `standeswechsel` | Stand eines Hauses ändert sich (Aufstieg oder Abstieg) | haupt: Haus, dritter?: Haus, das erhebt (König, Herr) | alter Stand, neuer Stand (Werte der Standesleiter 1–9) | 1/2/– | Pflicht | nein |
| 31 | `schwertleite` | Schwertleite, ab etwa 1350 Ritterschlag | haupt: Person, dritter?: Haus des Herrn, ort? | Art (1 Schwertleite, 2 Ritterschlag), Kosten Pfennig | 2 (erste der Familia: 1)/–/– | 3 | nein |

### Rechte, Lehen, Pflichten

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 40 | `rechts-uebergang` | ein Recht oder Anteil wechselt den Inhaber | recht, haupt: neuer Inhaber (Haus/Person), gegenueber?: bisheriger Inhaber, dritter?: Herr | Weg (1 Kauf, 2 Pfand, 3 Pfandlösung, 4 Lehen, 5 Erbe, 6 Mitgift/Wittum, 7 Vertrag, 8 Rodung, 9 Eroberung, 10 Stiftung, 11 Heimfall, 12 Entzug, 13 Revindikation, 14 Erbteilung), Betrag Pfennig, Anteil Zähler, Anteil Nenner (gekürzt; ganzes Recht 1, 1) | 2 (erstes Recht seiner Art für die Familia oder Siegbaustein-Art: 1)/2 (nur Herrschaftsrechte)/– | 2 | nein |
| 41 | `belehnung` | Lehnserneuerung bei Herren- oder Mannfall (Recht bleibt beim selben Haus) | recht, haupt: Lehnsmann, dritter: Lehnsherr | Anlass (1 Herrenfall, 2 Mannfall), Gebühr Pfennig | 3/–/– | – | nein |
| 42 | `pflicht-eskalation` | Stufe 3 (Klage) oder 4 (Felonie, Lehnsentzug) der Mahnstufen erreicht; Mahnung und Buße sind nur Meldungen | haupt: Pflichtiger, gegenueber: Berechtigter, recht? | Stufe (3 Klage, 4 Felonie), offener Betrag Pfennig | 2 (Felonie: 1)/–/– | 3 | ja (Klage) |
| 43 | `ort-status` | Ort erhält Markt- oder Stadtrecht, wird wüst, wird neu besiedelt, Burg wird erbaut oder gebrochen | ort, dritter?: verleihendes bzw. verursachendes Haus | alter Zustand, neuer Zustand (Aufzählung `SiedlungsZustand` bzw. Ortstyp) | 1 (eigener Ort)/2/– | 2 | nein |

Herrschaftsrechte für Kreis 2 und Siegbaustein-Arten: Burg, Hochgericht, Vogtei, Wildbann, Geleit, Zoll, Markt,
Pfandschaft auf Amt oder Burg, Landvogtei, Hofamt. Die genaue Zuordnung zu `RechtArt` legt `sim-architekt` fest.

### Bau, Stiftung, Kirche

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 50 | `bau-vollendet` | chronikwürdiges Bauwerk fertig: Burg, Kirche/Kapelle, Kloster, Stadtmauer, erste Mühle der Familia | haupt: Bauherr, ort | Bauwerk (Aufzählung), Kosten Pfennig | 2 (Burg, Hauskloster: 1)/2 (nur Burg, Kloster)/– | 2 | nein |
| 51 | `verheerung` | Ort durch Schadenszug verheert, Bauwerk zerstört | ort, haupt?: verursachendes Haus, gegenueber?: Geschädigter | Bauwerk (0 = Ort verheert), Fehdenummer | 2/3/– | 5 | nein |
| 52 | `stiftung` | Seelgerät, Jahrtag, Altar, Stiftung an Kloster, Gründung Hauskloster | haupt: Stifter, gegenueber: geistliches Haus, recht?, ort? | Art (1 Seelgerät, 2 Jahrtag, 3 Altar, 4 Schenkung, 5 Klostergründung), Wert Pfennig | 2 (Klostergründung: 1)/2 (nur 5)/– | 3 | nein |
| 53 | `bann-interdikt` | Bann oder Interdikt verhängt bzw. aufgehoben | haupt: Betroffener (Person, Haus oder Ort), dritter: verhängendes Haus | Art (1 Bann, 2 Interdikt), Phase (1 verhängt, 2 aufgehoben) | 1/2/– | 3 | nein |

### Gericht

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 60 | `urteil` | Urteil eines Gerichtstags, nur wenn (a) die Familia Partei ist, (b) ein Hochgerichtsurteil in einem Gericht der Familia fällt, oder (c) beide Parteien Häuser sind | recht: Gericht, haupt: Kläger, gegenueber: Beklagter, ort? | Fallart (Aufzählung Katalog Gerichtsfälle), Urteil (Aufzählung), Buße Pfennig | 2 (Fall b: 3)/3 (nur c)/– | 6 | nein |
| 61 | `berufung` | Berufung beim Lehnsherrn eingelegt bzw. entschieden | haupt: Berufender, gegenueber: Gegenpartei, dritter: Lehnsherr | Phase (1 eingelegt, 2 bestätigt, 3 aufgehoben), Fallart, Buße Pfennig (Phase 1: angefochtene, sonst endgültige) | 2/–/– | 6 | nein |

**Berufung (Frage 21, entschieden 30.12.2026):** Eine Berufung ist ein **neues Gerichtsverfahren** vor dem Lehnsherrn und
verweist nicht auf das alte Urteil. Damit eine Aufhebung wirken kann, bekommt der neue Fall Kopien. Anforderungen an die spätere
Gerichtsspezifikation (Vorschlag):

1. Der neue Fall kopiert beim Einlegen: Kläger, Beklagten, Gericht der ersten Instanz (Recht), Fallart, Streitgegenstand
   (Recht oder Ort, Betrag) und Urteilsinhalt (Urteil, verhängte und schon gezahlte Buße, zugesprochenes Recht).
2. Dafür bleibt der alte Fall nach dem Urteil noch für die Berufungsfrist im Zustand (Vorschlag 42 Spieltage) und wird dann
   oder beim Einlegen gelöscht. Danach ist keine Berufung mehr möglich.
3. Das erste Urteil wird sofort vollzogen. Hebt der Lehnsherr es auf, wird anhand der Kopie die gezahlte Buße erstattet und
   das zugesprochene Recht zurückgegeben, wenn der Gewinner es noch hält; sonst schuldet er dessen Wert in Geld. Gunst
   und Ansehen aus dem ersten Urteil bleiben.
4. Die Entscheidung über die Berufung schreibt Art 61, nicht zusätzlich Art 60. Das Familienbuch zeigt beide Einträge über
   die gemeinsamen Parteien, nicht über eine Fallnummer.

### Fehde und Krieg

Alle Einträge einer Fehde tragen dieselbe **Fehdenummer** (fortlaufend aus einem Zähler im Zustand), damit das
Familienbuch eine Fehde als Ganzes zeigen kann, ohne dass ein Fehde-Objekt dauerhaft im Zustand bleiben muss.

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 70 | `fehde-angesagt` | Absage durch Fehdebrief | haupt: Absender, gegenueber: Empfänger, recht?: Streitgegenstand | Fehdenummer | 1/2/– | 2 | nein |
| 71 | `schlacht` | Feldschlacht (berechnet oder taktisch) | haupt: Haus Seite A, gegenueber: Haus Seite B, ort | Fehdenummer, Ausgang (1 Sieg A, 2 Sieg B, 3 unentschieden), Gefallene Seite der Familia (Anzahl) | 1/2/– | 1 | nein |
| 72 | `belagerung` | Burg eingeschlossen, gefallen oder entsetzt | ort, haupt: Belagerer, gegenueber: Verteidiger | Fehdenummer, Ausgang (1 gefallen, 2 entsetzt, 3 aufgegeben) | 1/2/– | 1 | nein |
| 73 | `suehne` | Fehde endet durch Sühne oder Schiedsspruch | haupt, gegenueber: Parteien, dritter?: Schiedsrichter | Fehdenummer, Sühneleistung Pfennig (positiv: Familia erhält), Ausgang | 1/2/– | 2 | nein |
| 74 | `landfrieden` | Landfriedensbündnis gegen die Familia, Beitritt oder Austritt der Familia | haupt: Haus der Familia, gegenueber?: führendes Haus | Vorgang (1 Bund gegen Familia, 2 Beitritt, 3 Austritt) | 1/–/– | 3 | nein |

### Dienst, Verwaltung, Reisen

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 80 | `dienst` | Antritt, Ende oder Entzug eines Amts im Dienst eines Herrn (Burgmann, Amtmann, Vogt, Landvogt, Hofamt persönlich) | haupt: Person, dritter: Dienstherr, recht?, ort? | Amt (Aufzählung), Phase (1 Antritt, 2 Ende, 3 Entzug) | 2/–/– | 4 | nein |
| 81 | `verwalter` | Verwalter eingesetzt, abgesetzt, Unterschlagung aufgedeckt, Amt erblich gemacht | haupt: Verwalter, dritter: Haus der Familia, recht?, ort? | Vorgang (1 eingesetzt, 2 abgesetzt, 3 Unterschlagung, 4 erblich), Betrag Pfennig | 3 (Vorgang 3: 2, Vorgang 4: 1)/–/– | 4 | nein |
| 82 | `reise` | Teilnahme an Hoftag, Romzug, Pilgerfahrt, Gesandtschaft zur Kurie; nur Ankunft am Ziel | haupt: Person, ort: Ziel | Art (1 Hoftag, 2 Romzug, 3 Pilgerfahrt, 4 Kurie) | 2 (Romzug: 1)/–/– | 5 | nein |

### Wirtschaft, Natur, Reich

| Nr. | Schlüssel | Auslöser | Bezüge | Werte | W F/R/X | Rang | P |
|---|---|---|---|---|---|---|---|
| 90 | `missernte` | Ernte eines Jahres: Kreis 1, wenn ein Ort der Familia (Prototyp: der Haushalt) Missernte hat; Kreis 2, wenn mindestens 300 Promille der Orte der Region betroffen sind; je Region und Jahr höchstens ein Eintrag | region (Prototyp: haupt: Haushalt), ort? (bis 5 eigene Orte) | betroffene Orte der Region, davon der Familia, Ertrag der Familia in Scheffel | 2/2/– | 6 | ja |
| 91 | `hungersnot` | Hungersnot in einer Region beginnt bzw. endet | region | Phase (1 Beginn, 2 Ende), verstorbene Personen der Familia | 1/1/– | 2 | nein |
| 92 | `seuche` | Seuche erreicht eine Region bzw. klingt ab | region, ort? | Seuche (Aufzählung), Phase, verstorbene Personen der Familia, Einwohnerverlust der Region in Promille | 1/1/– | 1 | nein |
| 93 | `naturereignis` | Hochwasser, Großbrand, Viehseuche mit Wirkung auf Orte der Familia | ort, region | Art (Aufzählung), Schaden Pfennig | 2/3/– | 7 | nein |
| 99 | `reichsereignis` | Großereignis aus `data/ereignisse` tritt ein (Königswahl, Goldene Bulle, Kurie in Avignon …), tatsächliches Jahr nach der Verschiebung um bis zu ±4 Jahre | ereignis, region? | Abweichung in Jahren gegenüber dem historischen Jahr | –/–/2 | Zeitband | nein |

### Nur Meldung, nie Chronik

Ernte ohne Missernte, Zinszahlung und -eingang, Mahnung, Buße, Änderungen von Ansehen, Gunst und Vertrauen, Preise und
Handel, regelmäßiger Münzverruf, Verwalterberichte, Abreise und Zwischenstationen von Reisen, Baubeginn, angekündigte
Krankheit (ist Zustand der Person), Gerichtsfälle außerhalb der Bedingungen von Art 60, Lehnserneuerungen und
Personenereignisse von KI-Häusern unterhalb des Oberhaupts (die Lebensdaten stehen trotzdem in `PersonState`).

## 5. Zustände und Übergänge

```mermaid
flowchart TD
    A[System im Kern stellt Ereignis fest] --> B{Art im Katalog und<br/>Bedingung für den Kreis erfüllt?}
    B -- nein --> E[nur SimEvent mit Meldungsstufe]
    B -- ja --> C[Chronik-Eintrag anhängen<br/>id, tick, art, kreis, wichtigkeit]
    C --> D[SimEvent ChronikEintrag mit Eintrags-Id]
    D --> E
    E --> F{Meldungsstufe}
    F -- still --> G[nur Anzeige, z. B. Kalender]
    F -- info / hinweis / warnung --> H[Meldungsleiste]
    H -- gelesen oder 30 Spieltage --> I[Meldungsliste im Ringpuffer]
    I -- älter als 365 Spieltage oder mehr als 500 --> J[verworfen]
    C --> K[(Spielstand und Hash)]
    K -- Laden --> L[Meldungsliste aus Chronik der letzten 365 Spieltage<br/>und aktuellen Warnzuständen neu füllen]
    L --> I
```

Ablauf einer Meldung im Frontend: `neu` (Leiste) → `gelesen` oder nach 30 Spieltagen `abgelegt` (Liste) → nach 365
Spieltagen oder bei Überlauf `verworfen`. Chronik-Einträge haben keinen Zustand; sie entstehen und bleiben.

## 6. Mengenschätzung über 150 Jahre

Schätzung für eine lange Kampagne mit mittlerem Verlauf (rund 350 Personen der Blutlinie samt Ehepartnern über fünf
Generationen, fünf bis zehn Linien, rund 100 Rechte im Laufe der Partie, rund zehn Fehden, eine Region mit etwa
15 KI-Häusern). Nicht gemessen; `qa-tester` misst nach Umsetzung (Akzeptanzkriterium 9).

| Bereich | Einträge |
|---|---|
| Familia: Nachfolge, Linien, Erziehung, Geistliche, Schwertleite, Gefangenschaft, Konnubium | ≈ 320 |
| Familia: Rechte, Belehnungen, Eskalationen, Ortsstatus | ≈ 590 |
| Familia: Bau, Verheerung, Stiftung, Bann | ≈ 125 |
| Familia: Gericht | ≈ 210 |
| Familia: Fehde | ≈ 35 |
| Familia: Dienst, Verwalter, Reisen | ≈ 200 |
| Krisen (Missernte, Hunger, Seuche, Natur) | ≈ 35 |
| Region (KI-Häuser) | ≈ 500 |
| Reich | ≈ 25 |
| **Summe, erwartet** | **≈ 2.000** |
| pessimistisch (zwei Regionen, viele Nebenlinien, kriegerische Spielweise), Faktor 3 | ≈ 6.000 |

Geburten, Tode und Heiraten (rund 1.000 Ereignisse in der Familia) sind nicht dabei; sie stehen ohnehin in `PersonState`.

Größe eines Eintrags im kanonischen JSON: etwa 200 Byte (Beispiel:
`{"id":1834,"tick":40210,"art":40,"kreis":1,"wichtigkeit":2,"bezuege":[{"rolle":4,"art":5,"id":118},{"rolle":1,"art":3,"id":7},{"rolle":2,"art":3,"id":12}],"werte":[2,14400,1,6]}`).
JSON dieser Art komprimiert mit gzip etwa 1 : 10.

| Umfang | JSON | gzip | Anteil am Budget ADR 0006 (Datei unter 2 MB, Zustand etwa 5 MB JSON) |
|---|---|---|---|
| Chronik erwartet, 2.000 Einträge | ≈ 0,4 MB | ≈ 40 KB | 2 % der Datei, 8 % des JSON |
| Chronik pessimistisch, 6.000 | ≈ 1,2 MB | ≈ 120 KB | 6 % der Datei, 24 % des JSON |
| Warngrenze, 20.000 | ≈ 4 MB | ≈ 400 KB | 20 % der Datei, JSON verdoppelt sich fast |
| **Vollprotokoll** aller Meldungen (≈ 400 je Spieljahr im Vollausbau: Kalender, Ernten je Ort, Zinsen je Recht, Verwalterberichte, Ansehen, Handel, KI-Region) | ≈ 60.000 Einträge, ≈ 7 MB | ≈ 0,7 MB | 35 % der Datei, JSON mehr als verdoppelt; Schreibbudget 50 ms gefährdet; zehnmal so viele Hash-Werte wie die Chronik |

## 7. Empfehlung zum Vollprotokoll

**Kein Vollprotokoll.** Gründe:

1. **Größe und Laufzeit**: Ein Vollprotokoll wäre allein größer als der gesamte übrige Zustand und verbraucht ein
   Drittel des Dateibudgets, ohne die Simulation zu beeinflussen.
2. **Kein Spielwert**: 60.000 Zeilen liest niemand. Was die Geschichte trägt, steht in der Chronik; was den Spieler
   jetzt betrifft, steht in den Meldungen und im Zustand (offene Pflichten).
3. **Freies Speichern**: Ein Protokoll neben dem Spielstand stimmt nach dem Zurückladen nicht mehr mit der Partie überein
   (verzweigte Verläufe); ein Protokoll im Spielstand vergrößert jeden Stand.
4. **Mehrsprachigkeit**: Ein Protokoll aus Fertigtexten taugt nicht für Englisch; ein strukturiertes Vollprotokoll ist
   eine zweite Chronik mit 30-facher Menge.

Betrachtete Alternativen (Entscheidung E1):

| Option | Bewertung |
|---|---|
| A: Chronik dauerhaft, Meldungen 365 Spieltage im Frontend | **empfohlen** |
| B: zusätzlich optionale Protokolldatei des Frontends (Text, je Partie, nicht im Spielstand, nicht im Hash, Vorgabe aus) | möglich für Fehlersuche und Neugierige; stimmt nach Zurückladen nicht; kann jederzeit nachgerüstet werden, ohne Kern oder Spielstand zu ändern |
| C: Vollprotokoll im Spielstand | abgelehnt (Abschnitt 6) |

## 8. Was der Spieler sieht und tut

### Meldungen

- **Meldungsleiste** am Bildschirmrand: neue Meldungen mit Symbol je Stufe (nicht nur Farbe), Klick öffnet den
  Gegenstand (Ort auf der Karte, Person, Recht) oder die Entscheidung.
- **Meldungsliste**: das letzte Spieljahr (365 Spieltage, bei Normalgeschwindigkeit 12 Minuten Echtzeit), filterbar nach
  Stufe und Ort. Nach dem Laden steht dort der Rückblick aus der Chronik.
- **Anhalten**: bei Wichtigkeit 1 und Warnungen, abschaltbar.

### Familienbuch (im Spiel, jederzeit aufrufbar)

Gestaltung im Buchmalerei-Stil (GDD, Darstellung). Öffnen hält das Spiel an, wenn die Einstellung „Im Familienbuch
anhalten“ an ist (Vorgabe: an).

1. **Stammbaum**: alle Personen der Familia aus `PersonState`, Hauptlinie hervorgehoben, Nebenlinien ein- und
   ausklappbar. Jede Linie trägt die Farbe bzw. das Zeichen ihres aktuellen Standes. Verstorbene Kinder bleiben sichtbar
   (Die Blutlinie ist das Spiel). Klick auf eine Person öffnet ihren Lebenslauf.
2. **Lebenslauf einer Person**: Lebensdaten (abgeleitet) und alle Chronik-Einträge, die auf die Person verweisen,
   chronologisch.
3. **Chronik**: Zeitleiste aller Einträge plus abgeleiteter Lebensdaten. Filter: Kreis (Familia, Region, Reich),
   Wichtigkeit (Vorgabe: 1 und 2; „alles“ zeigt 3), Zeitraum (je Oberhaupt-Amtszeit), Person, Haus, Ort, Recht.
   Eine Fehde lässt sich über die Fehdenummer zusammengefasst aufklappen.
4. **Rechte und Besitz**: aktueller Besitz aus `RechtState`; Klick auf ein Recht zeigt seine Geschichte (alle Einträge
   mit Verweis auf dieses Recht: Erwerb, Belehnungen, Verpfändung, Verlust).
5. **Stand**: Verlauf der Standeswechsel aus der Chronik und darunter, was für den nächsten Standesschritt fehlt (aus
   dem Standessystem, nicht aus der Chronik).
6. **Erbansprüche**: für jedes Recht der Familia die Erbfolge, für fremde Rechte die Ansprüche der Familia (durch Heirat,
   Ganerbschaft); berechnet, nicht gespeichert.

### Endchronik

- Gemalte Doppelseite: oben das Zeitband der Reichsereignisse, darunter der Zeitstrahl mit höchstens 40 Ereignissen
  (Auswahl Regel 24), unten der Stammbaum, dessen Äste je Linie den erreichten Stand zeigen, dazu der Epilogtext (GDD).
- In einer Partie im Chronik-Modus trägt die Endchronik ein Zeichen „wahre Chronik“ (Bedingungen: GDD und offene
  Frage 12).
- Aktion: „Weiterspielen“ (falls möglich), „Familienbuch öffnen“, „Zum Hauptmenü“.

## 9. Designwerte

Eingetragen in `docs/design/werte.md`.

| Wert | Größe | Begründung |
|---|---|---|
| Aufbewahrung Meldungsliste | 365 Spieltage | ein Spieljahr = 12 Minuten Echtzeit; deckt einen Zinszyklus und eine Ernte ab |
| Höchstzahl Meldungsliste | 500 Meldungen | Schutz gegen Meldungsfluten (KI-Region, Fehden); mehr liest niemand |
| Sichtbarkeit in der Meldungsleiste | höchstens 30 Spieltage (≈ 1 Minute Echtzeit) | Leiste bleibt kurz; alles bleibt in der Liste |
| Rückblick nach dem Laden | Chronik-Einträge der letzten 365 Spieltage | gleiche Spanne wie die Meldungsliste |
| Endchronik, Ereignisse im Zeitstrahl | höchstens 40 | lesbar auf einer gemalten Doppelseite; etwa 8 je Generation |
| Endchronik, Zusatzereignisse je Amtszeit | höchstens 6 | jede Generation ist vertreten, auch eine ereignisreiche verdrängt die anderen nicht |
| Verweise je Eintrag | höchstens 6 | größter Bedarf im Katalog: Missernte mit Region und 5 Orten |
| Werte je Eintrag | höchstens 4 | größter Bedarf im Katalog: Rechtsübergang mit Anteil als Bruch (40), Seuche (92) |
| Berufungsfrist | 42 Spieltage | sechs Wochen; Zeit für die Reise zum Lehnsherrn |
| Missernte, Schwelle für Regionseintrag | 300 Promille der Orte der Region | einzelne Missernten sind Alltag, regionale prägen ein Jahr |
| Chronik, erwarteter Umfang | ≈ 2.000 Einträge in 150 Jahren | Schätzung Abschnitt 6 |
| Chronik, Warngrenze im Test | 20.000 Einträge | darüber stimmt eine Eintragsregel nicht (Flut) |
| Anhalten bei wichtigen Ereignissen | Vorgabe an | Echtzeit: Wichtiges darf nicht unbemerkt vorbeiziehen |
| Anhalten im Familienbuch | Vorgabe an | Lesen kostet sonst Lebenszeit |

## 10. Prototyp und später

**Prototyp (Engine-Test, nach T13 Spielstände):**

1. `SimState.Chronik`, `NaechsteChronikId`, Eintragsformat nach Regel 1 bis 10, in `Write`/`Read` und Hash
   (ersetzt den Platzhalter aus ADR 0006, Umsetzungsliste Nr. 5).
2. Drei Arten mit dem vorhandenen `Household`: `partie-beginn` (1), `pflicht-eskalation` nur Klage (42),
   `missernte` (90). Verweise auf den Haushalt über `RefKind.Haushalt`.
3. Event `ChronikEintrag`.
4. Im Frontend (sofern T04 Meldungen anzeigt): Meldungsliste als Ringpuffer nach Regel 17; Rückblick nach dem Laden
   nach Regel 20. Familienbuch und Endchronik entfallen im Prototyp.
5. Test mit künstlich erzeugten 20.000 Einträgen für Größe und Speicherzeit.

**Erste Version (mit den jeweiligen Systemen):** alle Arten des Katalogs, sobald das zugehörige System existiert;
abgeleitete Lebensdaten aus `PersonState`; Familienbuch mit allen sechs Ansichten; Endchronik; DE/EN-Vorlagen.

**Später:** Datierung nach Festkalender in den Texten (offene Frage 22), Export der Endchronik als Bild, Markieren eigener
Einträge für die Endchronik durch den Spieler (Entscheidung E5), optionale Protokolldatei (Option B, falls gewünscht).

## 11. Akzeptanzkriterien

1. `SimState.Chronik` und `NaechsteChronikId` stehen in `Write`; ein zusätzlicher Eintrag ändert `ComputeHash()`;
   Speichern und Laden ergeben dieselbe Chronik und denselben Hash (Roundtrip nach ADR 0006, Abschnitt 9).
2. Zwei Läufe mit gleichem Seed und gleichen Befehlen erzeugen nach 150 Jahren byte-gleiche Chronik-Abschnitte im
   unkomprimierten Spielstand.
3. Die Chronik ist nach `id` streng aufsteigend sortiert, `tick` ist nicht fallend und nie größer als der aktuelle Tick,
   `kreis` ∈ {1, 2, 3}, `wichtigkeit` ∈ {1, 2, 3}, höchstens 6 Verweise, höchstens 4 Werte.
4. Jeder Eintrag hat die Pflichtverweise und Pflichtwerte seiner Art; jeder Verweis zeigt auf ein Objekt, das im Zustand
   bzw. Katalog existiert (auch nach 150 Jahren).
5. **Rückwirkungsfreiheit**: Zustand `s` und Kopie `s'` mit geleerter Chronik laufen 10 Jahre mit denselben Befehlen;
   danach sind alle Teile außer der Chronik (und `NaechsteChronikId`) gleich.
6. `Events` und Meldungen stehen nicht im Spielstand; nach dem Laden ist `Events` leer.
7. Prototyp: Der T02-Harness erzeugt genau einen `partie-beginn` mit Tick 0, je Missernte-Jahr genau einen `missernte`
   und je Klage genau einen `pflicht-eskalation` mit Stufe 3; Mahnung und Buße erzeugen keinen Eintrag.
8. Zu jedem Chronik-Eintrag gibt es im selben Tick ein Event `ChronikEintrag` mit dessen Id.
9. Größe: Ein Zustand mit 20.000 künstlichen Einträgen bleibt im Budget von ADR 0006 (Datei unter 2 MB, Schreiben unter
   50 ms, Laden unter 150 ms); gemessene Werte stehen in `docs/qa/`. Nach dem 150-Jahre-Harness mit allen vorhandenen
   Systemen liegt die Chronik unter 20.000 Einträgen.
10. Für jeden Wert von `ChronikArt` gibt es eine deutsche und eine englische Textvorlage (Test vergleicht Aufzählung und
    Übersetzungsschlüssel).
11. `EndchronikAuswahl` liefert höchstens 40 Einträge (außer die Pflichtmenge ist größer), enthält die ganze Pflichtmenge,
    je Amtszeit höchstens 6 Zusatzeinträge, und liefert bei gleichem Zustand immer dieselbe Liste.
12. Frontend: Die Meldungsliste enthält nie mehr als 500 Meldungen und keine, die älter als 365 Spieltage ist; nach dem
    Laden enthält sie die Chronik-Einträge der Kreise 1 und 2 der letzten 365 Spieltage.

## 12. Entscheidungen für den Menschen

| Nr. | Frage | Empfehlung |
|---|---|---|
| E1 | Vollprotokoll: A (keins), B (optionale Protokolldatei, nicht im Spielstand) oder C (im Spielstand)? | A; B bei Bedarf später |
| E2 | Kreis Region: wichtige Ereignisse der KI-Häuser der eigenen Region festhalten (≈ 500 Einträge) oder nur Familia? | festhalten: Rivalen und Lehnsherren gehören zur Geschichte, die Endchronik zeigt sie aber nicht |
| E3 | Geburt, Tod, Heirat aus `PersonState` ableiten statt als Chronik-Einträge doppelt speichern? | ableiten (halbiert die Chronik, eine Tatsache an einem Ort) |
| E4 | Aufbewahrung der Meldungen: ein Spieljahr (12 Minuten Echtzeit), höchstens 500? | ja |
| E5 | Endchronik vollautomatisch (Regel 24) oder darf der Spieler Einträge für die Endchronik markieren (wäre ein Befehl und Zustand)? | automatisch in der ersten Version, Markieren später |

## 13. Offene Fragen

In `docs/design/offene-fragen.md` eingetragen (Nr. 19 bis 22):

- 19: Werden Nebenlinien als eigene Häuser geführt? Stammbaum, Kreis-Regel 11 und Endchronik setzen „Linie = Haus“ voraus.
- 20: Dürfen verstorbene Personen entfernter Häuser je aus dem Zustand entfernt werden? Regel 8 verbietet das für alle,
  auf die die Chronik verweist.
- 21: Verweisarten der Chronik: beantwortet am 30.12.2026, siehe Regel 4 und „Berufung“ in Abschnitt 4.
- 22 (an `historiker`): Wie wurde in Adelsfamilien 1250–1400 Familiengeschichte festgehalten (Urkunden und Kopiare,
  Nekrologe und Memorienbücher der Hausklöster, Annalen, Geschlechterbücher)? Welche Gattung eignet sich als Rahmen für
  das Familienbuch, und sollen Chronik-Texte nach dem Festkalender datieren („am Tag nach Martini 1262“)?
