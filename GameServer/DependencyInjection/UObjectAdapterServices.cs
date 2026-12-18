using GameServer.Adapters;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static class UObjectAdapterServices
{
    public static IServiceCollection AddUObjectAdapter<TContract>(this IServiceCollection services)
        where TContract : class
    {
        services.TryAddScoped<UObjectAdapterFactory<TContract>>(
            _ => DictionaryAdapterProxy.CreateForUObject<TContract>);
        return services;
    }
}
