namespace GameServer.Interfaces;

public interface IAdapterFactoryFactory
{
    Func<object, object> GetFactory(Type interfaceType);
}
