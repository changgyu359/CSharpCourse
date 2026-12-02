using ConsoleEngine;

interface IConsumable
{
    int X { get; }
    float Y { get; set; }
    char Symbol { get; }
    void OnConsume(PlayScene scene);
}
