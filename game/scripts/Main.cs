using BecomeACount.Sim;
using BecomeACount.Sim.Core;
using Godot;

namespace BecomeACount.Game;

/// <summary>
/// Prototyp-Hauptszene: lässt die Simulation laufen und zeigt Datum und Vorräte.
/// Das Frontend rechnet Echtzeit in Spieltage um, die Simulation selbst kennt keine Uhrzeit.
/// Tasten: Leertaste = Pause, 1/2/3 = Geschwindigkeit 1x/4x/16x.
/// </summary>
public partial class Main : Node3D
{
    /// <summary>Konzept: 1 Spieljahr = 12 Minuten = 720 Sekunden.</summary>
    private const double SecondsPerYear = 720.0;
    private const double SecondsPerDay = SecondsPerYear / GameDate.DaysPerYear;

    private Simulation _simulation = null!;
    private Label _label = null!;
    private double _accumulator;
    private int _speed = 1;
    private bool _paused;

    public override void _Ready()
    {
        _simulation = Simulation.CreatePrototype(seed: 1250);
        _label = GetNode<Label>("HUD/DateLabel");
        GD.Print($"BecomeACount: Kern geladen, Seed 1250, Datum {_simulation.State.Date}, Prüfsumme {_simulation.State.ComputeHash():X16}");
        UpdateLabel();
    }

    public override void _Process(double delta)
    {
        if (_paused) return;
        _accumulator += delta * _speed;
        while (_accumulator >= SecondsPerDay)
        {
            _accumulator -= SecondsPerDay;
            _simulation.Step();
        }
        UpdateLabel();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.Space: _paused = !_paused; break;
            case Key.Key1: _speed = 1; break;
            case Key.Key2: _speed = 4; break;
            case Key.Key3: _speed = 16; break;
        }
    }

    private void UpdateLabel()
    {
        var state = _simulation.State;
        var household = state.Households[0];
        _label.Text =
            $"{state.Date} ({state.Date.Season}){(_paused ? " – Pause" : $" – {_speed}x")}\n" +
            $"Getreide: {household.GetreideScheffel} Scheffel  |  Geld: {household.Pfennig} Pfennig\n" +
            $"Prüfsumme: {state.ComputeHash():X16}";
    }
}
