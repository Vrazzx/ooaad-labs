using System.Reflection;

namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy : DispatchProxy
{
    private static readonly IReadOnlyDictionary<string, Accessor> Accessors =
        new Dictionary<string, Accessor>(StringComparer.Ordinal)
        {
            ["get_"] = static (proxy, name, _) => proxy._read(name),
            ["set_"] = static (proxy, name, args) => proxy.Write(name, args![0])
        };

    private delegate object? Accessor(DictionaryAdapterProxy proxy, string name, object?[]? args);

    private IDictionary<string, object> _properties = null!;
    private Func<string, object?> _read = null!;
    private Action<string, object?> _write = null!;

    internal static TContract Create<TContract>(IDictionary<string, object> properties, IServiceProvider services)
        where TContract : class
    {
        var adapter = Create<TContract, DictionaryAdapterProxy>();
        var proxy = (DictionaryAdapterProxy)(object)adapter;
        proxy._properties = properties;
        proxy._read = proxy.ReadFromDictionary;
        proxy._write = proxy.WriteToDictionary;
        proxy.Configure(services, typeof(TContract));
        return adapter;
    }

    partial void Configure(IServiceProvider services, Type contract);

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var method = targetMethod?.Name ?? throw new ArgumentNullException(nameof(targetMethod));
        const int prefixLength = 4;
        var prefix = method[..Math.Min(prefixLength, method.Length)];
        var accessor = Accessors.GetValueOrDefault(prefix)
            ?? throw new NotSupportedException($"Adapter member '{method}' is not a property accessor.");
        return accessor(this, method[prefixLength..], args);
    }

    private object? ReadFromDictionary(string name) => _properties[name];

    private void WriteToDictionary(string name, object? value) => _properties[name] = value!;

    private object? Write(string name, object? value)
    {
        _write(name, value);
        return null;
    }
}
