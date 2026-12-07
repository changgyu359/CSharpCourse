namespace ConsoleDefenseGame.Engine;

public class GameObject
{
    public string Name { get; set; }
    public string Tag { get; set; } = "Untagged";
    public float X { get; set; }
    public float Y { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDestroyed { get; private set; }

    private readonly List<Component> _components = new List<Component>();

    public GameObject(string name, float x = 0, float y = 0)
    {
        Name = name;
        X = x;
        Y = y;
    }

    public T AddComponent<T>(T component) where T : Component
    {
        component.GameObject = this;
        _components.Add(component);
        component.Start();
        return component;
    }

    public T? GetComponent<T>() where T : Component
    {
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i] is T typed)
            {
                return typed;
            }
        }
        return null;
    }

    public void Update(float deltaTime)
    {
        if (!IsActive || IsDestroyed) return;
        for (int i = 0; i < _components.Count; i++)
        {
            _components[i].Update(deltaTime);
        }
    }

    public void Render(ConsoleRenderer renderer)
    {
        if (!IsActive || IsDestroyed) return;
        for (int i = 0; i < _components.Count; i++)
        {
            _components[i].Render(renderer);
        }
    }

    public void NotifyCollision(Collider other)
    {
        if (!IsActive || IsDestroyed) return;
        for (int i = 0; i < _components.Count; i++)
        {
            _components[i].OnCollision(other);
        }
    }

    public void Destroy()
    {
        IsDestroyed = true;
        IsActive = false;
    }
}
