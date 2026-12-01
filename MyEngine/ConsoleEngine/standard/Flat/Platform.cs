namespace ConsoleEngine;

public class Platform
{
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public char Tile { get; }

    public Platform(int x, int y, int width, char tile = '=')
    {
        X = x;
        Y = y;
        Width = width;
        Tile = tile;
    }

    public bool ContainsX(int x) => x >= X && x < X + Width;
}
