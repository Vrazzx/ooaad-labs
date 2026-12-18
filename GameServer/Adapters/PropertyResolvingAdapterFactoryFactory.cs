using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class PropertyResolvingAdapterFactoryFactory(
    IAdapterFactoryFactory inner, IServiceProvider services) : IAdapterFactoryFactory
{
    public Func<object, object> GetFactory(Type interfaceType)
    {
        var create = inner.GetFactory(interfaceType);
        return source =>
        {
            ArgumentNullException.ThrowIfNull(source);
            return create(new RuleAwarePropertySource(interfaceType, source, services));
        };
    }
}
