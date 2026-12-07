using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Components;

public class Explosion : Component
{
    private float _lifeTime = 0.22f;

    public override void Update(float deltaTime)
    {
        _lifeTime -= deltaTime;
        if (_lifeTime <= 0f)
        {
            GameObject.Destroy();
        }
    }
}
