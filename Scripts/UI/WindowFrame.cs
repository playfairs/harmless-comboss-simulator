using System.Collections.Generic;
using Godot;

namespace CombossSimulator;

public partial class WindowFrame : Control
{
    private Game? _game;
    private GameState? _state;
    private string _appId = "";
    private Label? _titleLabel;
    private Button? _closeButton;
    private Control? _content;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("TitleBar/TitleLabel");
        _closeButton = GetNode<Button>("TitleBar/CloseButton");
        _content = GetNode<Control>("Body");
        _closeButton!.Pressed += () => _game?.CloseWindow(_appId);
    }

    public void SetGame(Game game)
    {
        _game = game;
    }

    public void Setup(string appId, GameState state)
    {
        _appId = appId;
        _state = state;
        _titleLabel!.Text = AppTitle(appId);
        BuildContent(appId);
        CustomMinimumSize = new Vector2(500, 320);
    }

    public void SetFocused(bool focused)
    {
        if (GetNodeOrNull<Panel>("Panel") is { } panel)
        {
            panel.Modulate = focused ? new Color(1f, 1f, 1f, 1f) : new Color(0.8f, 0.8f, 0.8f, 1f);
        }
    }

    public void BringToFront()
    {
        GetParent()?.MoveChild(this, -1);
    }

    private void BuildContent(string appId)
    {
        _content!.QueueFreeChildren();
        switch (appId)
        {
            case "browser":
                BuildBrowser();
                break;
            case "terminal":
                BuildTerminal();
                break;
            case "shop":
                BuildShop();
                break;
            case "profile":
                BuildProfile();
                break;
            case "discord":
                BuildDiscord();
                break;
            case "settings":
                BuildSettings();
                break;
            case "inventory":
                BuildInventory();
                break;
            default:
                BuildFallback();
                break;
        }
    }

    private void BuildBrowser()
    {
        var vbox = new VBoxContainer();
        var label = new Label { Text = "The Browser: a shrine to totally unserious content." };
        var button = new Button { Text = "Post a smug update" };
        button.Pressed += () => _game?.PerformAction("post");
        vbox.AddChild(label);
        vbox.AddChild(button);
        _content!.AddChild(vbox);
    }

    private void BuildTerminal()
    {
        var vbox = new VBoxContainer();
        var label = new Label { Text = "terminal> fake_status --max --totally" };
        var button = new Button { Text = "Trigger drama" };
        button.Pressed += () => _game?.PerformAction("drama");
        vbox.AddChild(label);
        vbox.AddChild(button);
        _content!.AddChild(vbox);
    }

    private void BuildShop()
    {
        var vbox = new VBoxContainer();
        vbox.AddChild(new Label { Text = "Shop: buy ridiculous cosmetics for your fake persona." });
        foreach (var item in ShopItems())
        {
            var row = new HBoxContainer();
            var label = new Label { Text = $"{item.Name} — {item.Price} bits" };
            var button = new Button { Text = "Buy" };
            button.Pressed += () => _game?.PurchaseCosmetic(item.Id, item.Price);
            row.AddChild(label);
            row.AddChild(button);
            vbox.AddChild(row);
        }
        _content!.AddChild(vbox);
    }

    private void BuildProfile()
    {
        var label = new Label { Text = "Profile: your fake face, your fake achievements, your fake confidence." };
        _content!.AddChild(label);
    }

    private void BuildDiscord()
    {
        var label = new Label { Text = "Discord: a lobby where words become monetized delusion." };
        _content!.AddChild(label);
    }

    private void BuildSettings()
    {
        var label = new Label { Text = "Settings: adjust the aesthetic of your online fake empire." };
        _content!.AddChild(label);
    }

    private void BuildInventory()
    {
        var label = new Label { Text = "Inventory: your collection of absurdly overdesigned cosmetics." };
        _content!.AddChild(label);
    }

    private void BuildFallback()
    {
        _content!.AddChild(new Label { Text = "This window is still loading." });
    }

    private static string AppTitle(string appId)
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
            _ => "Window"
        };
    }

    private static List<CosmeticItem> ShopItems()
    {
        return new()
        {
            new CosmeticItem { Id = "neon_sunglasses", Name = "Neon Sunglasses", Description = "Peak fake menace.", Price = 40, Flavor = "sunglasses" },
            new CosmeticItem { Id = "glitch_cap", Name = "Glitch Cap", Description = "The official cap of the terminally online.", Price = 55, Flavor = "cap" },
            new CosmeticItem { Id = "rainbow_cursor", Name = "Rainbow Cursor", Description = "A pointer that never shuts up.", Price = 30, Flavor = "cursor" }
        };
    }
}
