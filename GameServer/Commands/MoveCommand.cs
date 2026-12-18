using GameServer.Interfaces;

namespace GameServer.Commands;

public sealed class MoveCommand(IMovingObject target) : ICommand
{
    public void Execute() => target.Location = target.Location + target.Velocity;
}
