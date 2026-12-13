using System.Collections.Generic;
using Godot;

namespace BecomeACount.Game;

/// <summary>
/// Prototyp-HUD (T04): Pause, Geschwindigkeit, Verkaufsknopf, Statuszeile und flüchtige Meldungen.
/// Nur Darstellung und Signale; kennt den Kern nicht. Wird später vom ui-programmierer ersetzt.
/// </summary>
public partial class DebugHud : CanvasLayer
{
    /// <summary>Vorläufig (docs/design/chronik.md, nicht entschieden): höchstens 500 Meldungen.</summary>
    public const int MaxMessages = 500;

    [Signal] public delegate void PauseToggledEventHandler(bool paused);
    [Signal] public delegate void SpeedChosenEventHandler(int speed);
    [Signal] public delegate void SellPressedEventHandler();

    private readonly Queue<string> _messages = new();
    private Label _status = null!;
    private RichTextLabel _list = null!;
    private Button _pause = null!;
    private bool _dirty;

    public override void _Ready()
    {
        _status = GetNode<Label>("%StatusLabel");
        _list = GetNode<RichTextLabel>("%MessageList");
        _pause = GetNode<Button>("%PauseButton");
        _pause.Toggled += on => EmitSignal(SignalName.PauseToggled, on);
        GetNode<Button>("%Speed1Button").Pressed += () => EmitSignal(SignalName.SpeedChosen, 1);
        GetNode<Button>("%Speed4Button").Pressed += () => EmitSignal(SignalName.SpeedChosen, 4);
        GetNode<Button>("%Speed16Button").Pressed += () => EmitSignal(SignalName.SpeedChosen, 16);
        GetNode<Button>("%SellButton").Pressed += () => EmitSignal(SignalName.SellPressed);
    }

    public void SetPaused(bool paused) => _pause.SetPressedNoSignal(paused);

    public void SetStatus(string text) => _status.Text = text;

    public void AddMessage(string text)
    {
        _messages.Enqueue(text);
        while (_messages.Count > MaxMessages) _messages.Dequeue();
        _dirty = true;
    }

    public override void _Process(double delta)
    {
        if (!_dirty) return;
        _dirty = false;
        _list.Text = string.Join("\n", _messages);
    }
}
