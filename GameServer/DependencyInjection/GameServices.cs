using GameServer.Actors;
using GameServer.Adapters;
using GameServer.Interfaces;
using GameServer.Models;
using GameServer.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static class GameServices
{
    public static IServiceCollection AddGameServer(this IServiceCollection services)
    {
        services.AddNavigation();
        services.TryAddScoped(typeof(IGameObjectRepository<>), typeof(GameObjectRepository<>));
        services.TryAddScoped<Game>();
        services.TryAddSingleton<GameSessionFactory>();
        services.TryAddKeyedScoped<ObjectAdapterFactory<IMovingObject>>(
            "Adapters.IMovingObject", (_, _) => properties => new ShipNavigationAdapter(properties));
        services.TryAddKeyedScoped<ObjectAdapterFactory<IRotatingObject>>(
            "Adapters.IRotatingObject", (_, _) => properties => new ShipNavigationAdapter(properties));
        return services;
    }
}
