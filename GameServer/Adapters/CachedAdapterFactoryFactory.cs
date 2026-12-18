using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class CachedAdapterFactoryFactory(IAdapterFactoryFactory inner) : IAdapterFactoryFactory
{
    private readonly Dictionary<Type, FactoryEntry> _factories = [];
    private readonly object _gate = new();

    public Func<object, object> GetFactory(Type interfaceType)
    {
        ArgumentNullException.ThrowIfNull(interfaceType);
        lock (_gate)
        {
            return (_factories.GetValueOrDefault(interfaceType) ?? CreateEntry(interfaceType)).Factory;
        }
    }

    private FactoryEntry CreateEntry(Type interfaceType)
    {
        var entry = new FactoryEntry(inner.GetFactory(interfaceType));
        _factories.Add(interfaceType, entry);
        return entry;
    }

    private sealed record FactoryEntry(Func<object, object> Factory);
}
