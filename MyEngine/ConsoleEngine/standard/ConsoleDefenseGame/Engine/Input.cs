using System.Runtime.InteropServices;

namespace ConsoleDefenseGame.Engine;

public enum KeyState
{
    None,
    Pressed,   // 이번 프레임에 처음 눌림 (Down)
    Held,      // 계속 누르고 있음 (Stay)
    Released   // 이번 프레임에 뗌 (Up)
}

public static class Input
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static readonly Dictionary<ConsoleKey, bool> _prevStates = new();
    private static readonly Dictionary<ConsoleKey, KeyState> _currentStates = new();

    private static readonly ConsoleKey[] _trackedKeys =
    {
        ConsoleKey.W, ConsoleKey.A, ConsoleKey.S, ConsoleKey.D,
        ConsoleKey.UpArrow, ConsoleKey.DownArrow, ConsoleKey.LeftArrow, ConsoleKey.RightArrow,
        ConsoleKey.Spacebar, ConsoleKey.Enter, ConsoleKey.Escape,
        ConsoleKey.D1, ConsoleKey.D2, ConsoleKey.D3, ConsoleKey.D4
    };

    public static void Initialize()
    {
        foreach (var key in _trackedKeys)
        {
            _prevStates[key] = false;
            _currentStates[key] = KeyState.None;
        }
    }

    public static void Update()
    {
        // 콘솔 입력 버퍼 비우기 (키 입력이 화면에 찍히거나 밀리는 현상 방지)
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        foreach (var key in _trackedKeys)
        {
            bool isDown = (GetAsyncKeyState((int)key) & 0x8000) != 0;
            bool wasDown = _prevStates[key];

            if (isDown && !wasDown)
                _currentStates[key] = KeyState.Pressed;
            else if (isDown && wasDown)
                _currentStates[key] = KeyState.Held;
            else if (!isDown && wasDown)
                _currentStates[key] = KeyState.Released;
            else
                _currentStates[key] = KeyState.None;

            _prevStates[key] = isDown;
        }
    }

    public static KeyState GetKeyState(ConsoleKey key) =>
        _currentStates.TryGetValue(key, out var state) ? state : KeyState.None;

    public static bool GetKeyDown(ConsoleKey key) => GetKeyState(key) == KeyState.Pressed;
    public static bool GetKey(ConsoleKey key) => GetKeyState(key) is KeyState.Pressed or KeyState.Held;
    public static bool GetKeyUp(ConsoleKey key) => GetKeyState(key) == KeyState.Released;
}
