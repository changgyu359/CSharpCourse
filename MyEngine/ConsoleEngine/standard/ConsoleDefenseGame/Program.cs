using ConsoleDefenseGame.Engine;
using ConsoleDefenseGame.Game.Scenes;

Console.Title = "Console Fortress Defense 2D (.NET 9.0)";

var engine = new GameEngine();
engine.Run(new TitleScene());
