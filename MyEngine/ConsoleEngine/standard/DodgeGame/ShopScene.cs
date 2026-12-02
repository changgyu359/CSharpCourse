using System;
using ConsoleEngine;

// 상점: 아이템 드랍 확률 업그레이드 (실드 10->30->50, 레이저 0->15->30, 폭탄 0->10->20)
class ShopScene : Scene
{
    private readonly bool _cleared;
    private readonly float _time;
    private string _message = "";

    private readonly int[] _shieldCosts = { 100, 250 };
    private readonly int[] _laserCosts = { 150, 350 };
    private readonly int[] _bombCosts = { 200, 400 };

    public ShopScene(bool cleared, float time)
    {
        _cleared = cleared;
        _time = time;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
        {
            TryUpgrade(ref GameData.ShieldLevel, _shieldCosts, "Shield");
        }
        else if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
        {
            TryUpgrade(ref GameData.LaserLevel, _laserCosts, "Laser");
        }
        else if (key == ConsoleKey.D3 || key == ConsoleKey.NumPad3)
        {
            TryUpgrade(ref GameData.BombLevel, _bombCosts, "Bomb");
        }
        else if (key == ConsoleKey.Escape || key == ConsoleKey.Backspace)
        {
            // 결과창 복귀 시 골드 중복 지급 방지
            ChangeTo(new ResultSceneReturn(_cleared, _time));
        }
    }

    private void TryUpgrade(ref int level, int[] costs, string name)
    {
        if (level >= 2)
        {
            _message = $"{name} is MAX!";
            return;
        }
        int cost = costs[level];
        if (GameData.Gold < cost)
        {
            _message = "Not enough Gold!";
            return;
        }
        GameData.Gold -= cost;
        level++;
        _message = $"{name} upgraded!";
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        int totalRate = GameData.ShieldChance + GameData.LaserChance + GameData.BombChance;

        screen.DrawText(8, 2, "=== ITEM SHOP ===");
        screen.DrawText(2, 4, $"GOLD: {GameData.Gold}G (Drop: {totalRate}%)");

        string sInfo = GameData.ShieldLevel >= 2 ? "MAX (50%)" : $"{GameData.ShieldChance}%->{ (GameData.ShieldLevel == 0 ? 30 : 50) }% [{_shieldCosts[GameData.ShieldLevel]}G]";
        string lInfo = GameData.LaserLevel >= 2 ? "MAX (30%)" : $"{GameData.LaserChance}%->{ (GameData.LaserLevel == 0 ? 15 : 30) }% [{_laserCosts[GameData.LaserLevel]}G]";
        string bInfo = GameData.BombLevel >= 2 ? "MAX (20%)" : $"{GameData.BombChance}%->{ (GameData.BombLevel == 0 ? 10 : 20) }% [{_bombCosts[GameData.BombLevel]}G]";

        screen.DrawText(2, 6, $"1. Shield : {sInfo}");
        screen.DrawText(2, 8, $"2. Laser  : {lInfo}");
        screen.DrawText(2, 10, $"3. Bomb   : {bInfo}");

        if (!string.IsNullOrEmpty(_message))
            screen.DrawText(2, 13, _message);

        screen.DrawText(2, 16, "1~3: Buy   ESC: Back");
    }
}

// 상점에서 돌아올 때 골드가 다시 더해지지 않도록 하는 결과 화면
class ResultSceneReturn : Scene
{
    private readonly bool _cleared;
    private readonly float _time;

    public ResultSceneReturn(bool cleared, float time)
    {
        _cleared = cleared;
        _time = time;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.R) ChangeTo(new PlayScene());
        if (key == ConsoleKey.S) ChangeTo(new ShopScene(_cleared, _time));
        if (key == ConsoleKey.Enter || key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        int score = (int)(_time * 10) + (_cleared ? 500 : 0);
        screen.DrawText(9, 5, _cleared ? "CLEAR!" : "GAME OVER");
        screen.DrawText(9, 7, $"TIME  {_time:0.0}s");
        screen.DrawText(9, 8, $"SCORE {score}");
        screen.DrawText(9, 9, $"TOTAL {GameData.Gold}G");
        screen.DrawText(3, 12, "R: retry   S: shop");
        screen.DrawText(3, 13, "ENTER / ESC: title");
    }
}
