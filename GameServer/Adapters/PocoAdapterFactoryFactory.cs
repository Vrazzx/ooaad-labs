using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class PocoAdapterFactoryFactory(IAdapterFactoryFactory inner) : IAdapterFactoryFactory
{
    public Func<object, object> GetFactory(Type interfaceType)
    {
        var create = inner.GetFactory(interfaceType);
        return source =>
        {
            ArgumentNullException.ThrowIfNull(source);
            return create(source is IUObject ? source : new PocoPropertySource(source));
        };
    }
}
