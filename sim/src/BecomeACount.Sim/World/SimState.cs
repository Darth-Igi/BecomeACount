using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Events;
using BecomeACount.Sim.Persistence;

namespace BecomeACount.Sim.World;

/// <summary>
/// Platzhalter-Haushalt für den Prototyp. Alle Mengen sind Ganzzahlen:
/// Geld in Pfennig, Getreide in Scheffel, Land in Morgen.
/// </summary>
public sealed class Household
{
    /// <summary>Id des Haushalts.</summary>
    public required int Id { get; init; }
    /// <summary>Anzeigename.</summary>
    public required string Name { get; init; }
    /// <summary>Bargeld in Pfennig.</summary>
    public long Pfennig { get; set; }
    /// <summary>Getreidevorrat in Scheffel.</summary>
    public long GetreideScheffel { get; set; }
    /// <summary>Land in Morgen.</summary>
    public int Morgen { get; set; }
    /// <summary>Köpfe im Haushalt.</summary>
    public int Koepfe { get; set; }
    /// <summary>Zins an den Herrn zu Martini, in Pfennig.</summary>
    public long ZinsPfennig { get; set; }
    /// <summary>Anzahl unbezahlter Zinsen.</summary>
    public int UnbezahlteZinsen { get; set; }
    /// <summary>Aktuelle Mahnstufe des offenen Zinses.</summary>
    public Mahnstufe Mahnstufe { get; set; }
    /// <summary>Offene Schuld in Pfennig (Zins samt Bußen).</summary>
    public long SchuldPfennig { get; set; }
    /// <summary>Tick, an dem die aktuelle Frist endet; 0 wenn keine läuft.</summary>
    public long FristEndeTick { get; set; }

    /// <summary>Schreibt die Felder (Hash und Spielstand).</summary>
    public void Write(IStateWriter w)
    {
        w.Int("id", Id);
        w.String("name", Name);
        w.Int("pfennig", Pfennig);
        w.Int("getreideScheffel", GetreideScheffel);
        w.Int("morgen", Morgen);
        w.Int("koepfe", Koepfe);
        w.Int("zinsPfennig", ZinsPfennig);
        w.Int("unbezahlteZinsen", UnbezahlteZinsen);
        w.Enum("mahnstufe", Mahnstufe);
        w.Int("schuldPfennig", SchuldPfennig);
        w.Int("fristEndeTick", FristEndeTick);
    }

    /// <summary>Liest die Felder.</summary>
    public static Household Read(IStateReader r) => new()
    {
        Id = r.Int32("id"),
        Name = r.String("name"),
        Pfennig = r.Int("pfennig"),
        GetreideScheffel = r.Int("getreideScheffel"),
        Morgen = r.Int32("morgen"),
        Koepfe = r.Int32("koepfe"),
        ZinsPfennig = r.Int("zinsPfennig"),
        UnbezahlteZinsen = r.Int32("unbezahlteZinsen"),
        Mahnstufe = r.Enum<Mahnstufe>("mahnstufe"),
        SchuldPfennig = r.Int("schuldPfennig"),
        FristEndeTick = r.Int("fristEndeTick"),
    };
}

/// <summary>
/// Platzhalter für einen dauerhaften, strukturierten Chronik-Eintrag (Familienbuch, Endchronik). Die Ausgestaltung
/// ist offene Frage 13 und ein eigener Entwurf (docs/design/chronik.md); bisher legt kein System Einträge an.
/// </summary>
public sealed record ChronikEintrag(long Id, long Tick, int Typ, long Wert)
{
    /// <summary>Schreibt die Felder (Hash und Spielstand).</summary>
    public void Write(IStateWriter w)
    {
        w.Int("id", Id);
        w.Int("tick", Tick);
        w.Int("typ", Typ);
        w.Int("wert", Wert);
    }

    /// <summary>Liest die Felder.</summary>
    public static ChronikEintrag Read(IStateReader r) => new(r.Int("id"), r.Int("tick"), r.Int32("typ"), r.Int("wert"));
}

/// <summary>
/// Gesamter Simulationszustand. <see cref="Write"/> ist die einzige Feldliste: Sie dient der Prüfsumme und dem Spielstand
/// (ADR 0006). Neue Zustandsfelder gehören in <see cref="Write"/> und <see cref="Read"/>; dann <c>SaveFormat.Version</c> erhöhen.
/// </summary>
public sealed class SimState
{
    /// <summary>Höchstzahl der Debug-Zeilen in <see cref="Log"/> (Designwert, docs/design/werte.md).</summary>
    public const int LogMaxZeilen = 1000;

