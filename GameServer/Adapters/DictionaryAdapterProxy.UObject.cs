using GameServer.Interfaces;

namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy
{
    internal static TContract CreateForUObject<TContract>(IUObject gameObject)
        where TContract : class
    {
        ArgumentNullException.ThrowIfNull(gameObject);

        var adapter = Create<TContract, DictionaryAdapterProxy>();
        var proxy = (DictionaryAdapterProxy)(object)adapter;
        proxy._read = gameObject.GetProperty;
        proxy._write = (property, value) => gameObject.SetProperty(property, value!);
        return adapter;
    }
}
