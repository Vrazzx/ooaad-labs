using GameServer.Interfaces;

namespace GameServer.Tests.Commands;

internal sealed class ActionCommand(Action action) : ICommand
{
    public void Execute() => action();
}
