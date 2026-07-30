using Godot;

namespace CombossSimulator;

public partial class CosmeticItem : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string Name { get; set; } = "";
    [Export] public string Description { get; set; } = "";
    [Export] public int Price { get; set; }
    [Export] public string Flavor { get; set; } = "";
}
