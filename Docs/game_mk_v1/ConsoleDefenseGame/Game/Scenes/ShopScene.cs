using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Scenes;

public class ShopScene : Scene
{
    private int _selectedIndex;
    private string _statusMessage = "Select an upgrade using Up/Down and press [ENTER] to buy.";
    private ConsoleColor _statusColor = ConsoleColor.Gray;

    private int DamageCost => 40 + (GameData.AttackDamage - 15) * 4;
    private int FireRateCost => 50 + (int)MathF.Round((0.45f - GameData.FireCooldown) * 600f);
    private int MultiShotCost => GameData.MultiShotLevel == 1 ? 120 : (GameData.MultiShotLevel == 2 ? 250 : 9999);
    private int RepairCost => 35;

    public override void OnEnter()
    {
        GameObject shopSign = new GameObject("ShopSign", 22, 3);
        SpriteRenderer sr = shopSign.AddComponent(new SpriteRenderer());
        sr.Color = ConsoleColor.Yellow;
        sr.AddClip(new SpriteAnimationClip("Sign", new List<string[]>
        {
            new[]
            {
                "+--------------------------------------------+",
                "|          ARMORY & CASTLE WORKSHOP          |",
                "+--------------------------------------------+"
            },
            new[]
            {
                "*--------------------------------------------*",
                "|          ARMORY & CASTLE WORKSHOP          |",
                "*--------------------------------------------*"
            }
        }, 0.5f));
        Instantiate(shopSign);
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        if (Input.GetKeyDown(ConsoleKey.UpArrow) || Input.GetKeyDown(ConsoleKey.W))
        {
            _selectedIndex = (_selectedIndex + 4) % 5;
        }
        else if (Input.GetKeyDown(ConsoleKey.DownArrow) || Input.GetKeyDown(ConsoleKey.S))
        {
            _selectedIndex = (_selectedIndex + 1) % 5;
        }

        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            ExecuteSelection();
        }
    }

    private void ExecuteSelection()
    {
        switch (_selectedIndex)
        {
            case 0: // Attack Damage
                if (GameData.Gold >= DamageCost)
                {
                    GameData.Gold -= DamageCost;
                    GameData.AttackDamage += 8;
                    SetStatus("Upgraded Attack Damage (+8)!", ConsoleColor.Green);
                }
                else
                {
                    SetStatus("Not enough Gold!", ConsoleColor.Red);
                }
                break;

            case 1: // Fire Rate
                if (GameData.FireCooldown <= 0.16f)
                {
                    SetStatus("Fire Rate is already at MAX!", ConsoleColor.Yellow);
                }
                else if (GameData.Gold >= FireRateCost)
                {
                    GameData.Gold -= FireRateCost;
                    GameData.FireCooldown = MathF.Max(0.15f, GameData.FireCooldown - 0.05f);
                    SetStatus("Upgraded Fire Rate!", ConsoleColor.Green);
                }
                else
                {
                    SetStatus("Not enough Gold!", ConsoleColor.Red);
                }
                break;

            case 2: // Multi-Shot
                if (GameData.MultiShotLevel >= 3)
                {
                    SetStatus("Multi-Shot is already at MAX (3-Way)!", ConsoleColor.Yellow);
                }
                else if (GameData.Gold >= MultiShotCost)
                {
                    GameData.Gold -= MultiShotCost;
                    GameData.MultiShotLevel++;
                    SetStatus($"Upgraded Multi-Shot to {GameData.MultiShotLevel}-Way!", ConsoleColor.Green);
                }
                else
                {
                    SetStatus("Not enough Gold!", ConsoleColor.Red);
                }
                break;

            case 3: // Repair Wall
                if (GameData.CastleHp >= GameData.CastleMaxHp)
                {
                    SetStatus("Castle Wall HP is already full!", ConsoleColor.Yellow);
                }
                else if (GameData.Gold >= RepairCost)
                {
                    GameData.Gold -= RepairCost;
                    GameData.CastleHp = Math.Min(GameData.CastleMaxHp, GameData.CastleHp + 35);
                    SetStatus("Repaired Castle Wall (+35 HP)!", ConsoleColor.Green);
                }
                else
                {
                    SetStatus("Not enough Gold!", ConsoleColor.Red);
                }
                break;

            case 4: // Next Stage
                GameData.Stage++;
                SceneManager.LoadScene(new GameplayScene());
                break;
        }
    }

    private void SetStatus(string msg, ConsoleColor color)
    {
        _statusMessage = msg;
        _statusColor = color;
    }

    public override void Render(ConsoleRenderer renderer)
    {
        base.Render(renderer);

        renderer.DrawText(25, 7, $"CURRENT GOLD: {GameData.Gold} G   |   WALL HP: {GameData.CastleHp}/{GameData.CastleMaxHp}", ConsoleColor.Yellow);

        string[] options =
        {
            $"1. Upgrade Attack Power   (Current: {GameData.AttackDamage})         - Cost: {DamageCost} G",
            $"2. Upgrade Fire Cooldown  (Current: {GameData.FireCooldown:0.00}s)      - Cost: {(GameData.FireCooldown <= 0.16f ? "MAX" : FireRateCost + " G")}",
            $"3. Upgrade Multi-Shot     (Current: {GameData.MultiShotLevel}-Way)      - Cost: {(GameData.MultiShotLevel >= 3 ? "MAX" : MultiShotCost + " G")}",
            $"4. Repair Castle Wall     (+35 HP)               - Cost: {RepairCost} G",
            $"5. >>> START STAGE {GameData.Stage + 1} <<<"
        };

        for (int i = 0; i < options.Length; i++)
        {
            bool selected = i == _selectedIndex;
            string prefix = selected ? " -> " : "    ";
            ConsoleColor color = selected ? ConsoleColor.Cyan : ConsoleColor.White;
            if (i == 4 && selected) color = ConsoleColor.Green;

            renderer.DrawText(14, 10 + i * 2, prefix + options[i], color);
        }

        renderer.DrawText(16, 22, _statusMessage, _statusColor);
        renderer.DrawText(16, 24, "Up/Down: Select  |  Enter/Space: Confirm", ConsoleColor.DarkGray);
    }
}
