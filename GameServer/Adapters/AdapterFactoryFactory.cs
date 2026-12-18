using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class AdapterFactoryFactory : IAdapterFactoryFactory
{
    public Func<object, object> GetFactory(Type interfaceType)
    {
        ArgumentNullException.ThrowIfNull(interfaceType);
        if (!interfaceType.IsInterface || interfaceType.ContainsGenericParameters)
        {
            throw new ArgumentException("Expected a closed interface.", nameof(interfaceType));
        }

        return source =>
        {
            ArgumentNullException.ThrowIfNull(source);
            if (source is not IUObject gameObject)
            {
                throw new ArgumentException("Expected an IUObject.", nameof(source));
            }

            return DictionaryAdapterProxy.CreateForUObject(interfaceType, gameObject);
        };
    }
}
