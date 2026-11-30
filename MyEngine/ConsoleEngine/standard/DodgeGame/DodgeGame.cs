using ConsoleEngine;

// 게임 v1.0 (태그 game-v1.0.0) — docs/system-plan.md의 규칙 ↔ 구현 대응표를 따른다
class DodgeGame : GameBase
{
    private const int Width = 30;             // 규칙 1: 30×20칸
    private const int Height = 20;
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;
    private const float GoalSeconds = 60f;    // 최종 목표

    private readonly List<Rock> _rocks = new List<Rock>();
    private int _playerX = Width / 2;         // 맨 아래 줄 가운데
    private float _spawnTimer;
    private float _time;
    private GameState _state = GameState.Playing;

    private bool _heavy;                      // 실험: 무거운 프레임 흉내
    private float _speedMultiplier = 1f;      // 게임 배속 (기본 1배속)

    public DodgeGame() : base(Width, Height)
    {
        ShowStats = true;                     // v0.3.0: FPS 보기
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) Quit();            // 규칙 6
        if (key == ConsoleKey.H) _heavy = !_heavy;       // 실험 켜고 끄기

        // 배속 단축키 (1, 2, 3 및 넘패드 1, 2, 3 지원)
        if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1) _speedMultiplier = 1f;
        if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2) _speedMultiplier = 2f;
        if (key == ConsoleKey.D3 || key == ConsoleKey.NumPad3) _speedMultiplier = 3f;

        if (_state != GameState.Playing)
        {
            if (key == ConsoleKey.R) Restart();
            return;
        }
        if (key == ConsoleKey.LeftArrow && _playerX > 0) _playerX--;
        if (key == ConsoleKey.RightArrow && _playerX < Width - 1)
            _playerX++;                                   // 규칙 2
    }

    private void Restart()
    {
        _rocks.Clear();
        _playerX = Width / 2;
        _spawnTimer = 0f;
        _time = 0f;
        _speedMultiplier = 1f;                // 재시작 시 1배속 초기화
        _state = GameState.Playing;
    }

    protected override void Update(float deltaTime)
    {
        if (_heavy) Thread.Sleep(70);         // 프레임마다 70ms 더 걸리게
        if (_state != GameState.Playing) return;

        // 배속이 적용된 deltaTime 계산
        float scaledDeltaTime = deltaTime * _speedMultiplier;

        _time += scaledDeltaTime;
        if (_time >= GoalSeconds)
        {
            _state = GameState.Clear;
            return;
        }
        _spawnTimer -= scaledDeltaTime;
        if (_spawnTimer <= 0f)
        {
            _rocks.Add(new Rock(Random.Shared.Next(Width)));
            _spawnTimer = SpawnInterval;
        }
        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            Rock rock = _rocks[i];
            rock.Y += RockSpeed * scaledDeltaTime;       // 배속에 비례한 낙하 속도
            if ((int)rock.Y == Height - 1 && rock.X == _playerX)
                _state = GameState.GameOver;              // 규칙 4
            if (rock.Y >= Height) _rocks.RemoveAt(i);
        }
    }

    protected override void Render(Screen screen)
    {
        foreach (Rock rock in _rocks)
            screen.Draw(rock.X, (int)rock.Y, '*');
        screen.Draw(_playerX, Height - 1, '@');
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds} ({_speedMultiplier}x)");
        screen.DrawText(0, 1, _heavy ? "HEAVY ON (H)" : "H: heavy test | 1-3: speed");
        if (_state == GameState.GameOver)
            screen.DrawText(5, 9, "GAME OVER - R: retry");
        if (_state == GameState.Clear)
            screen.DrawText(6, 9, "CLEAR! - R: retry");
    }
}
