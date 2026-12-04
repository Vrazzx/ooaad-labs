using GameServer.Actors;
using GameServer.Adapters;
using GameServer.Interfaces;
using GameServer.Models;
using GameServer.Models.Collisions;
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
        services.TryAddSingleton(_ => CollisionTableBuilder.Build([[new GridCell(0, 0)]], 4));
        services.TryAddSingleton<GameCollisions>();
        services.TryAddScoped<Game>();
        services.TryAddSingleton<GameSessionFactory>();
        services.TryAddKeyedScoped<ObjectAdapterFactory<IMovingObject>>(
            "Adapters.IMovingObject", (_, _) => properties => DictionaryAdapterProxy.Create<IMovingObject>(properties));
        services.TryAddKeyedScoped<ObjectAdapterFactory<IRotatingObject>>(
            "Adapters.IRotatingObject", (_, _) => properties => DictionaryAdapterProxy.Create<IRotatingObject>(properties));
        return services;
    }
}
