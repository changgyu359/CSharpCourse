static class GameData
{
    public static int Gold { get; set; } = 0;

    // 0: 기본, 1: 1단계 강화, 2: 최대 강화
    public static int ShieldLevel  = 0;
    public static int LaserLevel  = 0;
    public static int BombLevel  = 0;

    // 확률(%) 반환: 실드(10->30->50), 레이저(0->15->30), 폭탄(0->10->20)
    public static int ShieldChance => ShieldLevel == 0 ? 10 : (ShieldLevel == 1 ? 30 : 50);
    public static int LaserChance => LaserLevel == 0 ? 0 : (LaserLevel == 1 ? 15 : 30);
    public static int BombChance => BombLevel == 0 ? 0 : (BombLevel == 1 ? 10 : 20);
}
