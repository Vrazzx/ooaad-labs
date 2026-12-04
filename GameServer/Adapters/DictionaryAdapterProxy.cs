using System.Reflection;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Adapters;

public class DictionaryAdapterProxy : DispatchProxy
{
    private IDictionary<string, object> _properties = null!;
    private IServiceProvider _services = null!;
    private Type _contract = null!;

    internal static TContract Create<TContract>(IDictionary<string, object> properties, IServiceProvider services)
        where TContract : class
    {
        var adapter = Create<TContract, DictionaryAdapterProxy>();
        var proxy = (DictionaryAdapterProxy)(object)adapter;
        proxy._properties = properties;
        proxy._services = services;
        proxy._contract = typeof(TContract);
        return adapter;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var method = targetMethod?.Name ?? throw new ArgumentNullException(nameof(targetMethod));
        var property = method[4..];
        if (method.StartsWith("get_", StringComparison.Ordinal))
        {
            var read = _services.GetKeyedService<AdapterPropertyGetter>((_contract, property));
            return read is null ? _properties[property] : read(_properties);
        }

        if (method.StartsWith("set_", StringComparison.Ordinal))
        {
            var write = _services.GetKeyedService<AdapterPropertySetter>((_contract, property));
            var value = args![0];
            if (write is null)
            {
                _properties[property] = value!;
            }
            else
            {
                write(_properties, value);
            }

            return null;
        }

        throw new NotSupportedException($"Adapter member '{method}' is not a property accessor.");
    }
}
