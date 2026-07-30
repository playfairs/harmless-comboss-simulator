using Godot;

namespace CombossSimulator;

public partial class DiscordUI : Control
{
    public override void _Ready()
    {
        var label = new Label { Text = "Discord client: where fake outrage becomes a lifestyle." };
        AddChild(label);
    }
}
