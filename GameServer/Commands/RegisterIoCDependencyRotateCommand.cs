using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencyRotateCommand(IServiceCollection services) : ICommand
{
    public void Execute() =>
        services.AddKeyedScoped<GameCommandFactory>("Commands.Rotate", (scope, _) =>
            gameObject => new RotateCommand(scope
                .GetRequiredKeyedService<ObjectAdapterFactory<IRotatingObject>>("Adapters.IRotatingObject")(gameObject)));
}
