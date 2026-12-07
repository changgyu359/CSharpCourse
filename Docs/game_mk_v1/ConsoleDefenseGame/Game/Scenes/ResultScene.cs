using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Scenes;

public class ResultScene : Scene
{
    public override void OnEnter()
    {
        GameObject banner = new GameObject("ResultBanner", 20, 4);
        SpriteRenderer sr = banner.AddComponent(new SpriteRenderer());

        if (GameData.LastStageCleared)
        {
            sr.Color = ConsoleColor.Green;
            sr.AddClip(new SpriteAnimationClip("Victory", new List<string[]>
            {
                new[]
                {
                    "==================================================",
                    "               STAGE CLEAR! VICTORY!              ",
                    "=================================================="
                },
                new[]
                {
                    "**************************************************",
                    "               STAGE CLEAR! VICTORY!              ",
                    "**************************************************"
                }
            }, 0.4f));
        }
        else
        {
            sr.Color = ConsoleColor.Red;
            sr.SetStaticSprite(new[]
            {
                "==================================================",
                "             CASTLE DESTROYED - DEFEAT            ",
                "=================================================="
            });
        }

        Instantiate(banner);
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        if (GameData.LastStageCleared)
        {
            if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
            {
                SceneManager.LoadScene(new ShopScene());
            }
        }
        else
        {
            if (Input.GetKeyDown(ConsoleKey.R))
            {
                SceneManager.LoadScene(new TitleScene());
            }
            else if (Input.GetKeyDown(ConsoleKey.Escape))
            {
                GameEngine.IsRunning = false;
            }
        }
    }

    public override void Render(ConsoleRenderer renderer)
    {
        base.Render(renderer);

        renderer.DrawText(28, 10, $"Stage Reached      : {GameData.Stage}", ConsoleColor.White);
        renderer.DrawText(28, 12, $"Enemies Defeated   : {GameData.LastEnemiesDefeated}", ConsoleColor.Cyan);
        renderer.DrawText(28, 14, $"Gold Earned        : +{GameData.LastEarnedGold} G", ConsoleColor.Yellow);
        renderer.DrawText(28, 16, $"Total Gold         : {GameData.Gold} G", ConsoleColor.Yellow);
        renderer.DrawText(28, 18, $"Total Score        : {GameData.Score}", ConsoleColor.Green);

        if (GameData.LastStageCleared)
        {
            renderer.DrawText(24, 22, ">>> PRESS [ENTER] OR [SPACE] TO VISIT SHOP <<<", ConsoleColor.Green);
        }
        else
        {
            renderer.DrawText(23, 22, "Press [R] to Return to Title  |  [ESC] to Exit", ConsoleColor.Yellow);
        }
    }
}
