using System.Diagnostics;

namespace ConsoleDefenseGame.Engine;

public static class Time
{
    private static readonly Stopwatch _stopwatch = new Stopwatch();
    private static double _lastElapsedSeconds;

    public static float DeltaTime { get; private set; }
    public static float TotalTime { get; private set; }

    public static void Start()
    {
        _stopwatch.Restart();
        _lastElapsedSeconds = 0;
        DeltaTime = 0;
        TotalTime = 0;
    }

    public static void Update()
    {
        double currentSeconds = _stopwatch.Elapsed.TotalSeconds;
        double rawDelta = currentSeconds - _lastElapsedSeconds;
        _lastElapsedSeconds = currentSeconds;

        if (rawDelta > 0.1)
        {
            rawDelta = 0.1;
        }

        DeltaTime = (float)rawDelta;
        TotalTime = (float)currentSeconds;
    }
}
