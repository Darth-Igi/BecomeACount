using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Events;
using BecomeACount.Sim.World;

namespace BecomeACount.Sim;

/// <summary>
/// Einstiegspunkt der Simulation. Kennt keine Engine, keine Uhrzeit und keinen Zufall
/// außer <see cref="DeterministicRandom"/>. Das Godot-Frontend ruft <see cref="Step"/>
/// so oft auf, wie es die eingestellte Spielgeschwindigkeit verlangt.
/// Hält außer <see cref="State"/> und der Katalogreferenz keinen veränderlichen Zustand (ADR 0006).
/// </summary>
public sealed class Simulation
{
    /// <summary>Der gesamte Spielzustand.</summary>
    public SimState State { get; }

    /// <summary>Geladener Inhaltskatalog (unveränderlich, nicht im Spielstand); null beim Prototyp ohne Inhalte.</summary>
    public ContentCatalog? Catalog { get; }

    /// <summary>Läuft gerade <see cref="Step"/>? Gespeichert wird nur zwischen zwei Schritten (ADR 0006).</summary>
    public bool IsStepping { get; private set; }

    /// <summary>Neue Simulation über einem Zustand.</summary>
    public Simulation(SimState state, ContentCatalog? catalog = null)
    {
        State = state;
        Catalog = catalog;
    }

    /// <summary>Platzhalter-Startzustand für den Prototyp (Start 1250, ein Bauernhaushalt).</summary>
    public static Simulation CreatePrototype(ulong seed)
    {
        const int prototypStartjahr = 1250;
        var state = new SimState
        {
            Date = GameDate.Start(prototypStartjahr),
            Random = new DeterministicRandom(seed),
            Seed = seed,
            Startjahr = prototypStartjahr,
        };
        state.Households.Add(new Household
        {
            Id = 1,
            Name = "Familia des Spielers",
            Pfennig = 240,
            GetreideScheffel = 40,
            Morgen = 30,
            Koepfe = 6,
            ZinsPfennig = 60,
        });
        return new Simulation(state);
    }

    /// <summary>Reiht einen Befehl ein; die Warteschlange bleibt nach (Tick, Sequenz, Einreihungsnummer) sortiert.</summary>
    public void Enqueue(ICommand command)
    {
        if (command.ExecuteAtTick < State.Tick)
            throw new InvalidOperationException("Befehl liegt in der Vergangenheit.");
        CommandCodec.KeyOf(command);   // nicht speicherbare Befehle schon beim Einreihen ablehnen
        var queue = State.PendingCommands;
        var entry = new QueuedCommand(State.NextCommandSerial++, command);
        int i = queue.Count;
        while (i > 0 && Vor(entry.Command, queue[i - 1].Command)) i--;   // die Nummer wächst: gleiche Schlüssel bleiben in Einreihungsreihenfolge
        queue.Insert(i, entry);
    }

    private static bool Vor(ICommand a, ICommand b) =>
        a.ExecuteAtTick != b.ExecuteAtTick ? a.ExecuteAtTick < b.ExecuteAtTick : a.Sequence < b.Sequence;

    /// <summary>
    /// Ereignisse des zuletzt simulierten Tages in stabiler Reihenfolge (nach Id).
    /// Das Frontend ruft dies nach jedem <see cref="Step"/> ab; jedes Ereignis erscheint genau einmal.
    /// </summary>
    public IReadOnlyList<SimEvent> LastEvents => State.Events;

    /// <summary>Einen Spieltag simulieren.</summary>
    public void Step()
    {
        IsStepping = true;
        try
        {
            State.Events.Clear();
            var queue = State.PendingCommands;
            while (queue.Count > 0 && queue[0].Command.ExecuteAtTick <= State.Tick)
            {
                queue[0].Command.Apply(State);
                queue.RemoveAt(0);
            }

            KalenderEreignisse();

            foreach (var household in State.Households.OrderBy(h => h.Id))
            {
                Verbrauch(household);
                if (State.Date.DayOfYear == GameDate.Michaelis) Ernte(household);
                if (State.Date.DayOfYear == GameDate.Martini) Zinstermin(household);
                Mahnwesen(household);
            }

            State.Date = State.Date.NextDay();
            State.Tick++;
        }
        finally { IsStepping = false; }
    }

    /// <summary>Mehrere Spieltage simulieren.</summary>
    public void StepDays(int days)
    {
        for (int i = 0; i < days; i++) Step();
    }

