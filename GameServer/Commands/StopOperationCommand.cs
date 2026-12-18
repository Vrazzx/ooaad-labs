using GameServer.Actors;
using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Commands;

internal sealed class StopOperationCommand(ActiveOperations operations, OperationKey key) : ICommand
{
    public void Execute() => operations.Stop(key);
}
