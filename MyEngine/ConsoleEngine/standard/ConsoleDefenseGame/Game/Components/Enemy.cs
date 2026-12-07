using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Components;

public enum EnemyType
{
    Grunt,
    Runner,
    Tank
}

public class Enemy : Component
{
    public EnemyType Type { get; set; }
    public int MaxHp { get; set; }
    public int CurrentHp { get; set; }
    public float MoveSpeed { get; set; }
    public int WallDamage { get; set; }
    public int ScoreReward { get; set; }
    public int GoldReward { get; set; }
    public bool IsDead => CurrentHp <= 0;

    private float _attackCooldown = 0.8f;
    private float _attackTimer;
    private float _hitFlashTimer;
    private ConsoleColor _baseColor;
    private SpriteRenderer? _sprite;
    private readonly Action<Enemy> _onDeathCallback;
    private readonly Action<float, float> _spawnExplosionCallback;

    public Enemy(EnemyType type, int stage, Action<Enemy> onDeath, Action<float, float> spawnExplosion)
    {
        Type = type;
        _onDeathCallback = onDeath;
        _spawnExplosionCallback = spawnExplosion;

        float scale = 1f + (stage - 1) * 0.25f;

        switch (type)
        {
            case EnemyType.Grunt:
                MaxHp = (int)(30 * scale);
                MoveSpeed = 6.5f + stage * 0.3f;
                WallDamage = (int)(12 * scale);
                ScoreReward = 100;
                GoldReward = 12;
                _baseColor = ConsoleColor.Green;
                break;

            case EnemyType.Runner:
                MaxHp = (int)(20 * scale);
                MoveSpeed = 12.5f + stage * 0.4f;
                WallDamage = (int)(8 * scale);
                ScoreReward = 150;
                GoldReward = 16;
                _baseColor = ConsoleColor.Magenta;
                break;

            case EnemyType.Tank:
                MaxHp = (int)(110 * scale);
                MoveSpeed = 3.5f + stage * 0.2f;
                WallDamage = (int)(30 * scale);
                ScoreReward = 350;
                GoldReward = 35;
                _baseColor = ConsoleColor.DarkYellow;
                break;
        }

        CurrentHp = MaxHp;
    }

    public override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
        if (_sprite != null)
        {
            _sprite.Color = _baseColor;
        }
    }

    public override void Update(float deltaTime)
    {
        if (_hitFlashTimer > 0f)
        {
            _hitFlashTimer -= deltaTime;
            if (_hitFlashTimer <= 0f && _sprite != null)
            {
                _sprite.Color = _baseColor;
            }
        }

        if (_attackTimer > 0f)
        {
            _attackTimer -= deltaTime;
        }

        // 성벽(X=9)에 닿기 전까지 왼쪽으로 전진
        if (GameObject.X > 9f)
        {
            GameObject.X -= MoveSpeed * deltaTime;
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        CurrentHp -= amount;
        _hitFlashTimer = 0.08f;
        if (_sprite != null)
        {
            _sprite.Color = ConsoleColor.White;
        }

        if (CurrentHp <= 0)
        {
            CurrentHp = 0;
            _spawnExplosionCallback(GameObject.X, GameObject.Y);
            _onDeathCallback(this);
            GameObject.Destroy();
        }
    }

    public override void OnCollisionEnter(Collider other)
    {
        if (IsDead) return;

        if (other.GameObject.Tag == "Wall")
        {
            // 성벽 위치 고정 및 주기적 타격
            GameObject.X = MathF.Max(GameObject.X, other.Bounds.Right);
            if (_attackTimer <= 0f)
            {
                var wall = other.GameObject.GetComponent<DefenseWall>();
                wall?.TakeDamage(WallDamage);
                _attackTimer = _attackCooldown;
            }
        }
    }
}
