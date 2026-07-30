using Godot;

namespace CombossSimulator;

public partial class DesktopUI : Control
{
    private Game? _game;
    private Label? _statusLabel;
    private VBoxContainer? _appsContainer;
    private VBoxContainer? _notificationsContainer;
    private Label? _rankLabel;

    public override void _Ready()
    {
        _statusLabel = GetNode<Label>("StatusLabel");
        _appsContainer = GetNode<VBoxContainer>("AppGrid");
        _notificationsContainer = GetNode<VBoxContainer>("NotificationsPanel/NotificationsList");
        _rankLabel = GetNode<Label>("RankLabel");
    }

    public void SetGame(Game game)
    {
        _game = game;
    }

    public void Refresh(GameState state)
    {
        if (_statusLabel == null || _appsContainer == null || _notificationsContainer == null || _rankLabel == null)
        {
            return;
        }

        _statusLabel.Text = $"{state.Name} · {state.Rank} · {state.Reputation} rep";
        _rankLabel.Text = $"Followers: {state.Followers} · Drama: {state.Drama}";
        _appsContainer.QueueFreeChildren();
        foreach (var app in state.UnlockedApps)
        {
            var button = new Button { Text = AppName(app) };
            button.Pressed += () => _game?.OpenWindow(app);
            _appsContainer.AddChild(button);
        }

        _notificationsContainer.QueueFreeChildren();
        foreach (var notification in state.Notifications)
        {
            var label = new Label { Text = notification, AutowrapMode = TextServer.AutowrapMode.Word, CustomMinimumSize = new Vector2(0, 40) };
            label.AddThemeColorOverride("font_color", new Color(1f, 1f, 1f, 0.9f));
            _notificationsContainer.AddChild(label);
        }
    }

    private static string AppName(string appId)
    {
        return appId switch
        {
            "browser" => "Browser",
            "terminal" => "Terminal",
            "shop" => "Shop",
            "profile" => "Profile",
            "discord" => "Discord",
            "settings" => "Settings",
            "inventory" => "Inventory",
            _ => appId
        };
    }
}

public static class NodeExtensions
{
    public static void QueueFreeChildren(this Node node)
    {
        foreach (var child in node.GetChildren())
        {
            child.QueueFree();
        }
    }
}
