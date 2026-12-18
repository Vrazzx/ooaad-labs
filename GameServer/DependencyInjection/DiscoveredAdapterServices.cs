using System.Reflection;
using GameServer.Adapters;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static class DiscoveredAdapterServices
{
    public static IServiceCollection AddDiscoveredGameAdapters(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.TryAddScoped<IAdapterFactoryFactory>(scope => new CachedAdapterFactoryFactory(
            new ValidatedAdapterFactoryFactory(new PropertyResolvingAdapterFactoryFactory(new AdapterFactoryFactory(), scope))));

        var register = typeof(DiscoveredAdapterServices).GetMethod(nameof(Register), BindingFlags.Static | BindingFlags.NonPublic)!;
        var contracts = AdapterContractDiscovery.Discover(assemblies)
            .Concat([typeof(IMovingObject), typeof(IRotatingObject)]).Distinct();
        foreach (var contract in contracts)
        {
            register.MakeGenericMethod(contract).Invoke(null, [services]);
        }

        return services;
    }

    private static void Register<TContract>(IServiceCollection services) where TContract : class
    {
        var contract = typeof(TContract);
        var shortKey = $"Adapters.{contract.Name}";
        var fullKey = $"Adapters.{contract.FullName!.Replace('.', '_')}Adapter";

        services.TryAddScoped<Func<object, TContract>>(scope =>
        {
            var create = scope.GetRequiredService<IAdapterFactoryFactory>().GetFactory(contract);
            return source => (TContract)create(source);
        });
        services.AddKeyedScoped<ObjectAdapterFactory<TContract>>(shortKey, (scope, _) =>
        {
            var create = scope.GetRequiredService<Func<object, TContract>>();
            return source => create(source);
        });
        services.AddKeyedScoped<ObjectAdapterFactory<TContract>>(fullKey,
            (scope, _) => scope.GetRequiredKeyedService<ObjectAdapterFactory<TContract>>(shortKey));
        services.TryAddScoped<UObjectAdapterFactory<TContract>>(scope =>
        {
            var create = scope.GetRequiredService<Func<object, TContract>>();
            return source => create(source);
        });
    }
}
