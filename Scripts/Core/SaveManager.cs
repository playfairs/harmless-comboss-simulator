using System.IO;
using Godot;

namespace CombossSimulator;

public partial class SaveManager : Node
{
    public const string SavePath = "user://savegame.json";

    public static SaveManager Instance { get; private set; } = null!;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public GameState Load()
    {
        if (!File.Exists(SavePath))
        {
            return CreateDefaultState();
        }

        var json = File.ReadAllText(SavePath);
        return GameState.FromJson(json);
    }

    public void Save(GameState state)
    {
        File.WriteAllText(SavePath, state.ToJson());
    }

    public GameState CreateDefaultState()
    {
        return new GameState();
    }
}
