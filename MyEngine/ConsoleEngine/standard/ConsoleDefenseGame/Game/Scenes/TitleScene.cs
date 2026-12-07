using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Scenes;

public class TitleScene : Scene
{
    private float _blinkTimer;
    private bool _showPrompt = true;

    public override void Enter()
    {
        // 타이틀 배경 데모용 애니메이션 오브젝트
        var demoTurret = new GameObject("DemoTurret", "Decor", 22, 16);
        var tSprite = demoTurret.AddComponent(new SpriteRenderer { Color = ConsoleColor.Cyan });
        tSprite.AddClip(SpriteLibrary.TurretIdle);
        Instantiate(demoTurret);

        var demoGrunt = new GameObject("DemoGrunt", "Decor", 54, 16);
        var gSprite = demoGrunt.AddComponent(new SpriteRenderer { Color = ConsoleColor.Green });
        gSprite.AddClip(SpriteLibrary.GruntWalk);
        Instantiate(demoGrunt);

        var demoTank = new GameObject("DemoTank", "Decor", 63, 15);
        var kSprite = demoTank.AddComponent(new SpriteRenderer { Color = ConsoleColor.DarkYellow });
        kSprite.AddClip(SpriteLibrary.TankWalk);
        Instantiate(demoTank);
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        _blinkTimer += deltaTime;
        if (_blinkTimer >= 0.45f)
        {
            _blinkTimer = 0f;
            _showPrompt = !_showPrompt;
        }

        // Input.GetKeyDown (Pressed 상태 구분)으로 씬 전환
        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            SceneManager.LoadScene(new GameplayScene());
        }
    }

    public override void Render(ScreenBuffer buffer)
    {
        // 외곽 테두리
        string border = new string('=', GameEngine.ScreenWidth);
        buffer.DrawText(0, 0, border, ConsoleColor.DarkCyan);
        buffer.DrawText(0, GameEngine.ScreenHeight - 1, border, ConsoleColor.DarkCyan);

        buffer.DrawText(24, 5, "==========================================", ConsoleColor.Yellow);
        buffer.DrawText(24, 6, "      CONSOLE FORTRESS DEFENSE 2D         ", ConsoleColor.White);
        buffer.DrawText(24, 7, "==========================================", ConsoleColor.Yellow);

        buffer.DrawText(26, 10, $"CURRENT STAGE : {GameData.Stage}   |   GOLD : {GameData.Gold} G", ConsoleColor.Green);

        base.Render(buffer);

        buffer.DrawText(22, 21, "[ CONTROLS ]  W / S or UP / DOWN : Move Turret", ConsoleColor.Gray);
        buffer.DrawText(22, 22, "              SPACEBAR           : Fire Cannon", ConsoleColor.Gray);

        if (_showPrompt)
        {
            buffer.DrawText(27, 25, ">>> PRESS [ENTER] OR [SPACE] TO START <<<", ConsoleColor.Cyan);
        }
    }
}
