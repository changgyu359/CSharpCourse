namespace ConsoleEngine;

public class MoveCommand : ICommand
{
    private readonly PlatformerGame _game;
    private readonly int _dx;

    public MoveCommand(PlatformerGame game, int dx)
    {
        _game = game;
        _dx = dx;
    }

    public void Execute()
    {
        _game.MovePlayer(_dx);
    }
}
