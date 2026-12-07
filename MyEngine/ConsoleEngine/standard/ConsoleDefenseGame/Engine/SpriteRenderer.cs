namespace ConsoleDefenseGame.Engine;

public class SpriteAnimationClip
{
    public string Name { get; }
    public List<string[]> Frames { get; }
    public float FrameDuration { get; }
    public bool Loop { get; }

    public SpriteAnimationClip(string name, List<string[]> frames, float frameDuration = 0.15f, bool loop = true)
    {
        Name = name;
        Frames = frames;
        FrameDuration = frameDuration;
        Loop = loop;
    }
}

public class SpriteRenderer : Component
{
    public ConsoleColor Color { get; set; } = ConsoleColor.White;
    public bool TransparentSpace { get; set; } = true;

    private readonly Dictionary<string, SpriteAnimationClip> _clips = new();
    private SpriteAnimationClip? _currentClip;
    private int _currentFrameIndex;
    private float _frameTimer;

    public string[] CurrentSprite
    {
        get
        {
            if (_currentClip == null || _currentClip.Frames.Count == 0)
                return Array.Empty<string>();
            return _currentClip.Frames[_currentFrameIndex];
        }
    }

    public int Width
    {
        get
        {
            var sprite = CurrentSprite;
            int maxW = 0;
            foreach (var line in sprite)
            {
                if (line.Length > maxW) maxW = line.Length;
            }
            return maxW;
        }
    }

    public int Height => CurrentSprite.Length;

    public string CurrentClipName => _currentClip?.Name ?? string.Empty;

    public void AddClip(SpriteAnimationClip clip)
    {
        _clips[clip.Name] = clip;
        if (_currentClip == null)
        {
            Play(clip.Name);
        }
    }

    public void Play(string clipName, bool restart = false)
    {
        if (!_clips.TryGetValue(clipName, out var clip)) return;
        if (!restart && _currentClip == clip) return;

        _currentClip = clip;
        _currentFrameIndex = 0;
        _frameTimer = 0f;
    }

    public override void Update(float deltaTime)
    {
        if (_currentClip == null || _currentClip.Frames.Count <= 1) return;

        _frameTimer += deltaTime;
        if (_frameTimer >= _currentClip.FrameDuration)
        {
            _frameTimer -= _currentClip.FrameDuration;
            _currentFrameIndex++;

            if (_currentFrameIndex >= _currentClip.Frames.Count)
            {
                if (_currentClip.Loop)
                    _currentFrameIndex = 0;
                else
                    _currentFrameIndex = _currentClip.Frames.Count - 1;
            }
        }
    }

    public override void Render(ScreenBuffer buffer)
    {
        var sprite = CurrentSprite;
        if (sprite.Length == 0) return;

        int drawX = (int)MathF.Round(GameObject.X);
        int drawY = (int)MathF.Round(GameObject.Y);
        buffer.DrawSprite(drawX, drawY, sprite, Color, TransparentSpace);
    }
}
