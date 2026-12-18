using GameServer.Actors;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencyActionsStop(IServiceCollection services) : ICommand
{
    public void Execute() =>
        services.AddKeyedScoped<GameCommandFactory>("Actions.Stop", (scope, _) => order =>
            new StopOperationCommand(scope.GetRequiredService<ActiveOperations>(), OperationKey.FromOrder(order)));
}
