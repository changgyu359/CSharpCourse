using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Entities;

public enum EnemyType
{
    Goblin,
    Knight,
    Ogre
}

public class EnemyBehavior : Component
{
    public EnemyType Type { get; }
    public int MaxHp { get; }
    public int CurrentHp { get; private set; }
    public int RewardGold { get; }
    public int RewardScore { get; }
    public int WallDamage { get; }

    private readonly float _speed;
    private readonly float _wallX;
    private readonly Action<EnemyBehavior> _onKilled;
    private readonly Action<int> _onHitWall;

    private SpriteRenderer? _sprite;
    private float _hitFlashTimer;
    private ConsoleColor _baseColor;
    private bool _hasReachedWall;

    public EnemyBehavior(
        EnemyType type,
        int maxHp,
        float speed,
        int rewardGold,
        int rewardScore,
        int wallDamage,
        float wallX,
        Action<EnemyBehavior> onKilled,
        Action<int> onHitWall)
    {
        Type = type;
        MaxHp = maxHp;
        CurrentHp = maxHp;
        _speed = speed;
        RewardGold = rewardGold;
        RewardScore = rewardScore;
        WallDamage = wallDamage;
        _wallX = wallX;
        _onKilled = onKilled;
        _onHitWall = onHitWall;
    }

    public override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
        if (_sprite == null) return;

        if (Type == EnemyType.Goblin)
        {
            _baseColor = ConsoleColor.Green;
            _sprite.Color = _baseColor;
            _sprite.AddClip(new SpriteAnimationClip("Walk", new List<string[]>
            {
                new[]
                {
                    " (o.o) ",
                    "<|===|>",
                    " d   b "
                },
                new[]
                {
                    " (o.o) ",
                    "-|===|-",
                    "  d b  "
                }
            }, 0.2f));
        }
        else if (Type == EnemyType.Knight)
        {
            _baseColor = ConsoleColor.Yellow;
            _sprite.Color = _baseColor;
            _sprite.AddClip(new SpriteAnimationClip("Walk", new List<string[]>
            {
                new[]
                {
                    " [###] ",
                    "|[O_O]|",
                    " |===| ",
                    " d   b "
                },
                new[]
                {
                    " [###] ",
                    "|[O_O]|",
                    " |===| ",
                    "  d b  "
                }
            }, 0.25f));
        }
        else
        {
            _baseColor = ConsoleColor.Red;
            _sprite.Color = _baseColor;
            _sprite.AddClip(new SpriteAnimationClip("Walk", new List<string[]>
            {
                new[]
                {
                    "  [@@@@@]  ",
                    " <|(X_X)|> ",
                    "  |#####|  ",
                    "  |=====|  ",
                    "  dd   bb  "
                },
                new[]
                {
                    "  [@@@@@]  ",
                    " -|(X_X)|- ",
                    "  |#####|  ",
                    "  |=====|  ",
                    "   dd bb   "
                }
            }, 0.3f));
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

        if (_hasReachedWall) return;

        GameObject.X -= _speed * deltaTime;
        if (GameObject.X <= _wallX)
        {
            _hasReachedWall = true;
            _onHitWall(WallDamage);
            GameObject.Destroy();
        }
    }

    public void TakeDamage(int amount)
    {
        if (GameObject.IsDestroyed) return;

        CurrentHp -= amount;
        _hitFlashTimer = 0.1f;
        if (_sprite != null)
        {
            _sprite.Color = ConsoleColor.White;
        }

        if (CurrentHp <= 0)
        {
            _onKilled(this);
            GameObject.Destroy();
        }
    }
}