    private readonly List<string> _log = new();

    /// <summary>Aktuelles Spieldatum.</summary>
    public required GameDate Date { get; set; }
    /// <summary>Zufallsgenerator der Partie.</summary>
    public required DeterministicRandom Random { get; init; }
    /// <summary>Anzahl simulierter Tage seit Spielstart.</summary>
    public long Tick { get; set; }
    /// <summary>Haushalte, immer nach Id sortiert halten.</summary>
    public List<Household> Households { get; } = new();
    /// <summary>
    /// Debug-Ausgabe der letzten <see cref="LogMaxZeilen"/> Zeilen. Kein Spielinhalt: nicht im Hash, nicht im Spielstand,
    /// kein System liest sie (ADR 0006).
    /// </summary>
    public IReadOnlyList<string> Log => _log;
    /// <summary>Ereignisse des zuletzt simulierten Tages (wird zu Beginn jedes Schritts geleert; nicht im Spielstand).</summary>
    public List<SimEvent> Events { get; } = new();
    /// <summary>Nächste fortlaufende Ereignis-Id.</summary>
    public long NextEventId { get; set; } = 1;
    /// <summary>Prüfsumme des geladenen Inhaltskatalogs (0 = keine Inhaltsdaten); siehe ADR 0004.</summary>
    public ulong ContentHash { get; set; }

    /// <summary>Befehlswarteschlange, immer sortiert nach (Tick, Sequenz, Einreihungsnummer); ADR 0006, Abschnitt 4.</summary>
    public List<QueuedCommand> PendingCommands { get; } = new();
    /// <summary>Nächste Einreihungsnummer für Befehle.</summary>
    public long NextCommandSerial { get; set; } = 1;
    /// <summary>Dauerhafte Chronik (Platzhalter, leer; offene Frage 13).</summary>
    public List<ChronikEintrag> Chronik { get; } = new();

    // ---- Zustand aus Inhaltsdaten (StartStateBuilder, ADR 0004) ----
    /// <summary>Seed der Partie (Partie-Einstellung, ADR 0006).</summary>
    public ulong Seed { get; set; }
    /// <summary>Startjahr der Partie.</summary>
    public int Startjahr { get; set; }
    /// <summary>Heimatort der Familia (0 = keiner).</summary>
    public OrtId Heimatort { get; set; }
    /// <summary>Orte, Index = Id - 1, nach Id sortiert.</summary>
    public List<OrtState> Orte { get; } = new();
    /// <summary>Häuser, Index = Id - 1.</summary>
    public List<HausState> Haeuser { get; } = new();
    /// <summary>Personen (lebend und tot), Index = Id - 1; geborene Personen werden angehängt.</summary>
    public List<PersonState> Personen { get; } = new();
    /// <summary>Rechte, Index = Id - 1; neue Rechte werden angehängt.</summary>
    public List<RechtState> Rechte { get; } = new();
    /// <summary>Nächste freie Orts-Id.</summary>
    public int NextOrtId { get; set; } = 1;
    /// <summary>Nächste freie Haus-Id.</summary>
    public int NextHausId { get; set; } = 1;
    /// <summary>Nächste freie Personen-Id (für Geburten).</summary>
    public int NextPersonId { get; set; } = 1;
    /// <summary>Nächste freie Rechts-Id.</summary>
    public int NextRechtId { get; set; } = 1;
    /// <summary>Nächste Erzeugungsnummer für im Spiel entstehende Personen (Schlüssel <c>person-*n</c>).</summary>
    public int NextPersonErzeugung { get; set; } = 1;
    /// <summary>Nächste Erzeugungsnummer für im Spiel entstehende Rechte (Schlüssel <c>recht-*n</c>).</summary>
    public int NextRechtErzeugung { get; set; } = 1;

    /// <summary>Ereignis für den aktuellen Tag anlegen.</summary>
    public void Emit(SimEventType type, int householdId = 0, long value = 0) =>
        Events.Add(new SimEvent(NextEventId++, Tick, Date, type, householdId, value));

    /// <summary>Debug-Zeile anfügen; ältere Zeilen über <see cref="LogMaxZeilen"/> fallen weg.</summary>
    public void AddLog(string line)
    {
        _log.Add(line);
        if (_log.Count > LogMaxZeilen) _log.RemoveAt(0);
    }

