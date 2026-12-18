using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Adapters;

internal sealed class RuleAwarePropertySource(Type contract, object source, IServiceProvider services) : IUObject
{
    private readonly IUObject _fallback = CreateFallback(source);

    public object GetProperty(string key)
    {
        var serviceKey = (contract, key);
        var read = services.GetKeyedService<Func<object, object?>>(serviceKey)
            ?? DictionaryGetter(serviceKey)
            ?? ReadFallback;
        return read(source)!;

        object ReadFallback(object _) => _fallback.GetProperty(key);
    }

    public void SetProperty(string key, object value)
    {
        var serviceKey = (contract, key);
        var write = services.GetKeyedService<Action<object, object?>>(serviceKey)
            ?? DictionarySetter(serviceKey)
            ?? WriteFallback;
        write(source, value);

        void WriteFallback(object _, object? newValue) => _fallback.SetProperty(key, newValue!);
    }

    private Func<object, object?>? DictionaryGetter((Type Contract, string Key) key) => source switch
    {
        IDictionary<string, object> when services.GetKeyedService<AdapterPropertyGetter>(key) is { } rule
            => input => rule((IDictionary<string, object>)input),
        _ => null
    };

    private Action<object, object?>? DictionarySetter((Type Contract, string Key) key) => source switch
    {
        IDictionary<string, object> when services.GetKeyedService<AdapterPropertySetter>(key) is { } rule
            => (input, value) => rule((IDictionary<string, object>)input, value),
        _ => null
    };

    private static IUObject CreateFallback(object source) => source switch
    {
        IUObject gameObject => gameObject,
        IDictionary<string, object> dictionary => new DictionaryPropertySource(dictionary),
        _ => new PocoPropertySource(source)
    };

    private sealed class DictionaryPropertySource(IDictionary<string, object> properties) : IUObject
    {
        public object GetProperty(string key) => properties[key];

        public void SetProperty(string key, object value) => properties[key] = value;
    }
}
