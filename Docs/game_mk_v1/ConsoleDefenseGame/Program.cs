using ConsoleDefenseGame.Engine;
using ConsoleDefenseGame.Game;
using ConsoleDefenseGame.Game.Scenes;

namespace ConsoleDefenseGame;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.Title = "2D Console Castle Defense (.NET 9.0)";

        GameData.ResetAll();

        GameEngine engine = new GameEngine(90, 28);
        SceneManager.LoadScene(new TitleScene());
        engine.Run();
    }
}
