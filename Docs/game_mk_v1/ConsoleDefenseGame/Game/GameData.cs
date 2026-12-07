namespace ConsoleDefenseGame.Game;

public static class GameData
{
    public static int Stage { get; set; } = 1;
    public static int Gold { get; set; } = 100;
    public static int Score { get; set; } = 0;

    public static int CastleMaxHp { get; set; } = 100;
    public static int CastleHp { get; set; } = 100;

    public static int AttackDamage { get; set; } = 15;
    public static float FireCooldown { get; set; } = 0.45f;
    public static int MultiShotLevel { get; set; } = 1;

    public static bool LastStageCleared { get; set; }
    public static int LastEarnedGold { get; set; }
    public static int LastEnemiesDefeated { get; set; }

    public static void ResetAll()
    {
        Stage = 1;
        Gold = 100;
        Score = 0;
        CastleMaxHp = 100;
        CastleHp = 100;
        AttackDamage = 15;
        FireCooldown = 0.45f;
        MultiShotLevel = 1;
        LastStageCleared = false;
        LastEarnedGold = 0;
        LastEnemiesDefeated = 0;
    }
}