    /// <summary>Reserviert Id und Erzeugungsnummer für eine im Spiel entstehende Person.</summary>
    public (PersonId Id, int Erzeugung) ReservePerson() => (new PersonId(NextPersonId++), NextPersonErzeugung++);

    /// <summary>Reserviert Id und Erzeugungsnummer für ein im Spiel entstehendes Recht.</summary>
    public (RechtId Id, int Erzeugung) ReserveRecht() => (new RechtId(NextRechtId++), NextRechtErzeugung++);

    /// <summary>Die Liste selbst, wenn sie schon streng nach Id aufsteigt (Regelfall, spart das Sortieren), sonst stabil nach Id sortiert.</summary>
    private static IEnumerable<T> InIdOrdnung<T>(List<T> list, Func<T, long> id)
    {
        for (int i = 1; i < list.Count; i++)
            if (id(list[i - 1]) >= id(list[i])) return list.OrderBy(id);
        return list;
    }

    /// <summary>Prüfsumme über genau die Felder von <see cref="Write"/>.</summary>
    public ulong ComputeHash()
    {
        var h = new StateHasher();
        Write(h);
        return h.Value;
    }

    /// <summary>
    /// Die eine Feldliste (ADR 0006). Reihenfolge = Reihenfolge der Aufrufe; Listen nach Id bzw. nach
    /// (Tick, Sequenz, Nummer) sortiert. Was hier nicht steht, steht in <see cref="StateSchema.Ausgenommen"/>.
    /// </summary>
    public void Write(IStateWriter w)
    {
        w.BeginObject("partie");
        w.UInt("seed", Seed);
        w.Int("startjahr", Startjahr);
        w.UInt("contentHash", ContentHash);
        w.Ref("heimatort", RefKind.Ort, Heimatort.Value);
        w.EndObject();

        w.Int("tick", Tick);
        w.BeginObject("datum");
        w.Int("jahr", Date.Year);
        w.Int("tagImJahr", Date.DayOfYear);
        w.EndObject();
        w.UInt("zufall", Random.State);
        w.Int("naechsteEreignisId", NextEventId);
        w.Int("naechsteBefehlsnummer", NextCommandSerial);
        w.Int("naechsteOrtId", NextOrtId);
        w.Int("naechsteHausId", NextHausId);
        w.Int("naechstePersonId", NextPersonId);
        w.Int("naechsteRechtId", NextRechtId);
        w.Int("naechstePersonErzeugung", NextPersonErzeugung);
        w.Int("naechsteRechtErzeugung", NextRechtErzeugung);

        w.BeginList("befehle", PendingCommands.Count);
        foreach (var q in PendingCommands.OrderBy(q => q.Command.ExecuteAtTick).ThenBy(q => q.Command.Sequence).ThenBy(q => q.Serial))
        {
            w.BeginObject("");
            w.Int("nummer", q.Serial);
            CommandCodec.Write(w, q.Command);
            w.EndObject();
        }
        w.EndList();

        w.BeginList("haushalte", Households.Count);
        foreach (var x in InIdOrdnung(Households, x => x.Id)) { w.BeginObject(""); x.Write(w); w.EndObject(); }
        w.EndList();
        w.BeginList("orte", Orte.Count);
        foreach (var x in InIdOrdnung(Orte, x => x.Id.Value)) { w.BeginObject(""); x.Write(w); w.EndObject(); }
        w.EndList();
        w.BeginList("haeuser", Haeuser.Count);
        foreach (var x in InIdOrdnung(Haeuser, x => x.Id.Value)) { w.BeginObject(""); x.Write(w); w.EndObject(); }
        w.EndList();
        w.BeginList("personen", Personen.Count);
        foreach (var x in InIdOrdnung(Personen, x => x.Id.Value)) { w.BeginObject(""); x.Write(w); w.EndObject(); }
        w.EndList();
        w.BeginList("rechte", Rechte.Count);
        foreach (var x in InIdOrdnung(Rechte, x => x.Id.Value)) { w.BeginObject(""); x.Write(w); w.EndObject(); }
        w.EndList();

        w.BeginList("chronik", Chronik.Count);
        foreach (var x in InIdOrdnung(Chronik, x => x.Id)) { w.BeginObject(""); x.Write(w); w.EndObject(); }
        w.EndList();
    }

