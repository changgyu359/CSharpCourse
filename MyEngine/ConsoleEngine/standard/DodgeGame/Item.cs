enum ItemType
{
    Shield,
    Laser,
    Bomb
}

class Item : IConsumable
{
    public int X { get; }
    public float Y { get; set; }
    public ItemType Type { get; }

    public char Symbol => Type switch
    {
        ItemType.Shield => 'S',
        ItemType.Laser => 'L',
        ItemType.Bomb => 'B',
        _ => '?'
    };

    public Item(int x, ItemType type)
    {
        X = x;
        Type = type;
    }

    public void OnConsume(PlayScene scene)
    {
        scene.ApplyItem(Type);
    }
}
