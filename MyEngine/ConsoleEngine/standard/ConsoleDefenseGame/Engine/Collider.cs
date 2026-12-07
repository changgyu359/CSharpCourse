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
    public float OffsetX { get; set; } = 0f;
    public float OffsetY { get; set; } = 0f;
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
                _spriteRenderer = GameObject.GetComponent<SpriteRenderer>();

            float w = ManualWidth;
            float h = ManualHeight;

            if (AutoFitToSprite && _spriteRenderer != null)
            {
                w = MathF.Max(1f, _spriteRenderer.Width);
                h = MathF.Max(1f, _spriteRenderer.Height);
            }

            return new RectF
            {
                X = GameObject.X + OffsetX,
                Y = GameObject.Y + OffsetY,
                Width = w,
                Height = h
            };
        }
    }
}

public static class CollisionSystem
{
    public static void CheckCollisions(IReadOnlyList<GameObject> objects)
    {
        var colliders = new List<Collider>();
        for (int i = 0; i < objects.Count; i++)
        {
            var obj = objects[i];
            if (!obj.IsActive || obj.IsDestroyed) continue;
            var col = obj.GetComponent<Collider>();
            if (col != null && col.Enabled)
            {
                colliders.Add(col);
            }
        }

        for (int i = 0; i < colliders.Count; i++)
        {
            for (int j = i + 1; j < colliders.Count; j++)
            {
                var a = colliders[i];
                var b = colliders[j];

                if (a.GameObject.IsDestroyed || b.GameObject.IsDestroyed) continue;

                if (a.Bounds.Intersects(b.Bounds))
                {
                    a.GameObject.NotifyCollision(b);
                    b.GameObject.NotifyCollision(a);
                }
            }
        }
    }
}
