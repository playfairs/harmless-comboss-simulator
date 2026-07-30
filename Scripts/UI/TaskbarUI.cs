using Godot;

namespace CombossSimulator;

public partial class TaskbarUI : Control
{
    private Game? _game;
    private Label? _moneyLabel;
    private Label? _statusLabel;
    private HBoxContainer? _windowButtons;

    public override void _Ready()
    {
        _moneyLabel = GetNode<Label>("MoneyLabel");
        _statusLabel = GetNode<Label>("StatusLabel");
        _windowButtons = GetNode<HBoxContainer>("WindowButtons");
    }

    public void SetGame(Game game)
    {
        _game = game;
    }

    public void Refresh(GameState state, System.Collections.Generic.List<string> openWindows)
    {
        if (_moneyLabel == null || _statusLabel == null || _windowButtons == null)
        {
            return;
        }

        _moneyLabel.Text = $"Bits: {state.Money}";
        _statusLabel.Text = $"{state.Name} · {state.Rank}";
        _windowButtons.QueueFreeChildren();
        foreach (var window in openWindows)
        {
            var button = new Button { Text = window.ToUpperInvariant() };
            button.Pressed += () => _game?.FocusWindow(window);
            _windowButtons.AddChild(button);
        }
    }
}
