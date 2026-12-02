using System;
using ConsoleEngine;

// 결과: 성공·실패와 버틴 시간. R은 다시, S는 상점, Enter·Esc는 타이틀로
class ResultScene : Scene
{
    private readonly bool _cleared;
    private readonly float _time;
    private readonly int _score;
    private readonly int _earnedGold;

    public ResultScene(bool cleared, float time)
    {
        _cleared = cleared;
        _time = time;

        _score = (int)(_time * 10) + (_cleared ? 500 : 0);
        _earnedGold = _score / 2;
        GameData.Gold += _earnedGold;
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
        screen.DrawText(9, 5, _cleared ? "CLEAR!" : "GAME OVER");
        screen.DrawText(9, 7, $"TIME  {_time:0.0}s");
        screen.DrawText(9, 8, $"SCORE {_score}");
        screen.DrawText(9, 9, $"+{_earnedGold}G (TOTAL {GameData.Gold}G)");
        screen.DrawText(3, 12, "R: retry   S: shop");
        screen.DrawText(3, 13, "ENTER / ESC: title");
    }
}
