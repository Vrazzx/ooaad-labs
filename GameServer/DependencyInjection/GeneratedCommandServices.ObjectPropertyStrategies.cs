using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static partial class GeneratedCommandServices
{
    public static IServiceCollection AddObjectAdapterPropertyGetter<TContract, TValue>(
        this IServiceCollection services, string property, Func<IServiceProvider, object, TValue> read)
        where TContract : class
    {
        ArgumentNullException.ThrowIfNull(read);
        RequireAccessor<TContract, TValue>(property, static member => member.GetMethod);
        return services.AddKeyedScoped<Func<object, object?>>((typeof(TContract), property),
            (scope, _) => source => read(scope, source));
    }

    public static IServiceCollection AddObjectAdapterPropertySetter<TContract, TValue>(
        this IServiceCollection services, string property, Action<IServiceProvider, object, TValue> write)
        where TContract : class
    {
        ArgumentNullException.ThrowIfNull(write);
        RequireAccessor<TContract, TValue>(property, static member => member.SetMethod);
        return services.AddKeyedScoped<Action<object, object?>>((typeof(TContract), property),
            (scope, _) => (source, value) => write(scope, source, (TValue)value!));
    }
}
