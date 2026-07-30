using Godot;

namespace CombossSimulator;

public partial class AchievementDefinition : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string Title { get; set; } = "";
    [Export] public string Description { get; set; } = "";
}
