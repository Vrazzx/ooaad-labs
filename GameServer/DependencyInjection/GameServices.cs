using GameServer.Actors;
using GameServer.Adapters;
using GameServer.Interfaces;
using GameServer.Models;
using GameServer.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static partial class GameServices
{
    public static IServiceCollection AddGameServer(this IServiceCollection services)
    {
        services.AddNavigation();
        AddCommands(services);
        AddAdapters(services);
        AddSimulation(services);
        AddActions(services);
        AddRules(services);
        services.TryAddScoped(typeof(IGameObjectRepository<>), typeof(GameObjectRepository<>));
        services.TryAddScoped<Game>();
        services.TryAddSingleton<GameSessionFactory>();
        services.TryAddKeyedScoped<ObjectAdapterFactory<IMovingObject>>(
            "Adapters.IMovingObject", (_, _) => properties => new ShipNavigationAdapter(properties));
        services.TryAddKeyedScoped<ObjectAdapterFactory<IRotatingObject>>(
            "Adapters.IRotatingObject", (_, _) => properties => new ShipNavigationAdapter(properties));
        return services;
    }

    static partial void AddCommands(IServiceCollection services);
    static partial void AddAdapters(IServiceCollection services);
    static partial void AddSimulation(IServiceCollection services);
    static partial void AddActions(IServiceCollection services);
    static partial void AddRules(IServiceCollection services);
}
