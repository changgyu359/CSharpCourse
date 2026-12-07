namespace ConsoleDefenseGame.Engine;

public abstract class Scene
{
    protected readonly List<GameObject> GameObjects = new();

    public virtual void Enter() { }
    public virtual void Exit()
    {
        GameObjects.Clear();
    }

    public GameObject Instantiate(GameObject obj)
    {
        GameObjects.Add(obj);
        return obj;
    }

    public virtual void Update(float deltaTime)
    {
        for (int i = 0; i < GameObjects.Count; i++)
        {
            GameObjects[i].Update(deltaTime);
        }

        CollisionSystem.CheckCollisions(GameObjects);

        for (int i = GameObjects.Count - 1; i >= 0; i--)
        {
            if (GameObjects[i].IsDestroyed)
            {
                GameObjects.RemoveAt(i);
            }
        }
    }

    public virtual void Render(ScreenBuffer buffer)
    {
        for (int i = 0; i < GameObjects.Count; i++)
        {
            GameObjects[i].Render(buffer);
        }
    }
}

public static class SceneManager
{
    private static Scene? _currentScene;

    public static void LoadScene(Scene nextScene)
    {
        _currentScene?.Exit();
        _currentScene = nextScene;
        _currentScene.Enter();
    }

    public static void Update(float deltaTime)
    {
        _currentScene?.Update(deltaTime);
    }

    public static void Render(ScreenBuffer buffer)
    {
        _currentScene?.Render(buffer);
    }
}
