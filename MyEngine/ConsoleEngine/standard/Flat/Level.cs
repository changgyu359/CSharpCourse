namespace ConsoleEngine;

public class Level
{
    public int Width { get; }
    public int Height { get; }
    public int SpawnX { get; }
    public int SpawnY { get; }
    public int GoalX { get; }
    public int GoalY { get; }

    public List<Platform> Platforms { get; } = new();
    public List<Coin> Coins { get; } = new();
    public List<Enemy> Enemies { get; } = new();

    public Level(int width, int height)
    {
        Width = width;
        Height = height;
        SpawnX = 2;
        SpawnY = height - 2;
        GoalX = width - 4;
        GoalY = 4;
        BuildDefaultStage();
    }

    public void BuildDefaultStage()
    {
        Platforms.Clear();
        Coins.Clear();
        Enemies.Clear();

        int groundY = Height - 1; // Y = 19

        // 바닥 지형 (중간에 낭떠러지 2곳 배치)
        Platforms.Add(new Platform(0, groundY, 16, '#'));
        Platforms.Add(new Platform(19, groundY, 14, '#'));
        Platforms.Add(new Platform(36, groundY, 14, '#'));

        // 공중 발판 (단차 3~4칸 간격으로 여유 있게 올라갈 수 있도록 배치)
        Platforms.Add(new Platform(9, 16, 7));   // 1단 (바닥과 3칸 차이)
        Platforms.Add(new Platform(18, 13, 8));  // 2단 (1단과 3칸 차이)
        Platforms.Add(new Platform(28, 11, 8));  // 3단 (2단과 2칸 차이)
        Platforms.Add(new Platform(38, 8, 7));   // 4단 (3단과 3칸 차이)
        Platforms.Add(new Platform(43, 5, 6));   // 최종 목표 발판 (4단과 3칸 차이)

        // 코인 배치
        Coins.Add(new Coin(11, 15));
        Coins.Add(new Coin(13, 15));
        Coins.Add(new Coin(21, 12));
        Coins.Add(new Coin(23, 12));
        Coins.Add(new Coin(31, 10));
        Coins.Add(new Coin(40, 7));

        // 순찰 적 배치
        Enemies.Add(new Enemy(21, groundY - 1, 20, 31, 4.5f));
        Enemies.Add(new Enemy(29, 10, 28, 35, 3.5f));
    }

    public Platform? FindLandingPlatform(int x, float prevY, float nextY)
    {
        Platform? best = null;
        foreach (var p in Platforms)
        {
            if (!p.ContainsX(x)) continue;
            float standY = p.Y - 1;
            if (prevY <= standY + 0.1f && nextY >= standY)
            {
                if (best == null || p.Y < best.Y)
                    best = p;
            }
        }
        return best;
    }

    public bool HasGroundAt(int x, int y)
    {
        foreach (var p in Platforms)
        {
            if (p.ContainsX(x) && p.Y == y + 1)
                return true;
        }
        return false;
    }
}
