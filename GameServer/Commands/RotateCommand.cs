using GameServer.Interfaces;

namespace GameServer.Commands;

public sealed class RotateCommand(IRotatingObject target) : ICommand
{
    public void Execute() => target.Angle = target.Angle + target.AngularVelocity;
}
