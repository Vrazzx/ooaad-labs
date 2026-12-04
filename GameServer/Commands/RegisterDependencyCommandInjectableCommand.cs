using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterDependencyCommandInjectableCommand(IServiceCollection services) : ICommand
{
    public void Execute()
    {
        Register("Commands.CommandInjectable");
        Register("Commands.CommadInjectable");
    }

    private void Register(string key)
    {
        services.AddKeyedTransient<CommandInjectableCommand>(key);
        services.AddKeyedTransient<ICommand>(key,
            (provider, _) => provider.GetRequiredKeyedService<CommandInjectableCommand>(key));
        services.AddKeyedTransient<ICommandInjectable>(key,
            (provider, _) => provider.GetRequiredKeyedService<CommandInjectableCommand>(key));
    }
}
