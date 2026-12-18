using System.Reflection;
using GameServer.Adapters;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static partial class GeneratedCommandServices
{
    public static IServiceCollection AddAdapterPropertyGetter<TContract, TValue>(
        this IServiceCollection services, string property, Func<IServiceProvider, IDictionary<string, object>, TValue> read)
        where TContract : class
    {
        RequireAccessor<TContract, TValue>(property, static member => member.GetMethod);
        return services.AddKeyedScoped<AdapterPropertyGetter>((typeof(TContract), property),
            (scope, _) => properties => read(scope, properties));
    }

    public static IServiceCollection AddAdapterPropertySetter<TContract, TValue>(
        this IServiceCollection services, string property, Action<IServiceProvider, IDictionary<string, object>, TValue> write)
        where TContract : class
    {
        RequireAccessor<TContract, TValue>(property, static member => member.SetMethod);
        return services.AddKeyedScoped<AdapterPropertySetter>((typeof(TContract), property),
            (scope, _) => (properties, value) => write(scope, properties, (TValue)value!));
    }

    private static MethodInfo RequireAccessor<TContract, TValue>(string name, Func<PropertyInfo, MethodInfo?> accessor)
    {
        var contract = typeof(TContract) switch
        {
            { IsInterface: true } type => type,
            _ => throw InvalidStrategy()
        };

        AdapterPropertyTypes.Validate(contract, nameof(name));
        return Properties(contract)
            .Where(property => property.Name == name && property.PropertyType == typeof(TValue))
            .Select(accessor)
            .FirstOrDefault(method => method is not null) ?? throw InvalidStrategy();

        ArgumentException InvalidStrategy() =>
            new("The strategy must match an adapter property and its type.", nameof(name));
    }
}
