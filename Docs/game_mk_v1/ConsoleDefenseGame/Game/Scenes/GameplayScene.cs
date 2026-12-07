using ConsoleDefenseGame.Engine;
using ConsoleDefenseGame.Game.Entities;

namespace ConsoleDefenseGame.Game.Scenes;

public class GameplayScene : Scene
{
    private const float WallX = 12f;
    private readonly Random _random = new Random();

    private DefenderController? _defender;
    private int _totalEnemiesToSpawn;
    private int _spawnedCount;
    private int _defeatedCount;
    private int _stageGoldEarned;

    private float _spawnTimer;
    private float _spawnInterval;
    private bool _stageEnding;

    public override void OnEnter()
    {
        _totalEnemiesToSpawn = 6 + GameData.Stage * 3;
        _spawnedCount = 0;
        _defeatedCount = 0;
        _stageGoldEarned = 0;
        _spawnInterval = Math.Max(0.75f, 2.2f - GameData.Stage * 0.18f);
        _spawnTimer = 0.8f;
        _stageEnding = false;

        // Castle Wall Visual
        GameObject wall = new GameObject("CastleWall", WallX - 2, 4);
        SpriteRenderer wallSr = wall.AddComponent(new SpriteRenderer());
        wallSr.Color = ConsoleColor.DarkYellow;
        wallSr.SetStaticSprite(new[]
        {
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|",
            "[#]",
            "|#|"
        });
        Instantiate(wall);

        // Player Defender
        GameObject player = new GameObject("PlayerDefender", 3, 12);
        player.Tag = "Player";
        player.AddComponent(new SpriteRenderer());
        player.AddComponent(new Collider { AutoFitToSprite = true });
        _defender = player.AddComponent(new DefenderController(this, 4f, 21f));
        Instantiate(player);
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        if (_stageEnding) return;

        if (GameData.CastleHp <= 0)
        {
            GameData.CastleHp = 0;
            GameData.LastStageCleared = false;
            GameData.LastEarnedGold = _stageGoldEarned;
            GameData.LastEnemiesDefeated = _defeatedCount;
            _stageEnding = true;
            SceneManager.LoadScene(new ResultScene());
            return;
        }

        if (_spawnedCount < _totalEnemiesToSpawn)
        {
            _spawnTimer -= deltaTime;
            if (_spawnTimer <= 0f)
            {
                SpawnEnemy();
                _spawnedCount++;
                _spawnTimer = _spawnInterval;
            }
        }
        else
        {
            bool anyEnemyAlive = false;
            for (int i = 0; i < _gameObjects.Count; i++)
            {
                if (_gameObjects[i].Tag == "Enemy" && !_gameObjects[i].IsDestroyed)
                {
                    anyEnemyAlive = true;
                    break;
                }
            }

            if (!anyEnemyAlive)
            {
                int clearBonus = 30 + GameData.Stage * 15;
                GameData.Gold += clearBonus;
                _stageGoldEarned += clearBonus;
                GameData.LastStageCleared = true;
                GameData.LastEarnedGold = _stageGoldEarned;
                GameData.LastEnemiesDefeated = _defeatedCount;
                _stageEnding = true;
                SceneManager.LoadScene(new ResultScene());
            }
        }
    }

    private void SpawnEnemy()
    {
        int roll = _random.Next(100);
        EnemyType type;
        int hp;
        float speed;
        int gold;
        int score;
        int damage;
        float spawnY;

        if (GameData.Stage >= 3 && roll < 25)
        {
            type = EnemyType.Ogre;
            hp = 85 + GameData.Stage * 20;
            speed = 4.2f + GameData.Stage * 0.2f;
            gold = 35;
            score = 300;
            damage = 30;
            spawnY = _random.Next(5, 19);
        }
        else if (GameData.Stage >= 2 && roll < 55)
        {
            type = EnemyType.Knight;
            hp = 45 + GameData.Stage * 12;
            speed = 6.5f + GameData.Stage * 0.3f;
            gold = 20;
            score = 150;
            damage = 20;
            spawnY = _random.Next(5, 20);
        }
        else
        {
            type = EnemyType.Goblin;
            hp = 22 + GameData.Stage * 8;
            speed = 9.5f + GameData.Stage * 0.4f;
            gold = 12;
            score = 80;
            damage = 12;
            spawnY = _random.Next(5, 21);
        }

        GameObject enemyObj = new GameObject($"Enemy_{type}", 78f, spawnY);
        enemyObj.Tag = "Enemy";
        enemyObj.AddComponent(new SpriteRenderer());
        // Collider automatically matches the sprite bounds of Goblin (7x3), Knight (7x4), or Ogre (11x5)
        enemyObj.AddComponent(new Collider { AutoFitToSprite = true });
        enemyObj.AddComponent(new EnemyBehavior(
            type,
            hp,
            speed,
            gold,
            score,
            damage,
            WallX,
            OnEnemyKilled,
            OnWallHit));

        Instantiate(enemyObj);
    }

    private void OnEnemyKilled(EnemyBehavior enemy)
    {
        _defeatedCount++;
        _stageGoldEarned += enemy.RewardGold;
        GameData.Gold += enemy.RewardGold;
        GameData.Score += enemy.RewardScore;
    }

    private void OnWallHit(int damage)
    {
        GameData.CastleHp = Math.Max(0, GameData.CastleHp - damage);
    }

    public override void Render(ConsoleRenderer renderer)
    {
        // Top HUD border
        renderer.DrawText(0, 0, new string('=', renderer.Width), ConsoleColor.DarkCyan);
        string hud = $" STAGE: {GameData.Stage}  |  WALL HP: {GameData.CastleHp}/{GameData.CastleMaxHp}  |  GOLD: {GameData.Gold}G  |  SCORE: {GameData.Score}  |  ENEMIES: {_defeatedCount}/{_totalEnemiesToSpawn}";
        renderer.DrawText(1, 1, hud, ConsoleColor.White);
        renderer.DrawText(0, 2, new string('=', renderer.Width), ConsoleColor.DarkCyan);

        // Ground line
        renderer.DrawText(0, 24, new string('-', renderer.Width), ConsoleColor.DarkGreen);

        base.Render(renderer);

        // Bottom Charge & Controls Bar
        int chargeBars = _defender != null ? (int)(_defender.ChargeRatio * 10) : 0;
        string gauge = "[" + new string('#', chargeBars) + new string('.', 10 - chargeBars) + "]";
        ConsoleColor gaugeColor = chargeBars >= 8 ? ConsoleColor.Yellow : ConsoleColor.Cyan;

        renderer.DrawText(2, 26, $"POWER CHARGE: {gauge}", gaugeColor);
        renderer.DrawText(32, 26, "W/S or Up/Down: Move  |  SPACE: Shoot / Hold+Release: Power Shot", ConsoleColor.Gray);
    }
}
