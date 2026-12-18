using GameServer.Interfaces;

namespace GameServer.Commands;

public sealed class MacroCommand(params ICommand[] commands) : ICommand
{
    private readonly ICommand[] _commands = (ICommand[])commands.Clone();

    public void Execute() => Array.ForEach(_commands, command => command.Execute());
}
