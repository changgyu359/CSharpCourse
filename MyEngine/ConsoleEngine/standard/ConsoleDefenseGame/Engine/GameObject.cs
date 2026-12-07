namespace ConsoleDefenseGame.Engine;

public class GameObject
{
    public string Name { get; set; }
    public string Tag { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDestroyed { get; private set; }

    private readonly List<Component> _components = new();

    public GameObject(string name = "GameObject", string tag = "Untagged", float x = 0, float y = 0)
    {
        Name = name;
        Tag = tag;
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
        foreach (var comp in _components)
        {
            if (comp is T target) return target;
        }
        return null;
    }

    public IEnumerable<Component> GetAllComponents() => _components;

    public void Update(float deltaTime)
    {
        if (!IsActive || IsDestroyed) return;
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i].Enabled)
                _components[i].Update(deltaTime);
        }
    }

    public void Render(ScreenBuffer buffer)
    {
        if (!IsActive || IsDestroyed) return;
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i].Enabled)
                _components[i].Render(buffer);
        }
    }

    public void NotifyCollision(Collider other)
    {
        if (!IsActive || IsDestroyed) return;
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i].Enabled)
                _components[i].OnCollisionEnter(other);
        }
    }

    public void Destroy()
    {
        IsDestroyed = true;
        IsActive = false;
    }
}
