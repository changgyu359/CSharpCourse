namespace ConsoleDefenseGame.Engine;

public abstract class Scene
{
    protected readonly List<GameObject> _gameObjects = new List<GameObject>();
    private readonly List<GameObject> _pendingAdd = new List<GameObject>();

    public abstract void OnEnter();

    public virtual void OnExit()
    {
        _gameObjects.Clear();
        _pendingAdd.Clear();
    }

    public GameObject Instantiate(GameObject obj)
    {
        _pendingAdd.Add(obj);
        return obj;
    }

    public virtual void Update(float deltaTime)
    {
        FlushPending();

        for (int i = 0; i < _gameObjects.Count; i++)
        {
            _gameObjects[i].Update(deltaTime);
        }

        CheckCollisions();

        for (int i = _gameObjects.Count - 1; i >= 0; i--)
        {
            if (_gameObjects[i].IsDestroyed)
            {
                _gameObjects.RemoveAt(i);
            }
        }
    }

    private void FlushPending()
    {
        if (_pendingAdd.Count == 0) return;
        for (int i = 0; i < _pendingAdd.Count; i++)
        {
            _gameObjects.Add(_pendingAdd[i]);
        }
        _pendingAdd.Clear();
    }

    private void CheckCollisions()
    {
        List<Collider> colliders = new List<Collider>();
        for (int i = 0; i < _gameObjects.Count; i++)
        {
            GameObject obj = _gameObjects[i];
            if (!obj.IsActive || obj.IsDestroyed) continue;
            Collider? col = obj.GetComponent<Collider>();
            if (col != null)
            {
                colliders.Add(col);
            }
        }

        for (int i = 0; i < colliders.Count; i++)
        {
            for (int j = i + 1; j < colliders.Count; j++)
            {
                Collider a = colliders[i];
                Collider b = colliders[j];
                if (a.Bounds.Intersects(b.Bounds))
                {
                    a.GameObject.NotifyCollision(b);
                    b.GameObject.NotifyCollision(a);
                }
            }
        }
    }

    public virtual void Render(ConsoleRenderer renderer)
    {
        for (int i = 0; i < _gameObjects.Count; i++)
        {
            _gameObjects[i].Render(renderer);
        }
    }
}

public static class SceneManager
{
    public static Scene? CurrentScene { get; private set; }

    public static void LoadScene(Scene nextScene)
    {
        CurrentScene?.OnExit();
        CurrentScene = nextScene;
        CurrentScene.OnEnter();
    }
}
