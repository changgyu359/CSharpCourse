using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Scenes;

public class TitleScene : Scene
{
    private float _blinkTimer;
    private bool _showPrompt = true;

    public override void OnEnter()
    {
        GameData.ResetAll();

        GameObject banner = new GameObject("TitleBanner", 16, 4);
        SpriteRenderer sr = banner.AddComponent(new SpriteRenderer());
        sr.Color = ConsoleColor.Cyan;
        sr.AddClip(new SpriteAnimationClip("Idle", new List<string[]>
        {
            new[]
            {
                "==========================================================",
                "   CASTLE DEFENDER 2D  -  CONSOLE DEFENSE ENGINE (.NET 9) ",
                "=========================================================="
            },
            new[]
            {
                "**********************************************************",
                "   CASTLE DEFENDER 2D  -  CONSOLE DEFENSE ENGINE (.NET 9) ",
                "**********************************************************"
            }
        }, 0.45f));
        Instantiate(banner);

        GameObject previewHero = new GameObject("PreviewHero", 24, 11);
        SpriteRenderer heroSr = previewHero.AddComponent(new SpriteRenderer());
        heroSr.Color = ConsoleColor.Green;
        heroSr.AddClip(new SpriteAnimationClip("Demo", new List<string[]>
        {
            new[]
            {
                " [==] ",
                "|@@@@|==",
                " [==] "
            },
            new[]
            {
                " [==] ",
                "|****|==>",
                " [==] "
            }
        }, 0.35f));
        Instantiate(previewHero);

        GameObject previewEnemy = new GameObject("PreviewEnemy", 54, 10);
        SpriteRenderer enemySr = previewEnemy.AddComponent(new SpriteRenderer());
        enemySr.Color = ConsoleColor.Red;
        enemySr.AddClip(new SpriteAnimationClip("Demo", new List<string[]>
        {
            new[]
            {
                "  [@@@@@]  ",
                " <|(X_X)|> ",
                "  |#####|  ",
                "  |=====|  ",
                "  dd   bb  "
            },
            new[]
            {
                "  [@@@@@]  ",
                " -|(X_X)|- ",
                "  |#####|  ",
                "  |=====|  ",
                "   dd bb   "
            }
        }, 0.35f));
        Instantiate(previewEnemy);
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        _blinkTimer += deltaTime;
        if (_blinkTimer >= 0.5f)
        {
            _blinkTimer = 0f;
            _showPrompt = !_showPrompt;
        }

        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            SceneManager.LoadScene(new GameplayScene());
        }
        else if (Input.GetKeyDown(ConsoleKey.Escape))
        {
            GameEngine.IsRunning = false;
        }
    }

    public override void Render(ConsoleRenderer renderer)
    {
        base.Render(renderer);

        renderer.DrawText(22, 17, "[ CONTROLS ]", ConsoleColor.Yellow);
        renderer.DrawText(22, 18, "W / S or Up / Down (Hold) : Move Turret", ConsoleColor.White);
        renderer.DrawText(22, 19, "SPACE (Press)             : Rapid Shot", ConsoleColor.White);
        renderer.DrawText(22, 20, "SPACE (Hold & Release)    : Piercing Power Shot", ConsoleColor.White);

        if (_showPrompt)
        {
            renderer.DrawText(26, 23, ">>> PRESS [ENTER] OR [SPACE] TO START <<<", ConsoleColor.Green);
        }
        renderer.DrawText(32, 25, "Press [ESC] to Exit", ConsoleColor.DarkGray);
    }
}
