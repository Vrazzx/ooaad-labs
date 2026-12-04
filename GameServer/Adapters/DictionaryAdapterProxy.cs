using System.Reflection;

namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy : DispatchProxy
{
    private IDictionary<string, object> _properties = null!;
    private Func<string, object?>? _read = null;
    private Action<string, object?>? _write = null;

    internal static TContract Create<TContract>(IDictionary<string, object> properties, IServiceProvider services)
        where TContract : class
    {
        var adapter = Create<TContract, DictionaryAdapterProxy>();
        var proxy = (DictionaryAdapterProxy)(object)adapter;
        proxy._properties = properties;
        proxy.Configure(services, typeof(TContract));
        return adapter;
    }

    partial void Configure(IServiceProvider services, Type contract);

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var method = targetMethod?.Name ?? throw new ArgumentNullException(nameof(targetMethod));
        if (method.StartsWith("get_", StringComparison.Ordinal))
        {
            var property = method[4..];
            return _read is null ? _properties[property] : _read(property);
        }

        if (method.StartsWith("set_", StringComparison.Ordinal))
        {
            var property = method[4..];
            if (_write is null)
            {
                _properties[property] = args![0]!;
            }
            else
            {
                _write(property, args![0]);
            }

            return null;
        }

        throw new NotSupportedException($"Adapter member '{method}' is not a property accessor.");
    }
}
