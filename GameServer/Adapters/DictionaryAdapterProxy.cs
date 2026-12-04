using System.Reflection;

namespace GameServer.Adapters;

public class DictionaryAdapterProxy : DispatchProxy
{
    private IDictionary<string, object> _properties = null!;

    internal static TContract Create<TContract>(IDictionary<string, object> properties)
        where TContract : class
    {
        var adapter = Create<TContract, DictionaryAdapterProxy>();
        var proxy = (DictionaryAdapterProxy)(object)adapter;
        proxy._properties = properties;
        return adapter;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var method = targetMethod?.Name ?? throw new ArgumentNullException(nameof(targetMethod));
        var property = method[4..];
        if (method.StartsWith("get_", StringComparison.Ordinal))
        {
            return _properties[property];
        }

        if (method.StartsWith("set_", StringComparison.Ordinal))
        {
            _properties[property] = args![0]!;
            return null;
        }

        throw new NotSupportedException($"Adapter member '{method}' is not a property accessor.");
    }
}
