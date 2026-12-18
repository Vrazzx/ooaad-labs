using GameServer.Interfaces;
using GameServer.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencyMacroMoveRotate(IServiceCollection services) : ICommand
{
    public void Execute()
    {
        Register("Move");
        Register("Rotate");
    }

    private void Register(string operation) =>
        services.AddKeyedScoped<GameCommandFactory>($"Macro.{operation}",
            (scope, _) => new CreateMacroCommandStrategy(scope, $"Specs.{operation}").Resolve);
}
