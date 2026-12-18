using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class AdapterFactoryFactory : IAdapterFactoryFactory
{
    public Func<object, object> GetFactory(Type interfaceType)
    {
        var contract = AdapterContract.RequireClosedInterface(interfaceType);
        return source => DictionaryAdapterProxy.CreateForUObject(contract, RequireGameObject(source));
    }

    private static IUObject RequireGameObject(object source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source as IUObject ?? throw new ArgumentException("Expected an IUObject.", nameof(source));
    }
}
