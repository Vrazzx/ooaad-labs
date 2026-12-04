using GameServer.Interfaces;
using GameServer.Models.Collisions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static partial class GameServices
{
    static partial void AddRules(IServiceCollection services)
    {
        services.TryAddSingleton(_ => CollisionTableBuilder.Build([[new GridCell(0, 0)]], 4));
        services.AddScoped<GameCollisions>();
        services.AddScoped<IGameShipRule>(scope => scope.GetRequiredService<GameCollisions>());
        services.AddScoped<ITorpedoLoadoutRule>(scope => scope.GetRequiredService<GameCollisions>());
        services.AddScoped<CollisionObserver>();
        services.AddScoped<IGameTickObserver>(scope => scope.GetRequiredService<CollisionObserver>());
        services.AddScoped<IGameSnapshotContributor>(scope => scope.GetRequiredService<CollisionObserver>());
    }
}
