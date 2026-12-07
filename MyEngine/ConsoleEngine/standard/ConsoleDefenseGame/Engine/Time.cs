using System.Diagnostics;

namespace ConsoleDefenseGame.Engine;

public static class Time
{
    private static readonly Stopwatch _stopwatch = new();
    private static double _lastElapsed;

    public static float DeltaTime { get; private set; }
    public static float TotalTime { get; private set; }

    public static void Start()
    {
        _stopwatch.Restart();
        _lastElapsed = 0;
        DeltaTime = 0;
        TotalTime = 0;
    }

    public static void Update()
    {
        double current = _stopwatch.Elapsed.TotalSeconds;
        DeltaTime = (float)(current - _lastElapsed);
        if (DeltaTime > 0.1f) DeltaTime = 0.1f; // 프레임 드랍 방어
        TotalTime = (float)current;
        _lastElapsed = current;
    }
}
