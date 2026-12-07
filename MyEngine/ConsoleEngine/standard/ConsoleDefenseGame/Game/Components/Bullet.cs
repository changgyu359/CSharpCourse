using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Components;

public class Bullet : Component
{
    public float Speed { get; set; } = 55f;
    public int Damage { get; set; } = 15;
    private bool _hasHit;

    public override void Update(float deltaTime)
    {
        GameObject.X += Speed * deltaTime;
        if (GameObject.X >= GameEngine.ScreenWidth - 2)
        {
            GameObject.Destroy();
        }
    }

    public override void OnCollisionEnter(Collider other)
    {
        if (_hasHit || GameObject.IsDestroyed) return;

        if (other.GameObject.Tag == "Enemy")
        {
            var enemy = other.GameObject.GetComponent<Enemy>();
            if (enemy != null && !enemy.IsDead)
            {
                _hasHit = true;
                enemy.TakeDamage(Damage);
                GameObject.Destroy();
            }
        }
    }
}
