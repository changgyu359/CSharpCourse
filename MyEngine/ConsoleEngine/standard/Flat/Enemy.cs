namespace ConsoleEngine;

public class Enemy
{
    public float X { get; private set; }
    public int Y { get; }
    private readonly int _minX;
    private readonly int _maxX;
    private readonly float _speed;
    private int _dir = 1;

    public int GridX => (int)Math.Round(X);

    public Enemy(int startX, int y, int minX, int maxX, float speed = 4f)
    {
        X = startX;
        Y = y;
        _minX = minX;
        _maxX = maxX;
        _speed = speed;
    }

    public void Update(float deltaTime)
    {
        X += _dir * _speed * deltaTime;
        if (X >= _maxX)
        {
            X = _maxX;
            _dir = -1;
        }
        else if (X <= _minX)
        {
            X = _minX;
            _dir = 1;
        }
    }
}