    /// <summary>
    /// Liest den Zustand und prüft die Konsistenz (L040). Verweise prüft der Aufrufer gegen <see cref="JsonStateReader.Refs"/>
    /// (<see cref="ValidateRefs"/>). <paramref name="catalog"/> ist null nur für Zustände ohne Inhaltsdaten.
    /// </summary>
    public static SimState Read(IStateReader r, ContentCatalog? catalog)
    {
        var partie = r.Object("partie");
        ulong seed = partie.UInt("seed");
        int startjahr = partie.Int32("startjahr");
        ulong contentHash = partie.UInt("contentHash");
        int heimat = partie.Ref("heimatort", RefKind.Ort);

        long tick = r.Int("tick");
        var datum = r.Object("datum");
        int jahr = datum.Int32("jahr");
        int tag = datum.Int32("tagImJahr");
        if (tag < 1 || tag > GameDate.DaysPerYear)
            throw new SaveException("L010", "$.zustand.datum.tagImJahr", $"tagImJahr {tag} liegt außerhalb von 1 bis {GameDate.DaysPerYear}.");

        var s = new SimState
        {
            Date = new GameDate(jahr, tag),
            Random = DeterministicRandom.FromState(r.UInt("zufall")),
            Tick = tick,
            Seed = seed,
            Startjahr = startjahr,
            ContentHash = contentHash,
            Heimatort = new OrtId(heimat),
            NextEventId = r.Int("naechsteEreignisId"),
            NextCommandSerial = r.Int("naechsteBefehlsnummer"),
            NextOrtId = r.Int32("naechsteOrtId"),
            NextHausId = r.Int32("naechsteHausId"),
            NextPersonId = r.Int32("naechstePersonId"),
            NextRechtId = r.Int32("naechsteRechtId"),
            NextPersonErzeugung = r.Int32("naechstePersonErzeugung"),
            NextRechtErzeugung = r.Int32("naechsteRechtErzeugung"),
        };
        foreach (var e in r.List("befehle"))
        {
            long nummer = e.Int("nummer");
            s.PendingCommands.Add(new QueuedCommand(nummer, CommandCodec.Read(e)));
        }
        foreach (var e in r.List("haushalte")) s.Households.Add(Household.Read(e));
        foreach (var e in r.List("orte")) s.Orte.Add(OrtState.Read(e));
        foreach (var e in r.List("haeuser")) s.Haeuser.Add(HausState.Read(e));
        foreach (var e in r.List("personen")) s.Personen.Add(PersonState.Read(e));
        foreach (var e in r.List("rechte")) s.Rechte.Add(RechtState.Read(e));
        foreach (var e in r.List("chronik")) s.Chronik.Add(ChronikEintrag.Read(e));
        s.ValidateConsistency(catalog);
        return s;
    }

    private static SaveException Inkonsistent(string path, string text) => new("L040", path, text);

