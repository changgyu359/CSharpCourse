namespace ConsoleEngine;

public class PlatformerGame : GameBase
{
    private const int Width = 50;
    private const int Height = 20;

    private readonly Level _level;
    private readonly Player _player;
    private GameState _state = GameState.Playing;
    private int _score;

    public PlatformerGame() : base(Width, Height, framesPerSecond: 20)
    {
        ShowStats = true;
        _level = new Level(Width, Height);
        _player = new Player(_level.SpawnX, _level.SpawnY);

        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
        Keys.Bind(ConsoleKey.A, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.D, new MoveCommand(this, +1));
    }

    public void MovePlayer(int dx)
    {
        if (_state != GameState.Playing) return;
        int nextX = _player.X + dx;
        if (nextX >= 0 && nextX < Width)
            _player.X = nextX;
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) Quit();
    }

    private void Restart()
    {
        _level.BuildDefaultStage();
        _player.Reset(_level.SpawnX, _level.SpawnY);
        _score = 0;
        _state = GameState.Playing;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) Restart();
            return;
        }

        // 점프 입력 (Spacebar, UpArrow, W 지원)
        if (Keyboard.WasPressed(ConsoleKey.Spacebar) ||
            Keyboard.WasPressed(ConsoleKey.UpArrow) ||
            Keyboard.WasPressed(ConsoleKey.W))
        {
            _player.Jump();
        }

        // 수직 이동 및 발판 착지 판정
        float prevY = _player.Y;
        _player.ApplyGravity(deltaTime);
        float nextY = prevY + _player.Vy * deltaTime;

        if (_player.Vy >= 0f)
        {
            Platform? landed = _level.FindLandingPlatform(_player.X, prevY, nextY);
            if (landed != null)
            {
                _player.Y = landed.Y - 1;
                _player.Vy = 0f;
                _player.IsGrounded = true;
            }
            else
            {
                _player.Y = nextY;
                _player.IsGrounded = _level.HasGroundAt(_player.X, _player.GridY);
            }
        }
        else
        {
            _player.Y = nextY;
            _player.IsGrounded = false;
        }

        // 낭떠러지 추락 판정
        if (_player.GridY >= Height)
        {
            _state = GameState.GameOver;
            return;
        }

        // 코인 획득 판정
        foreach (var coin in _level.Coins)
        {
            if (!coin.Collected && coin.X == _player.X && coin.Y == _player.GridY)
            {
                coin.Collected = true;
                _score += 100;
            }
        }

        // 적 이동 및 충돌 판정
        foreach (var enemy in _level.Enemies)
        {
            enemy.Update(deltaTime);
            if (enemy.GridX == _player.X && enemy.Y == _player.GridY)
            {
                _state = GameState.GameOver;
                return;
            }
        }

        // 목표 지점 도달 판정
        if (_player.X == _level.GoalX && _player.GridY == _level.GoalY)
        {
            _state = GameState.Clear;
        }
    }

    protected override void Render(Screen screen)
    {
        // 1. 발판 및 바닥 렌더링
        foreach (var p in _level.Platforms)
        {
            for (int i = 0; i < p.Width; i++)
                screen.Draw(p.X + i, p.Y, p.Tile);
        }

        // 2. 코인 렌더링
        foreach (var coin in _level.Coins)
        {
            if (!coin.Collected)
                screen.Draw(coin.X, coin.Y, '$');
        }

        // 3. 목표 깃발 렌더링
        screen.Draw(_level.GoalX, _level.GoalY, 'F');

        // 4. 적 렌더링
        foreach (var enemy in _level.Enemies)
            screen.Draw(enemy.GridX, enemy.Y, 'M');

        // 5. 플레이어 렌더링
        screen.Draw(_player.X, _player.GridY, '@');

        // 6. UI 렌더링
        screen.DrawText(0, 0, $"SCORE: {_score}");
        screen.DrawText(0, 1, "MOVE: A/D or <-/-> | JUMP: SPACE/W");

        if (_state == GameState.GameOver)
            screen.DrawText(14, 9, "GAME OVER - Press R");
        if (_state == GameState.Clear)
            screen.DrawText(15, 9, "STAGE CLEAR! - R");
    }
}
