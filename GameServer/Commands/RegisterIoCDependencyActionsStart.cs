using GameServer.Actors;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencyActionsStart(IServiceCollection services) : ICommand
{
    public void Execute()
    {
        services.TryAddScoped<ActiveOperations>();
        services.AddKeyedScoped<GameCommandFactory>("Actions.Start", (scope, _) => order =>
        {
            var key = OperationKey.FromOrder(order);
            var operation = scope.GetRequiredKeyedService<GameCommandFactory>(key.Macro)(order);
            var send = scope.GetRequiredKeyedService<SendCommandFactory>("Commands.Send");
            return send(operation, new OperationReceiver(scope.GetRequiredService<ActiveOperations>(), key));
        });
    }
}
