namespace ConsoleDefenseGame.Engine;

public abstract class Component
{
    public GameObject GameObject { get; internal set; } = null!;
    public bool Enabled { get; set; } = true;

    public virtual void Start() { }
    public virtual void Update(float deltaTime) { }
    public virtual void Render(ScreenBuffer buffer) { }
    public virtual void OnCollisionEnter(Collider other) { }
}
