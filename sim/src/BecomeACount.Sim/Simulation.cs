using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Events;
using BecomeACount.Sim.World;

namespace BecomeACount.Sim;

/// <summary>
/// Einstiegspunkt der Simulation. Kennt keine Engine, keine Uhrzeit und keinen Zufall
/// außer <see cref="DeterministicRandom"/>. Das Godot-Frontend ruft <see cref="Step"/>
/// so oft auf, wie es die eingestellte Spielgeschwindigkeit verlangt.
/// </summary>
public sealed class Simulation
{
    private readonly List<ICommand> _pending = new();

    public SimState State { get; }

    public Simulation(SimState state) => State = state;

    /// <summary>Platzhalter-Startzustand für den Prototyp (Start 1250, ein Bauernhaushalt).</summary>
    public static Simulation CreatePrototype(ulong seed)
    {
        var state = new SimState
        {
            Date = GameDate.Start(1250),
            Random = new DeterministicRandom(seed),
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

    public void Enqueue(ICommand command)
    {
        if (command.ExecuteAtTick < State.Tick)
            throw new InvalidOperationException("Befehl liegt in der Vergangenheit.");
        _pending.Add(command);
    }

    /// <summary>
    /// Ereignisse des zuletzt simulierten Tages in stabiler Reihenfolge (nach Id).
    /// Das Frontend ruft dies nach jedem <see cref="Step"/> ab; jedes Ereignis erscheint genau einmal.
    /// </summary>
    public IReadOnlyList<SimEvent> LastEvents => State.Events;

    /// <summary>Einen Spieltag simulieren.</summary>
    public void Step()
    {
        State.Events.Clear();
        foreach (var command in _pending
                     .Where(c => c.ExecuteAtTick == State.Tick)
                     .OrderBy(c => c.Sequence)
                     .ToList())
        {
            command.Apply(State);
            _pending.Remove(command);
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
        State.Log.Add($"{State.Date}: Ernte {ertrag} Scheffel{(missernte ? " (Missernte)" : "")}.");
    }

    private void Zinstermin(Household household)
    {
        State.Emit(SimEventType.ZinsterminFaellig, household.Id, household.ZinsPfennig);
        if (household.Mahnstufe != Mahnstufe.Keine)
        {
            // Offene Schuld läuft bereits: neuer Zins kommt dazu, Stufe und Frist bleiben.
            household.SchuldPfennig += household.ZinsPfennig;
            household.UnbezahlteZinsen++;
            State.Log.Add($"{State.Date}: Zins zu Martini zur offenen Schuld addiert.");
        }
        else if (household.Pfennig >= household.ZinsPfennig)
        {
            household.Pfennig -= household.ZinsPfennig;
            State.Emit(SimEventType.ZinsBezahlt, household.Id, household.ZinsPfennig);
            State.Log.Add($"{State.Date}: Zins zu Martini bezahlt.");
        }
        else
        {
            household.UnbezahlteZinsen++;
            household.SchuldPfennig = household.ZinsPfennig;
            household.Mahnstufe = Mahnstufe.Mahnung;
            household.FristEndeTick = State.Tick + MahnWerte.MahnfristTage;
            State.Emit(SimEventType.Mahnung, household.Id, household.SchuldPfennig);
            State.Log.Add($"{State.Date}: Zins nicht bezahlt (Mahnstufe {household.UnbezahlteZinsen}).");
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
            State.Log.Add($"{State.Date}: Schuld nachgezahlt.");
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
            State.Log.Add($"{State.Date}: Buße verhängt.");
        }
        else if (household.Mahnstufe == Mahnstufe.Busse)
        {
            household.Mahnstufe = Mahnstufe.Klage;
            household.FristEndeTick = 0; // weitere Stufen (Lehnsentzug, Fehde) offen
            State.Emit(SimEventType.Klage, household.Id, household.SchuldPfennig);
            State.Log.Add($"{State.Date}: Klage erhoben.");
        }
    }
}
