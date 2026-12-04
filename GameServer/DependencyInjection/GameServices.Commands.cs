using GameServer.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static partial class GameServices
{
    static partial void AddCommands(IServiceCollection services) =>
        services.AddGeneratedGameCommands(typeof(MoveCommand).Assembly);
}
