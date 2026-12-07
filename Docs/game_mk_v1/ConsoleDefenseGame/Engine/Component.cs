namespace ConsoleDefenseGame.Engine;

public abstract class Component
{
    public GameObject GameObject { get; internal set; } = null!;

    public virtual void Start() { }
    public virtual void Update(float deltaTime) { }
    public virtual void Render(ConsoleRenderer renderer) { }
    public virtual void OnCollision(Collider other) { }
}