    private void KalenderEreignisse()
    {
        int day = State.Date.DayOfYear;
        if (day == 1) State.Emit(SimEventType.Neujahr);
        var (month, dom) = State.Date.ToMonthDay();
        if (dom == 1 && month is 3 or 6 or 9 or 12)
            State.Emit(SimEventType.JahreszeitBeginn, 0, (long)State.Date.Season);
        if (day == GameDate.Walpurgis) State.Emit(SimEventType.TerminWalpurgis);
        if (day == GameDate.Michaelis) State.Emit(SimEventType.TerminMichaelis);
        if (day == GameDate.Martini) State.Emit(SimEventType.TerminMartini);
    }

    // Designwerte, keine Quellenwerte. Ausgearbeitet werden sie in docs/design/.
    private const int VerbrauchTageJeScheffelUndKopf = 30;

    private void Verbrauch(Household household)
    {
        // Pro Kopf ein Scheffel je 30 Tage, als ganzzahlige Rate.
        if (State.Tick % VerbrauchTageJeScheffelUndKopf == 0)
            household.GetreideScheffel = Math.Max(0, household.GetreideScheffel - household.Koepfe);
    }

    private void Ernte(Household household)
    {
        // Ertrag je Morgen in Scheffel: normal 2-4, bei Missernte (100 Promille = 10 %) 0-1.
        bool missernte = State.Random.ChancePromille(100);
        int jeMorgen = missernte ? State.Random.NextInt(0, 2) : State.Random.NextInt(2, 5);
        long ertrag = (long)household.Morgen * jeMorgen;
        household.GetreideScheffel += ertrag;
        State.Emit(SimEventType.ErnteEingefahren, household.Id, ertrag);
        State.AddLog($"{State.Date}: Ernte {ertrag} Scheffel{(missernte ? " (Missernte)" : "")}.");
    }

    private void Zinstermin(Household household)
    {
        State.Emit(SimEventType.ZinsterminFaellig, household.Id, household.ZinsPfennig);
        if (household.Mahnstufe != Mahnstufe.Keine)
        {
            // Offene Schuld läuft bereits: neuer Zins kommt dazu, Stufe und Frist bleiben.
            household.SchuldPfennig += household.ZinsPfennig;
            household.UnbezahlteZinsen++;
            State.AddLog($"{State.Date}: Zins zu Martini zur offenen Schuld addiert.");
        }
        else if (household.Pfennig >= household.ZinsPfennig)
        {
            household.Pfennig -= household.ZinsPfennig;
            State.Emit(SimEventType.ZinsBezahlt, household.Id, household.ZinsPfennig);
            State.AddLog($"{State.Date}: Zins zu Martini bezahlt.");
        }
        else
        {
            household.UnbezahlteZinsen++;
            household.SchuldPfennig = household.ZinsPfennig;
            household.Mahnstufe = Mahnstufe.Mahnung;
            household.FristEndeTick = State.Tick + MahnWerte.MahnfristTage;
            State.Emit(SimEventType.Mahnung, household.Id, household.SchuldPfennig);
            State.AddLog($"{State.Date}: Zins nicht bezahlt (Mahnstufe {household.UnbezahlteZinsen}).");
        }
    }

    /// <summary>Nachzahlung und Eskalation Mahnung → Buße → Klage (Platzhalter-Logik).</summary>
    private void Mahnwesen(Household household)
    {
        if (household.Mahnstufe == Mahnstufe.Keine) return;

        if (household.Pfennig >= household.SchuldPfennig)
        {
            household.Pfennig -= household.SchuldPfennig;
            State.Emit(SimEventType.ZinsNachgezahlt, household.Id, household.SchuldPfennig);
            State.AddLog($"{State.Date}: Schuld nachgezahlt.");
            household.SchuldPfennig = 0;
            household.Mahnstufe = Mahnstufe.Keine;
            household.FristEndeTick = 0;
            return;
        }

        if (household.FristEndeTick == 0 || State.Tick < household.FristEndeTick) return;

        if (household.Mahnstufe == Mahnstufe.Mahnung)
        {
            household.SchuldPfennig += household.ZinsPfennig * MahnWerte.BussePromille / 1000;
            household.Mahnstufe = Mahnstufe.Busse;
            household.FristEndeTick = State.Tick + MahnWerte.BussefristTage;
            State.Emit(SimEventType.Busse, household.Id, household.SchuldPfennig);
            State.AddLog($"{State.Date}: Buße verhängt.");
        }
        else if (household.Mahnstufe == Mahnstufe.Busse)
        {
            household.Mahnstufe = Mahnstufe.Klage;
            household.FristEndeTick = 0; // weitere Stufen (Lehnsentzug, Fehde) offen
            State.Emit(SimEventType.Klage, household.Id, household.SchuldPfennig);
            State.AddLog($"{State.Date}: Klage erhoben.");
        }
    }
}
