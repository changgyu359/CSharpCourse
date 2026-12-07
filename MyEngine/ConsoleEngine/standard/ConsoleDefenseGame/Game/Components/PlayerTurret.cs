using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Components;

public class PlayerTurret : Component
{
    public float MoveSpeed { get; set; } = 18f;
    private float _fireTimer;
    private float _animResetTimer;
    private SpriteRenderer? _sprite;
    private readonly Action<float, float> _spawnBulletCallback;

    public PlayerTurret(Action<float, float> spawnBulletCallback)
    {
        _spawnBulletCallback = spawnBulletCallback;
    }

    public override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
    }

    public override void Update(float deltaTime)
    {
        // 상하 이동 (W/S 또는 위/아래 화살표)
        float moveY = 0f;
        if (Input.GetKey(ConsoleKey.W) || Input.GetKey(ConsoleKey.UpArrow))
            moveY -= 1f;
        if (Input.GetKey(ConsoleKey.S) || Input.GetKey(ConsoleKey.DownArrow))
            moveY += 1f;

        GameObject.Y += moveY * MoveSpeed * deltaTime;
        GameObject.Y = Math.Clamp(GameObject.Y, 4f, GameEngine.ScreenHeight - 5f);

        if (_fireTimer > 0f)
            _fireTimer -= deltaTime;

        if (_animResetTimer > 0f)
        {
            _animResetTimer -= deltaTime;
            if (_animResetTimer <= 0f)
            {
                _sprite?.Play("Idle");
            }
        }

        // 스페이스바를 누르거나 누르고 있을 때 발사 (단, 처음 눌렀을 때는 즉각 반응)
        if ((Input.GetKeyDown(ConsoleKey.Spacebar) || Input.GetKey(ConsoleKey.Spacebar)) && _fireTimer <= 0f)
        {
            Fire();
            _fireTimer = GameData.FireCooldown;
        }
    }

    private void Fire()
    {
        _sprite?.Play("Shoot", restart: true);
        _animResetTimer = 0.14f;

        int count = GameData.ProjectileCount;
        float muzzleX = GameObject.X + 6f;
        float centerY = GameObject.Y + 1f;

        if (count == 1)
        {
            _spawnBulletCallback(muzzleX, centerY);
        }
        else if (count == 2)
        {
            _spawnBulletCallback(muzzleX, centerY - 1f);
            _spawnBulletCallback(muzzleX, centerY + 1f);
        }
        else
        {
            _spawnBulletCallback(muzzleX, centerY - 1f);
            _spawnBulletCallback(muzzleX, centerY);
            _spawnBulletCallback(muzzleX, centerY + 1f);
        }
    }
}
