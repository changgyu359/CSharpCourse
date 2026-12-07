using System.Runtime.InteropServices;

namespace ConsoleDefenseGame.Engine;

public static class Input
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static readonly bool[] _previousState = new bool[256];
    private static readonly bool[] _currentState = new bool[256];

    public static void Update()
    {
        for (int i = 0; i < 256; i++)
        {
            _previousState[i] = _currentState[i];
            if (OperatingSystem.IsWindows())
            {
                _currentState[i] = (GetAsyncKeyState(i) & 0x8000) != 0;
            }
            else
            {
                _currentState[i] = false;
            }
        }
    }

    public static bool GetKeyDown(ConsoleKey key)
    {
        int code = (int)key;
        if (code < 0 || code >= 256) return false;
        return _currentState[code] && !_previousState[code];
    }

    public static bool GetKey(ConsoleKey key)
    {
        int code = (int)key;
        if (code < 0 || code >= 256) return false;
        return _currentState[code];
    }

    public static bool GetKeyUp(ConsoleKey key)
    {
        int code = (int)key;
        if (code < 0 || code >= 256) return false;
        return !_currentState[code] && _previousState[code];
    }
}
