// Rock.cs — 돌 하나
class Rock : IConsumable
{
    public int X { get; set; }
    public float Y { get; set; }   // 칸 사이도 움직이게
    public char Symbol => '*';

    public Rock(int x) { X = x; }

    public void OnConsume(PlayScene scene)
    {
        scene.HitByRock();
    }
}
