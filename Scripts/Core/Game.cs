using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace CombossSimulator;

public partial class Game : Node
{
    private SaveManager _saveManager = null!;
    private GameState _state = null!;
    private readonly Dictionary<string, WindowFrame> _windows = new();
    private PackedScene? _windowScene;

    public override void _Ready()
    {
        _saveManager = GetNode<SaveManager>("SaveManager");
        _state = _saveManager.Load();
        _state.EnsureRank();
        _windowScene = ResourceLoader.Load<PackedScene>("res://Scenes/Components/WindowFrame.tscn");

        if (_windowScene == null)
        {
            GD.PushError("Window frame scene is missing.");
            return;
        }

        var desktop = GetNode<DesktopUI>("../DesktopUI");
        desktop.SetGame(this);
        var taskbar = GetNode<TaskbarUI>("../TaskbarUI");
        taskbar.SetGame(this);

        ApplyStateToUI();
        StartIdleLoop();
    }

    public override void _Process(double delta)
    {
        _state.Tick(delta);
        UpdateDesktop();
        if (Engine.GetFramesDrawn() % 240 == 0)
        {
            _saveManager.Save(_state);
        }
    }

    public void OpenWindow(string appId)
    {
        if (_windows.ContainsKey(appId))
        {
            FocusWindow(appId);
            return;
        }

        if (_windowScene == null)
        {
            return;
        }

        var window = _windowScene.Instantiate<WindowFrame>();
        window.SetGame(this);
        window.Setup(appId, _state);
        GetNode<Control>("../WindowContainer").AddChild(window);
        _windows[appId] = window;
        FocusWindow(appId);
        _state.ActiveWindow = appId;
        UpdateDesktop();
    }

    public void CloseWindow(string appId)
    {
        if (_windows.Remove(appId, out var window))
        {
            window.QueueFree();
            _state.ActiveWindow = "desktop";
            UpdateDesktop();
        }
    }

    public void FocusWindow(string appId)
    {
        foreach (var item in _windows.Values)
        {
            item.SetFocused(false);
        }

        if (_windows.TryGetValue(appId, out var target))
        {
            target.SetFocused(true);
            target.BringToFront();
        }
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _state.Money += amount;
        _state.Reputation += Math.Max(1, amount / 10);
        _state.AddNotification($"Cha-ching! You earned {amount} fake clout bits.");
        _state.EnsureRank();
        UpdateDesktop();
    }

    public void PerformAction(string id)
    {
        switch (id)
        {
            case "post":
                _state.Reputation += 4;
                _state.Followers += 1;
                _state.Drama += 2;
                _state.AddNotification("You dropped a devastatingly mediocre post.");
                break;
            case "drama":
                _state.Reputation += 3;
                _state.Drama += 5;
                _state.AddNotification("The drama feed is now fully operational.");
                break;
            case "boost":
                _state.Money -= 10;
                _state.Reputation += 6;
                _state.AddNotification("You bought a fake growth hack.");
                break;
            case "save":
                _saveManager.Save(_state);
                _state.AddNotification("The desktop saved your embarrassing masterpiece.");
                break;
            default:
                break;
        }

        _state.EnsureRank();
        UpdateDesktop();
    }

    public void PurchaseCosmetic(string id, int price)
    {
        if (_state.Money < price)
        {
            _state.AddNotification("Your pockets are too empty for this luxury.");
            UpdateDesktop();
            return;
        }

        _state.Money -= price;
        if (!_state.OwnedCosmetics.Contains(id))
        {
            _state.OwnedCosmetics.Add(id);
        }

        _state.Reputation += 3;
        _state.AddNotification("A new cosmetic was added to your fake identity.");
        _state.EnsureRank();
        UpdateDesktop();
    }

    public void UpdateDesktop()
    {
        var desktop = GetNode<DesktopUI>("../DesktopUI");
        desktop.Refresh(_state);
        var taskbar = GetNode<TaskbarUI>("../TaskbarUI");
        taskbar.Refresh(_state, new List<string>(_windows.Keys));
    }

    public void ApplyStateToUI()
    {
        UpdateDesktop();
    }

    private void StartIdleLoop()
    {
        var timer = new Timer();
        timer.WaitTime = 1.0;
        timer.Autostart = true;
        timer.OneShot = false;
        AddChild(timer);
        timer.Timeout += () =>
        {
            _state.Reputation += 1;
            _state.Drama += 1;
            _state.Followers += 1;
            _state.EnsureRank();
            UpdateDesktop();
        };
    }
}

public class GameState
{
    private static readonly JsonSerializerOptions SerializerOptions = new();

    public string Name { get; set; } = "Combotato";
    public int Reputation { get; set; } = 12;
    public int Money { get; set; } = 60;
    public string Rank { get; set; } = "Nobody";
    public int Drama { get; set; }
    public int Followers { get; set; } = 4;
    public string ActiveWindow { get; set; } = "desktop";
    public List<string> UnlockedApps { get; set; } = new() { "browser", "terminal", "shop", "profile", "discord", "settings", "inventory" };
    public List<string> OwnedCosmetics { get; set; } = new() { "starter_hat" };
    public List<string> Achievements { get; set; } = new();
    public List<string> Notifications { get; set; } = new() { "Welcome to the desktop. Your empire of fake relevance is loading." };
    public long LastUpdated { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    public void Tick(double delta)
    {
        if (delta <= 0)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var elapsed = now - LastUpdated;
        if (elapsed <= 0)
        {
            return;
        }

        Money += Math.Clamp((int)elapsed, 0, 3);
        Reputation += Math.Clamp((int)(elapsed / 6), 0, 2);
        Followers += Math.Clamp((int)(elapsed / 12), 0, 1);
        LastUpdated = now;
        EnsureRank();
    }

    public void EnsureRank()
    {
        Rank = Reputation >= 250 ? "Comlord" : Reputation >= 100 ? "Comboss" : "Nobody";
        if (Reputation >= 25 && !UnlockedApps.Contains("profile"))
        {
            UnlockedApps.Add("profile");
            AddNotification("A profile app unlocked. Your fake identity has become slightly more official.");
        }

        if (Reputation >= 60 && !UnlockedApps.Contains("discord"))
        {
            UnlockedApps.Add("discord");
            AddNotification("Discord arrived. The channel is now flooded with your glorious nonsense.");
        }

        if (Reputation >= 120 && !UnlockedApps.Contains("inventory"))
        {
            UnlockedApps.Add("inventory");
            AddNotification("Inventory unlocked. You can now inspect your collection of ridiculous cosmetics.");
        }

        if (Reputation >= 180 && !UnlockedApps.Contains("settings"))
        {
            UnlockedApps.Add("settings");
            AddNotification("Settings unlocked. The aesthetic of your fake empire can now be adjusted.");
        }
    }

    public void AddNotification(string message)
    {
        Notifications.Insert(0, message);
        if (Notifications.Count > 6)
        {
            Notifications.RemoveAt(Notifications.Count - 1);
        }
    }

    public string ToJson()
    {
        return JsonSerializer.Serialize(this, SerializerOptions);
    }

    public static GameState FromJson(string json)
    {
        return JsonSerializer.Deserialize<GameState>(json, SerializerOptions) ?? new GameState();
    }
}
