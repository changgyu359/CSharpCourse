using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Scenes;

public class ResultScene : Scene
{
    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        // 결과창 -> 상점 이동 루프
        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            SceneManager.LoadScene(new ShopScene());
        }
    }

    public override void Render(ScreenBuffer buffer)
    {
        string border = new string('=', GameEngine.ScreenWidth);
        buffer.DrawText(0, 0, border, ConsoleColor.DarkCyan);
        buffer.DrawText(0, GameEngine.ScreenHeight - 1, border, ConsoleColor.DarkCyan);

        string title = GameData.LastStageCleared ? "*** STAGE CLEAR! ***" : "=== FORTRESS BREACHED (DEFEAT) ===";
        ConsoleColor titleColor = GameData.LastStageCleared ? ConsoleColor.Green : ConsoleColor.Red;

        buffer.DrawText(28, 6, title, titleColor);
        buffer.DrawText(24, 8, "------------------------------------------", ConsoleColor.DarkGray);

        buffer.DrawText(28, 11, $"FINAL SCORE     : {GameData.LastScore}", ConsoleColor.White);
        buffer.DrawText(28, 13, $"GOLD EARNED     : +{GameData.LastEarnedGold} G", ConsoleColor.Yellow);
        buffer.DrawText(28, 15, $"TOTAL GOLD      : {GameData.Gold} G", ConsoleColor.Green);
        buffer.DrawText(28, 17, $"NEXT STAGE      : STAGE {GameData.Stage}", ConsoleColor.Cyan);

        buffer.DrawText(24, 20, "------------------------------------------", ConsoleColor.DarkGray);
        buffer.DrawText(26, 23, "PRESS [ENTER] OR [SPACE] TO VISIT SHOP", ConsoleColor.Yellow);
    }
}
