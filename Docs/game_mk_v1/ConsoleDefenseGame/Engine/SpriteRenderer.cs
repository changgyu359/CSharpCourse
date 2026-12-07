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

    private readonly Dictionary<string, SpriteAnimationClip> _clips = new Dictionary<string, SpriteAnimationClip>();
    private SpriteAnimationClip? _currentClip;
    private int _currentFrameIndex;
    private float _frameTimer;
    private string[] _staticSprite = new[] { "?" };

    public string CurrentClipName => _currentClip?.Name ?? string.Empty;

    public string[] CurrentFrame
    {
        get
        {
            if (_currentClip != null && _currentClip.Frames.Count > 0)
            {
                return _currentClip.Frames[_currentFrameIndex];
            }
            return _staticSprite;
        }
    }

    public int Width
    {
        get
        {
            string[] frame = CurrentFrame;
            int maxW = 0;
            for (int i = 0; i < frame.Length; i++)
            {
                if (frame[i].Length > maxW)
                {
                    maxW = frame[i].Length;
                }
            }
            return maxW;
        }
    }

    public int Height => CurrentFrame.Length;

    public void SetStaticSprite(string[] sprite)
    {
        _staticSprite = sprite;
        _currentClip = null;
    }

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
        if (!_clips.TryGetValue(clipName, out SpriteAnimationClip? clip)) return;
        if (_currentClip == clip && !restart) return;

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
                {
                    _currentFrameIndex = 0;
                }
                else
                {
                    _currentFrameIndex = _currentClip.Frames.Count - 1;
                }
            }
        }
    }

    public override void Render(ConsoleRenderer renderer)
    {
        int drawX = (int)MathF.Round(GameObject.X);
        int drawY = (int)MathF.Round(GameObject.Y);
        renderer.DrawSprite(drawX, drawY, CurrentFrame, Color);
    }
}
