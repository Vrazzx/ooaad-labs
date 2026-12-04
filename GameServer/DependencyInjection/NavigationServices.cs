using GameServer.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static class NavigationServices
{
    public static IServiceCollection AddNavigation(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Move", ["Commands.Move"]);
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Rotate", ["Commands.Rotate"]);

        new RegisterIoCDependencyMoveCommand(services).Execute();
        new RegisterIoCDependencyRotateCommand(services).Execute();
        new RegisterIoCDependencyMacroCommand(services).Execute();
        new RegisterIoCDependencyMacroMoveRotate(services).Execute();
        new RegisterIoCDependencySendCommand(services).Execute();
        new RegisterDependencyCommandInjectableCommand(services).Execute();
        new RegisterIoCDependencyActionsStart(services).Execute();
        new RegisterIoCDependencyActionsStop(services).Execute();
        return services;
    }
}
