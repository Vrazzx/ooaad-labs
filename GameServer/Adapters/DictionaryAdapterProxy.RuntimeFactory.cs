using GameServer.Interfaces;

namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy
{
    internal static object CreateForUObject(Type interfaceType, IUObject gameObject)
    {
        var adapter = Create(interfaceType, typeof(DictionaryAdapterProxy));
        var proxy = (DictionaryAdapterProxy)adapter;
        proxy._read = gameObject.GetProperty;
        proxy._write = (property, value) => gameObject.SetProperty(property, value!);
        return adapter;
    }
}
