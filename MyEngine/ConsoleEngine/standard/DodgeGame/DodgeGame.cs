using ConsoleEngine;

class DodgeGame : GameBase
{
    private const int Width = 30;
    private const int Height = 20;
    private const float SpawnInterval = 0.3f;
    private const float RockSpeed = 10f;
    private const float GoalSeconds = 60f;

    // 차징 공격 관련 상수
    private const float MaxChargeTime = 1.2f;      // 풀차징까지 걸리는 시간(초)
    private const float ReleaseGraceTime = 0.55f;  // 키를 뗐다고 판단하는 대기 시간 (OS 키 반복 지연 고려)
    private const float BeamDisplayDuration = 0.15f;

    private readonly List<Rock> _rocks = new List<Rock>();
    private int _playerX = Width / 2;
    private float _spawnTimer;
    private float _time;
    private GameState _state = GameState.Playing;

    private bool _heavy;
    private bool _wasd;

    // 홀드 차징 상태 변수
    private bool _isCharging;
    private float _chargeTimer;
    private float _releaseTimer; // 키 입력이 끊긴 시간을 재는 타이머
    private float _beamTimer;
    private int _beamX;
    private int _beamWidth;

    public DodgeGame() : base(Width, Height)
    {
        ShowStats = true;
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    public void MovePlayer(int dx)
    {
        if (_state != GameState.Playing) return;
        int x = _playerX + dx;
        if (x >= 0 && x < Width) _playerX = x;
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) Quit();
        if (key == ConsoleKey.K) SwapControls();
    }

    private void FireChargedShot()
    {
        // 충전 시간에 따라 공격 범위(너비) 결정
        bool isFullCharge = _chargeTimer >= MaxChargeTime;
        _beamWidth = isFullCharge ? 1 : 0; // 풀차지: 좌우 1칸씩 총 3칸, 일반: 1칸
        _beamX = _playerX;
        _beamTimer = BeamDisplayDuration;

        // 범위 내의 돌 모두 제거
        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            if (Math.Abs(_rocks[i].X - _beamX) <= _beamWidth)
            {
                _rocks.RemoveAt(i);
            }
        }

        // 차징 상태 초기화
        _isCharging = false;
        _chargeTimer = 0f;
        _releaseTimer = 0f;
    }

    private void SwapControls()
    {
        if (_wasd)
        {
            Keys.Rebind(ConsoleKey.A, ConsoleKey.LeftArrow);
            Keys.Rebind(ConsoleKey.D, ConsoleKey.RightArrow);
        }
        else
        {
            Keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A);
            Keys.Rebind(ConsoleKey.RightArrow, ConsoleKey.D);
        }
        _wasd = !_wasd;
    }

    private void Restart()
    {
        _rocks.Clear();
        _playerX = Width / 2;
        _spawnTimer = 0f;
        _time = 0f;
        _isCharging = false;
        _chargeTimer = 0f;
        _releaseTimer = 0f;
        _beamTimer = 0f;
        _state = GameState.Playing;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) Restart();
            return;
        }

        if (_heavy) Thread.Sleep(70);
        if (_state != GameState.Playing) return;

        _time += deltaTime;
        if (_time >= GoalSeconds)
        {
            _state = GameState.Clear;
            return;
        }

        // --- 홀드 차징 로직 시작 ---
        if (Keyboard.WasPressed(ConsoleKey.Spacebar))
        {
            // 스페이스바가 눌려있거나 반복 입력이 들어오는 중
            _isCharging = true;
            _releaseTimer = ReleaseGraceTime; // 손을 떼기 전까지 타이머 계속 갱신
        }

        if (_isCharging)
        {
            // 차징 게이지 상승
            _chargeTimer = Math.Min(_chargeTimer + deltaTime, MaxChargeTime);

            // 키 입력이 안 들어오면 유예 시간 감소
            _releaseTimer -= deltaTime;

            // 유예 시간이 다 닳으면 키에서 손을 뗀 것으로 간주하고 발사
            if (_releaseTimer <= 0f)
            {
                FireChargedShot();
            }
        }
        // --- 홀드 차징 로직 끝 ---

        if (_beamTimer > 0f)
        {
            _beamTimer -= deltaTime;
        }

        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            _rocks.Add(new Rock(Random.Shared.Next(Width)));
            _spawnTimer = SpawnInterval;
        }

        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            Rock rock = _rocks[i];
            rock.Y += RockSpeed * deltaTime;
            if ((int)rock.Y == Height - 1 && rock.X == _playerX)
                _state = GameState.GameOver;
            if (rock.Y >= Height) _rocks.RemoveAt(i);
        }
    }

    protected override void Render(Screen screen)
    {
        // 1. 레이저 이펙트 그리기
        if (_beamTimer > 0f)
        {
            char beamChar = _beamWidth > 0 ? '#' : '|';
            for (int dx = -_beamWidth; dx <= _beamWidth; dx++)
            {
                int drawX = _beamX + dx;
                if (drawX >= 0 && drawX < Width)
                {
                    for (int y = 0; y < Height - 1; y++)
                        screen.Draw(drawX, y, beamChar);
                }
            }
        }

        // 2. 떨어지는 돌 그리기
        foreach (Rock rock in _rocks)
            screen.Draw(rock.X, (int)rock.Y, '*');

        // 3. 플레이어 그리기 (차징 진행도에 따라 모양 변화: @ -> o -> O -> W)
        char playerChar = '@';
        if (_isCharging)
        {
            float ratio = _chargeTimer / MaxChargeTime;
            if (ratio >= 1.0f) playerChar = 'W';
            else if (ratio >= 0.5f) playerChar = 'O';
            else playerChar = 'o';
        }
        screen.Draw(_playerX, Height - 1, playerChar);

        // 4. UI 텍스트
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}");
        screen.DrawText(0, 1, _wasd ? "MOVE A/D (K)" : "MOVE <-/-> (K)");

        // 차징 게이지 시각적 바([||||  ]) 표시
        if (_isCharging)
        {
            int filled = (int)(_chargeTimer / MaxChargeTime * 10);
            string bar = new string('|', filled).PadRight(10, '.');
            screen.DrawText(0, 2, $"[{bar}]");
        }
        else
        {
            screen.DrawText(0, 2, "HOLD SPACE: Charge");
        }

        if (_state == GameState.GameOver)
            screen.DrawText(5, 9, "GAME OVER - R: retry");
        if (_state == GameState.Clear)
            screen.DrawText(6, 9, "CLEAR! - R: retry");
    }
}
