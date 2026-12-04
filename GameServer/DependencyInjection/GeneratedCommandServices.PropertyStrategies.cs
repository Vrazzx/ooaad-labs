using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static partial class GeneratedCommandServices
{
    public static IServiceCollection AddAdapterPropertyGetter<TContract, TValue>(
        this IServiceCollection services, string property, Func<IServiceProvider, IDictionary<string, object>, TValue> read)
        where TContract : class
    {
        ValidateProperty<TContract, TValue>(property, isGetter: true);
        return services.AddKeyedScoped<AdapterPropertyGetter>((typeof(TContract), property),
            (scope, _) => properties => read(scope, properties));
    }

    public static IServiceCollection AddAdapterPropertySetter<TContract, TValue>(
        this IServiceCollection services, string property, Action<IServiceProvider, IDictionary<string, object>, TValue> write)
        where TContract : class
    {
        ValidateProperty<TContract, TValue>(property, isGetter: false);
        return services.AddKeyedScoped<AdapterPropertySetter>((typeof(TContract), property),
            (scope, _) => (properties, value) => write(scope, properties, (TValue)value!));
    }

    private static void ValidateProperty<TContract, TValue>(string name, bool isGetter)
    {
        if (!typeof(TContract).IsInterface || !Properties(typeof(TContract)).Any(property =>
            property.Name == name && property.PropertyType == typeof(TValue) &&
            (isGetter ? property.GetMethod : property.SetMethod) is not null))
        {
            throw new ArgumentException("The strategy must match an adapter property and its type.", nameof(name));
        }
    }
}
