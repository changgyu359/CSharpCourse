using System.Text;

namespace ConsoleDefenseGame.Engine;

public class ConsoleRenderer
{
    public int Width { get; }
    public int Height { get; }

    private readonly char[,] _charBuffer;
    private readonly ConsoleColor[,] _colorBuffer;
    private readonly StringBuilder _frameBuilder = new StringBuilder();

    public ConsoleRenderer(int width, int height)
    {
        Width = width;
        Height = height;
        _charBuffer = new char[height, width];
        _colorBuffer = new ConsoleColor[height, width];

        try
        {
            Console.CursorVisible = false;
            if (OperatingSystem.IsWindows())
            {
                if (Console.WindowWidth < width || Console.WindowHeight < height + 1)
                {
                    Console.SetWindowSize(Math.Max(Console.WindowWidth, width), Math.Max(Console.WindowHeight, height + 1));
                }
                Console.SetBufferSize(Math.Max(Console.BufferWidth, width), Math.Max(Console.BufferHeight, height + 1));
            }
        }
        catch
        {
            // Ignore terminal resize restrictions in Windows Terminal or IDE consoles
        }

        Clear();
    }

    public void Clear()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _charBuffer[y, x] = ' ';
                _colorBuffer[y, x] = ConsoleColor.Gray;
            }
        }
    }

    public void DrawText(int x, int y, string text, ConsoleColor color = ConsoleColor.White)
    {
        if (y < 0 || y >= Height || string.IsNullOrEmpty(text)) return;

        for (int i = 0; i < text.Length; i++)
        {
            int px = x + i;
            if (px < 0 || px >= Width) continue;
            _charBuffer[y, px] = text[i];
            _colorBuffer[y, px] = color;
        }
    }

    public void DrawSprite(int x, int y, string[] lines, ConsoleColor color = ConsoleColor.White)
    {
        if (lines == null) return;
        for (int row = 0; row < lines.Length; row++)
        {
            string line = lines[row];
            for (int col = 0; col < line.Length; col++)
            {
                char ch = line[col];
                if (ch == ' ') continue;
                int px = x + col;
                int py = y + row;
                if (px >= 0 && px < Width && py >= 0 && py < Height)
                {
                    _charBuffer[py, px] = ch;
                    _colorBuffer[py, px] = color;
                }
            }
        }
    }

    public void Present()
    {
        try
        {
            Console.CursorVisible = false;
            Console.SetCursorPosition(0, 0);
        }
        catch
        {
            // Ignore if output is redirected
        }

        ConsoleColor currentColor = ConsoleColor.Gray;
        Console.ForegroundColor = currentColor;
        _frameBuilder.Clear();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                ConsoleColor cellColor = _colorBuffer[y, x];
                if (cellColor != currentColor)
                {
                    if (_frameBuilder.Length > 0)
                    {
                        Console.Write(_frameBuilder.ToString());
                        _frameBuilder.Clear();
                    }
                    currentColor = cellColor;
                    Console.ForegroundColor = currentColor;
                }
                _frameBuilder.Append(_charBuffer[y, x]);
            }
            if (y < Height - 1)
            {
                _frameBuilder.AppendLine();
            }
        }

        if (_frameBuilder.Length > 0)
        {
            Console.Write(_frameBuilder.ToString());
            _frameBuilder.Clear();
        }
    }
}
