using System;
using System.Collections.Generic;
using ConsoleEngine;
using DodgeGame;

// 플레이: 협동 실습 피하기 게임의 규칙 그대로. 끝나면 결과 장면으로 바꾼다
class PlayScene : Scene
{
    private const float SpawnInterval = 0.3f;      // 규칙 3
    private const float ItemSpawnInterval = 10f;   // 10초마다 아이템 드랍 시도
    private const float FallSpeed = 10f;
    private const float GoalSeconds = 60f;         // 최종 목표

    private readonly List<IConsumable> _fallingObjects = new List<IConsumable>();
    private int _playerX = Arena.Width / 2;
    private float _spawnTimer;
    private float _itemTimer = ItemSpawnInterval;
    private float _time;

    private bool _hasShield = false;
    private float _laserTimer = 0f;
    private string _statusMessage = "";
    private float _messageTimer = 0f;

    public PlayScene()
    {
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    public void MovePlayer(int dx)
    {
        int x = _playerX + dx;
        if (x >= 0 && x < Arena.Width) _playerX = x;     // 규칙 2
    }

    public void HitByRock()
    {
        if (_hasShield)
        {
            _hasShield = false;
            ShowMessage("SHIELD BLOCKED!");
        }
        else
        {
            ChangeTo(new ResultScene(false, _time));  // 규칙 4
        }
    }

    public void ApplyItem(ItemType type)
    {
        switch (type)
        {
            case ItemType.Shield:
                _hasShield = true;
                ShowMessage("SHIELD ON!");
                break;
            case ItemType.Laser:
                _laserTimer = 3.0f;
                ShowMessage("LASER ACTIVE!");
                break;
            case ItemType.Bomb:
                _fallingObjects.RemoveAll(obj => obj is Rock);
                ShowMessage("BOMB! ROCKS CLEARED!");
                break;
        }
    }

    private void ShowMessage(string msg)
    {
        _statusMessage = msg;
        _messageTimer = 1.5f;
    }

    private void TrySpawnItem()
    {
        int roll = Random.Shared.Next(100); // 0 ~ 99
        int s = GameData.ShieldChance;
        int l = GameData.LaserChance;
        int b = GameData.BombChance;

        if (roll < s)
            _fallingObjects.Add(new Item(Random.Shared.Next(Arena.Width), ItemType.Shield));
        else if (roll < s + l)
            _fallingObjects.Add(new Item(Random.Shared.Next(Arena.Width), ItemType.Laser));
        else if (roll < s + l + b)
            _fallingObjects.Add(new Item(Random.Shared.Next(Arena.Width), ItemType.Bomb));
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.P) PushScene(new PauseScene());     // 위에 겹친다
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        if (_time >= GoalSeconds)
        {
            ChangeTo(new ResultScene(true, _time));
            return;
        }

        if (_messageTimer > 0f)
        {
            _messageTimer -= deltaTime;
            if (_messageTimer <= 0f) _statusMessage = "";
        }

        if (_laserTimer > 0f)
        {
            _laserTimer -= deltaTime;
            // 플레이어 열(X)에 있는 돌을 레이저로 즉시 제거
            _fallingObjects.RemoveAll(obj => obj is Rock && obj.X == _playerX);
        }

        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            _fallingObjects.Add(new Rock(Random.Shared.Next(Arena.Width)));
            _spawnTimer = SpawnInterval;
        }

        _itemTimer -= deltaTime;
        if (_itemTimer <= 0f)
        {
            TrySpawnItem();
            _itemTimer = ItemSpawnInterval;
        }

        for (int i = _fallingObjects.Count - 1; i >= 0; i--)
        {
            IConsumable obj = _fallingObjects[i];
            obj.Y += FallSpeed * deltaTime;

            if ((int)obj.Y == Arena.Height - 1 && obj.X == _playerX)
            {
                _fallingObjects.RemoveAt(i);
                obj.OnConsume(this);

                // 폭탄 등으로 인해 리스트가 비워졌거나 인덱스를 벗어나면 루프 종료
                if (i >= _fallingObjects.Count) break;
                continue;
            }

            if (obj.Y >= Arena.Height)
            {
                _fallingObjects.RemoveAt(i);
            }
        }
    }

    public override void Render(Screen screen)
    {
        if (_laserTimer > 0f)
        {
            for (int y = 0; y < Arena.Height - 1; y++)
                screen.Draw(_playerX, y, '|');
        }

        foreach (IConsumable obj in _fallingObjects)
            screen.Draw(obj.X, (int)obj.Y, obj.Symbol);

        screen.Draw(_playerX, Arena.Height - 1, _hasShield ? 'O' : '@');
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}");
        screen.DrawText(0, 1, $"P: pause | SHD:{(_hasShield ? "ON" : "OFF")}");
        if (!string.IsNullOrEmpty(_statusMessage))
            screen.DrawText(0, 2, _statusMessage);
    }
}
