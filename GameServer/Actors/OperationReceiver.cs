using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Actors;

internal sealed class OperationReceiver(ActiveOperations operations, OperationKey key) : ICommandReceiver
{
    public void Receive(ICommand command) => operations.Start(key, command);
}
