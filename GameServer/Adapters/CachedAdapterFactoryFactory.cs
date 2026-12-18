using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class CachedAdapterFactoryFactory(IAdapterFactoryFactory inner) : IAdapterFactoryFactory
{
    private readonly Dictionary<Type, Func<object, object>> _factories = [];
    private readonly object _gate = new();

    public Func<object, object> GetFactory(Type interfaceType)
    {
        ArgumentNullException.ThrowIfNull(interfaceType);
        lock (_gate)
        {
            if (_factories.TryGetValue(interfaceType, out var factory))
            {
                return factory;
            }

            factory = inner.GetFactory(interfaceType);
            _factories.Add(interfaceType, factory);
            return factory;
        }
    }
}
