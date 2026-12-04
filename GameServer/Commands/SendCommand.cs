using GameServer.Interfaces;

namespace GameServer.Commands;

public sealed class SendCommand(ICommand command, ICommandReceiver receiver) : ICommand
{
    public void Execute() => receiver.Receive(command);
}
