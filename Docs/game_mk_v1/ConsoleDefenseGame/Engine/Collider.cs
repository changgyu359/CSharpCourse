namespace ConsoleDefenseGame.Engine;

public struct RectF
{
    public float X;
    public float Y;
    public float Width;
    public float Height;

    public float Left => X;
    public float Right => X + Width;
    public float Top => Y;
    public float Bottom => Y + Height;

    public bool Intersects(RectF other)
    {
        return Left < other.Right &&
               Right > other.Left &&
               Top < other.Bottom &&
               Bottom > other.Top;
    }
}

public class Collider : Component
{
    public bool AutoFitToSprite { get; set; } = true;
    public float ManualWidth { get; set; } = 1f;
    public float ManualHeight { get; set; } = 1f;
    public bool IsTrigger { get; set; } = true;

    private SpriteRenderer? _spriteRenderer;

    public override void Start()
    {
        _spriteRenderer = GameObject.GetComponent<SpriteRenderer>();
    }

    public RectF Bounds
    {
        get
        {
            if (_spriteRenderer == null)
            {
                _spriteRenderer = GameObject.GetComponent<SpriteRenderer>();
            }

            float w = ManualWidth;
            float h = ManualHeight;

            if (AutoFitToSprite && _spriteRenderer != null)
            {
                w = Math.Max(1, _spriteRenderer.Width);
                h = Math.Max(1, _spriteRenderer.Height);
            }

            return new RectF
            {
                X = GameObject.X,
                Y = GameObject.Y,
                Width = w,
                Height = h
            };
        }
    }
}
