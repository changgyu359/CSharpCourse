namespace ConsoleDefenseGame.Engine;

public class GameEngine
{
    private readonly ConsoleRenderer _renderer;
    public static bool IsRunning { get; set; }

    public GameEngine(int width, int height)
    {
        _renderer = new ConsoleRenderer(width, height);
    }

    public void Run()
    {
        IsRunning = true;
        Time.Start();

        while (IsRunning)
        {
            Time.Update();
            Input.Update();

            _renderer.Clear();

            Scene? scene = SceneManager.CurrentScene;
            if (scene != null)
            {
                scene.Update(Time.DeltaTime);
                scene.Render(_renderer);
            }

            _renderer.Present();
            Thread.Sleep(16);
        }
    }
}
