namespace ConsoleEngine;

public class Player
{
    public const float Gravity = 42f;
    public const float JumpVelocity = -20f; // 최대 점프 높이 약 4.7칸으로 상향

    public int X { get; set; }
    public float Y { get; set; }
    public float Vy { get; set; }
    public bool IsGrounded { get; set; }

    public int GridY => (int)Math.Round(Y);

    public Player(int startX, int startY)
    {
        Reset(startX, startY);
    }

    public void Reset(int startX, int startY)
    {
        X = startX;
        Y = startY;
        Vy = 0f;
        IsGrounded = false;
    }

    public void Jump()
    {
        if (IsGrounded)
        {
            Vy = JumpVelocity;
            IsGrounded = false;
        }
    }

    public void ApplyGravity(float deltaTime)
    {
        Vy += Gravity * deltaTime;
        if (Vy > 25f) Vy = 25f;
    }
}
