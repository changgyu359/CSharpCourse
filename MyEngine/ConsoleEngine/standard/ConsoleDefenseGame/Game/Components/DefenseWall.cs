using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game.Components;

public class DefenseWall : Component
{
    public int MaxHp { get; private set; }
    public int CurrentHp { get; private set; }
    public bool IsDestroyedWall => CurrentHp <= 0;

    private SpriteRenderer? _sprite;

    public override void Start()
    {
        MaxHp = GameData.MaxWallHp;
        CurrentHp = MaxHp;
        _sprite = GameObject.GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        CurrentHp = Math.Max(0, CurrentHp - damage);
        if (_sprite != null)
        {
            if (CurrentHp <= MaxHp * 0.4f)
            {
                _sprite.Color = ConsoleColor.Red;
                _sprite.Play("Damaged");
            }
            else if (CurrentHp <= MaxHp * 0.7f)
            {
                _sprite.Color = ConsoleColor.Yellow;
            }
        }
    }
}
