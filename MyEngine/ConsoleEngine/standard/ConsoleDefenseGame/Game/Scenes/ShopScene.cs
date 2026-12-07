using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Scenes;

public class ShopScene : Scene
{
    private string _statusMessage = "Select an upgrade [1-4], or press [ENTER] for next battle.";
    private ConsoleColor _messageColor = ConsoleColor.Gray;

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        if (Input.GetKeyDown(ConsoleKey.D1))
        {
            TryUpgrade(
                GameData.GetAttackUpgradeCost(),
                () => GameData.AttackLevel++,
                "Cannon Damage Upgraded!"
            );
        }
        else if (Input.GetKeyDown(ConsoleKey.D2))
        {
            TryUpgrade(
                GameData.GetFireRateUpgradeCost(),
                () => GameData.FireRateLevel++,
                "Reload Speed Upgraded!"
            );
        }
        else if (Input.GetKeyDown(ConsoleKey.D3))
        {
            TryUpgrade(
                GameData.GetWallHpUpgradeCost(),
                () => GameData.WallMaxHpLevel++,
                "Fortress Wall Reinforced!"
            );
        }
        else if (Input.GetKeyDown(ConsoleKey.D4))
        {
            if (GameData.MultiShotLevel >= 3)
            {
                _statusMessage = "Multi-Shot is already at MAX level (3)!";
                _messageColor = ConsoleColor.Yellow;
            }
            else
            {
                TryUpgrade(
                    GameData.GetMultiShotUpgradeCost(),
                    () => GameData.MultiShotLevel++,
                    "Multi-Shot Cannon Installed!"
                );
            }
        }
        else if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            // 상점 -> 게임 루프 복귀
            SceneManager.LoadScene(new GameplayScene());
        }
    }

    private void TryUpgrade(int cost, Action applyUpgrade, string successMsg)
    {
        if (GameData.Gold >= cost)
        {
            GameData.Gold -= cost;
            applyUpgrade();
            _statusMessage = $"{successMsg} (-{cost} G)";
            _messageColor = ConsoleColor.Green;
        }
        else
        {
            _statusMessage = $"Not enough Gold! (Required: {cost} G)";
            _messageColor = ConsoleColor.Red;
        }
    }

    public override void Render(ScreenBuffer buffer)
    {
        string border = new string('=', GameEngine.ScreenWidth);
        buffer.DrawText(0, 0, border, ConsoleColor.DarkYellow);
        buffer.DrawText(0, GameEngine.ScreenHeight - 1, border, ConsoleColor.DarkYellow);

        buffer.DrawText(32, 3, "=== ARMORY & UPGRADE SHOP ===", ConsoleColor.Yellow);
        buffer.DrawText(32, 5, $"AVAILABLE GOLD : {GameData.Gold} G", ConsoleColor.Green);

        buffer.DrawText(16, 8,  $"[1] Cannon Power   (Lv.{GameData.AttackLevel})   -> DMG: {GameData.BulletDamage} (+10)     | Cost: {GameData.GetAttackUpgradeCost()} G", ConsoleColor.White);
        buffer.DrawText(16, 10, $"[2] Fire Rate      (Lv.{GameData.FireRateLevel})   -> CD : {GameData.FireCooldown:0.00}s (-0.06s) | Cost: {GameData.GetFireRateUpgradeCost()} G", ConsoleColor.White);
        buffer.DrawText(16, 12, $"[3] Fortress Wall  (Lv.{GameData.WallMaxHpLevel})   -> HP : {GameData.MaxWallHp} (+50)     | Cost: {GameData.GetWallHpUpgradeCost()} G", ConsoleColor.White);

        string multiText = GameData.MultiShotLevel >= 3
            ? $"[4] Multi-Shot     (MAX Lv.3) -> Projectiles: 3"
            : $"[4] Multi-Shot     (Lv.{GameData.MultiShotLevel}/3) -> Projectiles: {GameData.ProjectileCount} (+1)  | Cost: {GameData.GetMultiShotUpgradeCost()} G";
        buffer.DrawText(16, 14, multiText, ConsoleColor.Cyan);

        buffer.DrawText(16, 18, "------------------------------------------------------------", ConsoleColor.DarkGray);
        buffer.DrawText(16, 20, $"STATUS: {_statusMessage}", _messageColor);

        buffer.DrawText(22, 24, ">>> PRESS [ENTER] OR [SPACE] TO START STAGE " + GameData.Stage + " <<<", ConsoleColor.Yellow);
    }
}
