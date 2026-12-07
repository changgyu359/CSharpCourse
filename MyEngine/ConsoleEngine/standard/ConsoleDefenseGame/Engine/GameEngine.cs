namespace ConsoleDefenseGame.Engine;

public class GameEngine
{
    public const int ScreenWidth = 90;
    public const int ScreenHeight = 30;

    private readonly ScreenBuffer _buffer;
    private bool _isRunning;

    public GameEngine()
    {
        Console.CursorVisible = false;
        try
        {
            if (OperatingSystem.IsWindows())
            {
                Console.SetWindowSize(ScreenWidth + 1, ScreenHeight + 1);
                Console.SetBufferSize(ScreenWidth + 1, ScreenHeight + 1);
            }
        }
        catch
        {
            // 터미널 환경에 따라 창 크기 조정이 제한될 수 있음
        }

        _buffer = new ScreenBuffer(ScreenWidth, ScreenHeight);
        Input.Initialize();
    }

    public void Run(Scene initialScene)
    {
        _isRunning = true;
        Time.Start();
        SceneManager.LoadScene(initialScene);

        while (_isRunning)
        {
            Time.Update();
            Input.Update();

            SceneManager.Update(Time.DeltaTime);

            _buffer.Clear();
            SceneManager.Render(_buffer);
            _buffer.Present();

            Thread.Sleep(16); // 약 60 FPS 제한
        }
    }

    public void Stop() => _isRunning = false;
}
