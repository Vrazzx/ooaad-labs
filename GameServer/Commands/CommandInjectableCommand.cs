using GameServer.Interfaces;

namespace GameServer.Commands;

public sealed class CommandInjectableCommand : ICommand, ICommandInjectable
{
    private ICommand? _command;

    public void Inject(ICommand command) => _command = command ?? throw new ArgumentNullException(nameof(command));

    public void Execute() =>
        (_command ?? throw new InvalidOperationException("A command has not been injected.")).Execute();
}
