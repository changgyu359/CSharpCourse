using ConsoleDefenseGame.Engine;
using ConsoleDefenseGame.Game.Components;

namespace ConsoleDefenseGame.Game.Scenes;

public class GameplayScene : Scene
{
    private DefenseWall _wall = null!;
    private int _score;
    private int _earnedGold;
    private int _enemiesToSpawn;
    private int _enemiesKilled;
    private int _totalWaveEnemies;
    private float _spawnTimer;
    private float _spawnInterval;
    private readonly Random _rng = new();

    public override void Enter()
    {
        int stage = GameData.Stage;
        _score = 0;
        _earnedGold = 0;
        _enemiesKilled = 0;
        _totalWaveEnemies = 10 + stage * 4;
        _enemiesToSpawn = _totalWaveEnemies;
        _spawnInterval = MathF.Max(0.65f, 1.8f - stage * 0.12f);
        _spawnTimer = 0.5f;

        // 1. 방어 성벽 생성 (스프라이트 크기 4x22에 맞춰 자동 Collider 적용)
        var wallObj = new GameObject("DefenseWall", "Wall", 5, 4);
        var wallSprite = wallObj.AddComponent(new SpriteRenderer { Color = ConsoleColor.Blue });
        wallSprite.AddClip(SpriteLibrary.WallNormal);
        wallSprite.AddClip(SpriteLibrary.WallDamaged);
        _wall = wallObj.AddComponent(new DefenseWall());
        wallObj.AddComponent(new Collider { AutoFitToSprite = true });
        Instantiate(wallObj);

        // 2. 플레이어 포탑 생성 (스프라이트 크기 5x3)
        var playerObj = new GameObject("PlayerTurret", "Player", 10, 14);
        var playerSprite = playerObj.AddComponent(new SpriteRenderer { Color = ConsoleColor.Cyan });
        playerSprite.AddClip(SpriteLibrary.TurretIdle);
        playerSprite.AddClip(SpriteLibrary.TurretShoot);
        playerObj.AddComponent(new PlayerTurret(SpawnBullet));
        Instantiate(playerObj);
    }

    private void SpawnBullet(float x, float y)
    {
        var bulletObj = new GameObject("Bullet", "Bullet", x, y);
        var sprite = bulletObj.AddComponent(new SpriteRenderer { Color = ConsoleColor.Yellow });
        sprite.AddClip(SpriteLibrary.BulletFly);
        bulletObj.AddComponent(new Bullet { Damage = GameData.BulletDamage });
        // 스프라이트 크기(3x1)에 정확히 맞춰 충돌 판정
        bulletObj.AddComponent(new Collider { AutoFitToSprite = true });
        Instantiate(bulletObj);
    }

    private void SpawnExplosion(float x, float y)
    {
        var expObj = new GameObject("Explosion", "Effect", x, y);
        var sprite = expObj.AddComponent(new SpriteRenderer { Color = ConsoleColor.Red });
        sprite.AddClip(SpriteLibrary.ExplosionClip);
        expObj.AddComponent(new Explosion());
        Instantiate(expObj);
    }

    private void SpawnEnemy()
    {
        int roll = _rng.Next(100);
        EnemyType type = EnemyType.Grunt;
        SpriteAnimationClip clip = SpriteLibrary.GruntWalk;

        if (GameData.Stage >= 2 && roll < 30)
        {
            type = EnemyType.Runner;
            clip = SpriteLibrary.RunnerWalk;
        }
        else if (GameData.Stage >= 2 && roll >= 78)
        {
            type = EnemyType.Tank;
            clip = SpriteLibrary.TankWalk;
        }

        int maxSpawnY = type == EnemyType.Tank ? GameEngine.ScreenHeight - 6 : GameEngine.ScreenHeight - 4;
        float spawnY = _rng.Next(4, maxSpawnY);

        var enemyObj = new GameObject($"Enemy_{type}", "Enemy", GameEngine.ScreenWidth - 7, spawnY);
        var sprite = enemyObj.AddComponent(new SpriteRenderer());
        sprite.AddClip(clip);

        enemyObj.AddComponent(new Enemy(type, GameData.Stage, OnEnemyKilled, SpawnExplosion));
        // 적 스프라이트 크기(4x2, 5x2, 6x4)에 맞춰 자동으로 충돌 박스 결정
        enemyObj.AddComponent(new Collider { AutoFitToSprite = true });
        Instantiate(enemyObj);
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        _enemiesKilled++;
        _score += enemy.ScoreReward;
        _earnedGold += enemy.GoldReward;
    }

    public override void Update(float deltaTime)
    {
        // 적 스폰 타이머
        if (_enemiesToSpawn > 0)
        {
            _spawnTimer -= deltaTime;
            if (_spawnTimer <= 0f)
            {
                SpawnEnemy();
                _enemiesToSpawn--;
                _spawnTimer = _spawnInterval;
            }
        }

        base.Update(deltaTime);

        // 패배 조건: 성벽 파괴
        if (_wall.IsDestroyedWall)
        {
            FinishStage(cleared: false);
            return;
        }

        // 승리 조건: 모든 웨이브 적 처치
        if (_enemiesToSpawn == 0 && _enemiesKilled >= _totalWaveEnemies)
        {
            FinishStage(cleared: true);
        }
    }

    private void FinishStage(bool cleared)
    {
        int clearBonus = cleared ? 50 * GameData.Stage : 0;
        GameData.LastStageCleared = cleared;
        GameData.LastScore = _score;
        GameData.LastEarnedGold = _earnedGold + clearBonus;
        GameData.Gold += GameData.LastEarnedGold;

        if (cleared)
        {
            GameData.Stage++;
        }

        SceneManager.LoadScene(new ResultScene());
    }

    public override void Render(ScreenBuffer buffer)
    {
        // 상단 HUD
        string topLine = new string('-', GameEngine.ScreenWidth);
        buffer.DrawText(0, 0, topLine, ConsoleColor.DarkGray);
        buffer.DrawText(2, 1, $"STAGE: {GameData.Stage}", ConsoleColor.Cyan);
        buffer.DrawText(16, 1, $"WALL HP: {_wall.CurrentHp}/{_wall.MaxHp}",
            _wall.CurrentHp <= _wall.MaxHp * 0.4f ? ConsoleColor.Red : ConsoleColor.Green);
        buffer.DrawText(40, 1, $"ENEMIES: {_enemiesKilled}/{_totalWaveEnemies}", ConsoleColor.Yellow);
        buffer.DrawText(61, 1, $"SCORE: {_score}", ConsoleColor.White);
        buffer.DrawText(76, 1, $"GOLD: +{ _earnedGold}G", ConsoleColor.DarkYellow);
        buffer.DrawText(0, 2, topLine, ConsoleColor.DarkGray);

        // 하단 안내바
        buffer.DrawText(0, GameEngine.ScreenHeight - 2, topLine, ConsoleColor.DarkGray);
        buffer.DrawText(2, GameEngine.ScreenHeight - 1,
            $"[W/S] Move   [SPACE] Fire (DMG:{GameData.BulletDamage} | SHOT:{GameData.ProjectileCount})",
            ConsoleColor.Gray);

        base.Render(buffer);
    }
}
