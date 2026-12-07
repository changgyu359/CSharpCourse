namespace ConsoleDefenseGame.Game;

public static class GameData
{
    // 영구 진행 데이터 (상점 업그레이드 및 골드)
    public static int Gold { get; set; } = 100;
    public static int Stage { get; set; } = 1;

    public static int AttackLevel { get; set; } = 1;
    public static int FireRateLevel { get; set; } = 1;
    public static int WallMaxHpLevel { get; set; } = 1;
    public static int MultiShotLevel { get; set; } = 1;

    // 이번 판 결과 데이터
    public static int LastScore { get; set; }
    public static int LastEarnedGold { get; set; }
    public static bool LastStageCleared { get; set; }

    // 계산된 스탯
    public static int BulletDamage => 15 + (AttackLevel - 1) * 10;
    public static float FireCooldown => MathF.Max(0.12f, 0.45f - (FireRateLevel - 1) * 0.06f);
    public static int MaxWallHp => 100 + (WallMaxHpLevel - 1) * 50;
    public static int ProjectileCount => MultiShotLevel; // 1발 ~ 최대 3발

    // 상점 업그레이드 비용
    public static int GetAttackUpgradeCost() => 80 * AttackLevel;
    public static int GetFireRateUpgradeCost() => 90 * FireRateLevel;
    public static int GetWallHpUpgradeCost() => 70 * WallMaxHpLevel;
    public static int GetMultiShotUpgradeCost() => 250 * MultiShotLevel;

    public static void ResetAll()
    {
        Gold = 100;
        Stage = 1;
        AttackLevel = 1;
        FireRateLevel = 1;
        WallMaxHpLevel = 1;
        MultiShotLevel = 1;
    }
}
