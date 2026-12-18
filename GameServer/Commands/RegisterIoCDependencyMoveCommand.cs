using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencyMoveCommand(IServiceCollection services) : ICommand
{
    public void Execute() =>
        services.AddKeyedScoped<GameCommandFactory>("Commands.Move", (scope, _) =>
            gameObject => new MoveCommand(scope
                .GetRequiredKeyedService<ObjectAdapterFactory<IMovingObject>>("Adapters.IMovingObject")(gameObject)));
}
