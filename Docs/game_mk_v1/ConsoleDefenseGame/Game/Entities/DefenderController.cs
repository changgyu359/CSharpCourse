using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Entities;

public class DefenderController : Component
{
    private readonly Scene _scene;
    private readonly float _minY;
    private readonly float _maxY;
    private readonly float _moveSpeed = 16f;

    private SpriteRenderer? _sprite;
    private float _cooldownTimer;
    private float _chargeTime;
    private float _fireAnimTimer;

    public float ChargeRatio => Math.Clamp(_chargeTime / 0.8f, 0f, 1f);
    public bool IsCharging => _chargeTime > 0.05f;

    public DefenderController(Scene scene, float minY, float maxY)
    {
        _scene = scene;
        _minY = minY;
        _maxY = maxY;
    }

    public override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
        if (_sprite != null)
        {
            _sprite.Color = ConsoleColor.Cyan;
            _sprite.AddClip(new SpriteAnimationClip("Idle", new List<string[]>
            {
                new[]
                {
                    " [==] ",
                    "|@@@@|==",
                    " [==] "
                },
                new[]
                {
                    " [==] ",
                    "|@OO@|==",
                    " [==] "
                }
            }, 0.35f));

            _sprite.AddClip(new SpriteAnimationClip("Fire", new List<string[]>
            {
                new[]
                {
                    " [==] ",
                    "|****|==>",
                    " [==] "
                },
                new[]
                {
                    " [==] ",
                    "|@@@@|==",
                    " [==] "
                }
            }, 0.1f, false));
        }
    }

    public override void Update(float deltaTime)
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= deltaTime;
        }

        if (_fireAnimTimer > 0f)
        {
            _fireAnimTimer -= deltaTime;
            if (_fireAnimTimer <= 0f)
            {
                _sprite?.Play("Idle");
            }
        }

        // Held state: smooth continuous vertical movement
        float moveDir = 0f;
        if (Input.GetKey(ConsoleKey.UpArrow) || Input.GetKey(ConsoleKey.W))
        {
            moveDir -= 1f;
        }
        if (Input.GetKey(ConsoleKey.DownArrow) || Input.GetKey(ConsoleKey.S))
        {
            moveDir += 1f;
        }

        if (moveDir != 0f)
        {
            GameObject.Y = Math.Clamp(GameObject.Y + moveDir * _moveSpeed * deltaTime, _minY, _maxY);
        }

        // Pressed state: instant normal shot
        if (Input.GetKeyDown(ConsoleKey.Spacebar) && _cooldownTimer <= 0f)
        {
            FireNormalShot();
            _cooldownTimer = GameData.FireCooldown;
        }

        // Held state: charge power shot
        if (Input.GetKey(ConsoleKey.Spacebar))
        {
            _chargeTime += deltaTime;
            if (_sprite != null)
            {
                _sprite.Color = ChargeRatio >= 1f ? ConsoleColor.Yellow : ConsoleColor.Cyan;
            }
        }

        // Released state: unleash charged power shot if held long enough
        if (Input.GetKeyUp(ConsoleKey.Spacebar))
        {
            if (_chargeTime >= 0.6f)
            {
                FireChargedShot();
                _cooldownTimer = GameData.FireCooldown * 0.8f;
            }
            _chargeTime = 0f;
            if (_sprite != null)
            {
                _sprite.Color = ConsoleColor.Cyan;
            }
        }
    }

    private void FireNormalShot()
    {
        TriggerFireAnimation();
        float spawnX = GameObject.X + 8f;
        float centerY = GameObject.Y + 1f;

        if (GameData.MultiShotLevel == 1)
        {
            SpawnBullet(spawnX, centerY, 0f, GameData.AttackDamage, false);
        }
        else if (GameData.MultiShotLevel == 2)
        {
            SpawnBullet(spawnX, centerY - 1f, -1.5f, GameData.AttackDamage, false);
            SpawnBullet(spawnX, centerY + 1f, 1.5f, GameData.AttackDamage, false);
        }
        else
        {
            SpawnBullet(spawnX, centerY - 1f, -2.5f, GameData.AttackDamage, false);
            SpawnBullet(spawnX, centerY, 0f, GameData.AttackDamage, false);
            SpawnBullet(spawnX, centerY + 1f, 2.5f, GameData.AttackDamage, false);
        }
    }

    private void FireChargedShot()
    {
        TriggerFireAnimation();
        float spawnX = GameObject.X + 8f;
        float centerY = GameObject.Y;
        int damage = GameData.AttackDamage * 3;
        SpawnBullet(spawnX, centerY, 0f, damage, true);
    }

    private void TriggerFireAnimation()
    {
        _fireAnimTimer = 0.18f;
        _sprite?.Play("Fire", true);
    }

    private void SpawnBullet(float x, float y, float vy, int damage, bool isCharged)
    {
        GameObject bullet = new GameObject(isCharged ? "ChargedBullet" : "Bullet", x, y);
        bullet.Tag = "Projectile";

        SpriteRenderer sr = bullet.AddComponent(new SpriteRenderer());
        if (isCharged)
        {
            sr.Color = ConsoleColor.Yellow;
            sr.AddClip(new SpriteAnimationClip("Fly", new List<string[]>
            {
                new[]
                {
                    "==>>",
                    "==>>"
                },
                new[]
                {
                    "-->>",
                    "-->>"
                }
            }, 0.08f));
        }
        else
        {
            sr.Color = ConsoleColor.White;
            sr.AddClip(new SpriteAnimationClip("Fly", new List<string[]>
            {
                new[] { "==>" },
                new[] { "-->" }
            }, 0.1f));
        }

        // Collider automatically fits the sprite size (4x2 for charged, 3x1 for normal)
        bullet.AddComponent(new Collider { AutoFitToSprite = true });
        bullet.AddComponent(new ProjectileBehavior(42f, vy, damage, isCharged));

        _scene.Instantiate(bullet);
    }
}
