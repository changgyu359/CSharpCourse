using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Entities;

public class ProjectileBehavior : Component
{
    private readonly float _vx;
    private readonly float _vy;
    private readonly int _damage;
    private readonly bool _piercing;

    public ProjectileBehavior(float vx, float vy, int damage, bool piercing)
    {
        _vx = vx;
        _vy = vy;
        _damage = damage;
        _piercing = piercing;
    }

    public override void Update(float deltaTime)
    {
        GameObject.X += _vx * deltaTime;
        GameObject.Y += _vy * deltaTime;

        if (GameObject.X > 89f || GameObject.Y < 3f || GameObject.Y > 25f)
        {
            GameObject.Destroy();
        }
    }

    public override void OnCollision(Collider other)
    {
        if (other.GameObject.Tag == "Enemy")
        {
            EnemyBehavior? enemy = other.GameObject.GetComponent<EnemyBehavior>();
            if (enemy != null)
            {
                enemy.TakeDamage(_damage);
                if (!_piercing)
                {
                    GameObject.Destroy();
                }
            }
        }
    }
}
