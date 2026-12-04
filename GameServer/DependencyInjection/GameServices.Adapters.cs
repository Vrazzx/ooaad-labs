using GameServer.Adapters;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static partial class GameServices
{
    static partial void AddAdapters(IServiceCollection services)
    {
        services.TryAddKeyedScoped<ObjectAdapterFactory<IMovingObject>>("Adapters.IMovingObject",
            (scope, _) => properties => DictionaryAdapterProxy.Create<IMovingObject>(properties, scope));
        services.TryAddKeyedScoped<ObjectAdapterFactory<IRotatingObject>>("Adapters.IRotatingObject",
            (scope, _) => properties => DictionaryAdapterProxy.Create<IRotatingObject>(properties, scope));
    }
}
