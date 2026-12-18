using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencyMacroCommand(IServiceCollection services) : ICommand
{
    public void Execute() => services.AddKeyedSingleton<MacroCommandFactory>("Commands.Macro",
        (_, _) => commands => new MacroCommand(commands));
}
