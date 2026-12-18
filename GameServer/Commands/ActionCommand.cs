using GameServer.Interfaces;

namespace GameServer.Commands;

public sealed class ActionCommand(Action action) : ICommand
{
    public void Execute() => action();
}