    private static void CheckIds<T>(string path, IReadOnlyList<T> list, Func<T, int> id, bool contiguous)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int v = id(list[i]);
            if (contiguous ? v != i + 1 : (v < 1 || (i > 0 && v <= id(list[i - 1]))))
                throw Inkonsistent($"{path}[{i}]", $"{path}: Id {v} an Stelle {i} (erwartet: {(contiguous ? "fortlaufend ab 1, Index = Id - 1" : "aufsteigend, größer 0")}).");
        }
    }

    /// <summary>Prüft Gleichlauf von Datum und Tick, Sortierung der Listen, Zähler und Befehle (L040).</summary>
    public void ValidateConsistency(ContentCatalog? catalog)
    {
        const string z = "$.zustand";
        if (Tick < 0) throw Inkonsistent($"{z}.tick", $"tick {Tick} ist negativ.");
        if (Startjahr > 0)
        {
            var erwartet = new GameDate(Startjahr + (int)(Tick / GameDate.DaysPerYear), (int)(Tick % GameDate.DaysPerYear) + 1);
            if (erwartet != Date)
                throw Inkonsistent($"{z}.datum", $"datum {Date} passt nicht zu tick {Tick} und Startjahr {Startjahr} (erwartet {erwartet}).");
        }

        CheckIds($"{z}.haushalte", Households, x => x.Id, contiguous: false);
        CheckIds($"{z}.orte", Orte, x => x.Id.Value, contiguous: true);
        CheckIds($"{z}.haeuser", Haeuser, x => x.Id.Value, contiguous: true);
        CheckIds($"{z}.personen", Personen, x => x.Id.Value, contiguous: true);
        CheckIds($"{z}.rechte", Rechte, x => x.Id.Value, contiguous: true);
        CheckIds($"{z}.chronik", Chronik, x => (int)x.Id, contiguous: false);

        if (NextEventId < 1) throw Inkonsistent($"{z}.naechsteEreignisId", "Ereigniszähler kleiner 1.");
        if (NextCommandSerial < 1) throw Inkonsistent($"{z}.naechsteBefehlsnummer", "Befehlszähler kleiner 1.");
        if (NextOrtId < Orte.Count + 1) throw Inkonsistent($"{z}.naechsteOrtId", $"Zähler {NextOrtId} kleiner als höchste vergebene Id + 1.");
        if (NextHausId < Haeuser.Count + 1) throw Inkonsistent($"{z}.naechsteHausId", $"Zähler {NextHausId} kleiner als höchste vergebene Id + 1.");
        if (NextPersonId < Personen.Count + 1) throw Inkonsistent($"{z}.naechstePersonId", $"Zähler {NextPersonId} kleiner als höchste vergebene Id + 1.");
        if (NextRechtId < Rechte.Count + 1) throw Inkonsistent($"{z}.naechsteRechtId", $"Zähler {NextRechtId} kleiner als höchste vergebene Id + 1.");

        int letztePerson = 0;
        for (int i = 0; i < Personen.Count; i++)
        {
            int e = Personen[i].Erzeugung;
            if (e == 0) continue;
            if (e <= letztePerson || e >= NextPersonErzeugung)
                throw Inkonsistent($"{z}.personen[{i}].erzeugung", $"Erzeugungsnummer {e} nicht aufsteigend oder nicht kleiner als der Zähler {NextPersonErzeugung}.");
            letztePerson = e;
        }
        int letztesRecht = 0;
        for (int i = 0; i < Rechte.Count; i++)
        {
            int e = Rechte[i].Erzeugung;
            if (e == 0) continue;
            if (e <= letztesRecht || e >= NextRechtErzeugung)
                throw Inkonsistent($"{z}.rechte[{i}].erzeugung", $"Erzeugungsnummer {e} nicht aufsteigend oder nicht kleiner als der Zähler {NextRechtErzeugung}.");
            letztesRecht = e;
        }

        for (int i = 0; i < PendingCommands.Count; i++)
        {
            var q = PendingCommands[i];
            string p = $"{z}.befehle[{i}]";
            if (q.Command.ExecuteAtTick < Tick) throw Inkonsistent(p, $"Befehl {q.Serial} liegt in der Vergangenheit (tick {q.Command.ExecuteAtTick} < {Tick}).");
            if (q.Serial < 1 || q.Serial >= NextCommandSerial) throw Inkonsistent(p, $"Einreihungsnummer {q.Serial} nicht kleiner als der Zähler {NextCommandSerial}.");
            if (i > 0)
            {
                var v = PendingCommands[i - 1];
                int c = v.Command.ExecuteAtTick.CompareTo(q.Command.ExecuteAtTick);
                if (c == 0) c = v.Command.Sequence.CompareTo(q.Command.Sequence);
                if (c == 0) c = v.Serial.CompareTo(q.Serial);
                if (c >= 0) throw Inkonsistent(p, "Befehle nicht nach (Tick, Sequenz, Nummer) sortiert oder Nummer doppelt.");
            }
        }

        if (catalog is not null && ContentHash == catalog.ContentHash)
        {
            if (Orte.Count != catalog.Orte.Length || Haeuser.Count != catalog.Haeuser.Length)
                throw new SaveException("L031", z, "Anzahl der Orte oder Häuser passt nicht zum Katalog desselben ContentHash.");
            if (Personen.Count < catalog.Personen.Length || Rechte.Count < catalog.Rechte.Length)
                throw new SaveException("L031", z, "Weniger Personen oder Rechte als im Katalog desselben ContentHash.");
        }
    }

    /// <summary>Prüft gelesene Verweise gegen die Objektlisten (L031).</summary>
    public void ValidateRefs(IEnumerable<ReadRef> refs)
    {
        foreach (var rf in refs)
        {
            var (kind, id) = (rf.Kind, rf.Id);
            if (id == 0) continue;
            bool ok = kind switch
            {
                RefKind.Ort => id <= Orte.Count,
                RefKind.Haus => id <= Haeuser.Count,
                RefKind.Person => id <= Personen.Count,
                RefKind.Recht => id <= Rechte.Count,
                RefKind.Haushalt => Households.Any(h => h.Id == id),
                _ => false,
            };
            if (!ok) throw new SaveException("L031", rf.Path, $"{rf.Path}: Verweis {id} (Art {kind}) zeigt auf kein Objekt.");
        }
    }
}
