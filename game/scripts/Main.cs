using System;
using BecomeACount.Sim;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Events;
using Godot;

namespace BecomeACount.Game;

/// <summary>
/// Prototyp-Hauptszene: lässt die Simulation laufen, zeigt Datum, Vorräte und Kernereignisse.
/// Das Frontend rechnet Echtzeit in Spieltage um, die Simulation selbst kennt keine Uhrzeit.
/// Tasten: Leertaste = Pause, 1/2/3 = Geschwindigkeit 1x/4x/16x.
/// Headless-Ablauf: Benutzerargumente nach "--", siehe <see cref="RunScripted"/>.
/// </summary>
public partial class Main : Node3D
{
    /// <summary>Konzept: 1 Spieljahr = 12 Minuten = 720 Sekunden.</summary>
    private const double SecondsPerYear = 720.0;
    private const double SecondsPerDay = SecondsPerYear / GameDate.DaysPerYear;

    // Designwerte des Prototyps (nicht Quellenwerte): Menge und Preis des Verkaufsknopfs.
    private const long SellScheffel = 10;
    private const long SellPfennigPerScheffel = 6;
    private const int PlayerHouseholdId = 1;
    private const ulong PrototypeSeed = 1250;

    private Simulation _simulation = null!;
    private DebugHud _hud = null!;
    private double _accumulator;
    private int _speed = 1;
    private bool _paused;

    public override void _Ready()
    {
        _simulation = Simulation.CreatePrototype(seed: PrototypeSeed);
        _hud = GetNode<DebugHud>("DebugHud");
        _hud.PauseToggled += paused => _paused = paused;
        _hud.SpeedChosen += speed => _speed = speed;
        _hud.SellPressed += Sell;
        GD.Print($"BecomeACount: Kern geladen, Seed {PrototypeSeed}, Datum {_simulation.State.Date}, Prüfsumme {_simulation.State.ComputeHash():X16}");

        if (RunScripted()) return;
        UpdateStatus();
    }

    /// <summary>
    /// Fester Ablauf ohne Echtzeit für Prüfsummen-Vergleiche:
    /// <c>godot --headless --path game -- --tage=400 --verkauf=100</c> simuliert 400 Tage und reiht an Tag 100
    /// den Verkauf ein. Ausgabe "BecomeACount: Lauf ... Prüfsumme X", danach Ende. Ohne --tage läuft das Spiel normal.
    /// </summary>
    private bool RunScripted()
    {
        int days = -1, sellDay = -1;
        foreach (var arg in OS.GetCmdlineUserArgs())
        {
            if (arg.StartsWith("--tage=")) days = int.Parse(arg[7..]);
            else if (arg.StartsWith("--verkauf=")) sellDay = int.Parse(arg[10..]);
        }
        if (days < 0) return false;

        for (int day = 0; day < days; day++)
        {
            if (day == sellDay) Sell();
            Advance();
        }
        GD.Print($"BecomeACount: Lauf {days} Tage, Verkauf an Tag {sellDay}, Datum {_simulation.State.Date}, Prüfsumme {_simulation.State.ComputeHash():X16}");
        GetTree().Quit();
        return true;
    }

    public override void _Process(double delta)
    {
        if (_paused) return;
        _accumulator += delta * _speed;
        int steps = 0;
        while (_accumulator >= SecondsPerDay && steps < 64)   // Deckel gegen Aufholen nach Hängern
        {
            _accumulator -= SecondsPerDay;
            Advance();
            steps++;
        }
        if (steps == 64) _accumulator = 0;
        UpdateStatus();
    }

    /// <summary>Ein Spieltag; holt danach die Kernereignisse ab (jedes Ereignis genau einmal).</summary>
    private void Advance()
    {
        _simulation.Step();
        foreach (var e in _simulation.LastEvents) _hud.AddMessage(Describe(e));
    }

    /// <summary>Spieleraktion: nur als Befehl für den aktuellen Tick, nie direkt am Zustand.</summary>
    private void Sell()
    {
        var tick = _simulation.State.Tick;
        _simulation.Enqueue(new VerkaufeGetreide(tick, 0, PlayerHouseholdId, SellScheffel, SellPfennigPerScheffel));
        _hud.AddMessage($"{_simulation.State.Date}: Verkauf von {SellScheffel} Scheffel beauftragt.");
    }

    private static string Describe(SimEvent e)
    {
        string text = e.Type switch
        {
            SimEventType.Neujahr => "Ein neues Jahr beginnt.",
            SimEventType.JahreszeitBeginn => $"Neue Jahreszeit ({e.Value}).",
            SimEventType.TerminWalpurgis => "Walpurgis.",
            SimEventType.TerminMichaelis => "Michaelis.",
            SimEventType.TerminMartini => "Martini.",
            SimEventType.ErnteEingefahren => $"Ernte eingefahren: {e.Value} Scheffel.",
            SimEventType.ZinsterminFaellig => $"Zins fällig: {e.Value} Pfennig.",
            SimEventType.ZinsBezahlt => $"Zins bezahlt: {e.Value} Pfennig.",
            SimEventType.Mahnung => $"Mahnung! Offene Schuld {e.Value} Pfennig.",
            SimEventType.Busse => $"Buße verhängt, Schuld {e.Value} Pfennig.",
            SimEventType.Klage => $"Klage erhoben, Schuld {e.Value} Pfennig.",
            SimEventType.ZinsNachgezahlt => $"Schuld nachgezahlt: {e.Value} Pfennig.",
            _ => $"Ereignis {e.Type} ({e.Value}).",
        };
        return $"{e.Date}: {text}";
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.Space: _paused = !_paused; _hud.SetPaused(_paused); break;
            case Key.Key1: _speed = 1; break;
            case Key.Key2: _speed = 4; break;
            case Key.Key3: _speed = 16; break;
        }
    }

    private void UpdateStatus()
    {
        var state = _simulation.State;
        var household = state.Households[0];
        _hud.SetStatus(
            $"{state.Date} ({state.Date.Season}){(_paused ? " – Pause" : $" – {_speed}x")}\n" +
            $"Getreide: {household.GetreideScheffel} Scheffel  |  Geld: {household.Pfennig} Pfennig\n" +
            $"Prüfsumme: {state.ComputeHash():X16}");
    }
}
