namespace ConsoleEngine;

public class Coin
{
    public int X { get; }
    public int Y { get; }
    public bool Collected { get; set; }

    public Coin(int x, int y)
    {
        X = x;
        Y = y;
    }
}
