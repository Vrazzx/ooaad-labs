using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Adapters;

internal sealed class RuleAwarePropertySource(Type contract, object source, IServiceProvider services) : IUObject
{
    private readonly PocoPropertySource _poco = new(source);

    public object GetProperty(string key)
    {
        var serviceKey = (contract, key);
        var rule = services.GetKeyedService<Func<object, object?>>(serviceKey);
        if (rule is not null)
        {
            return rule(source)!;
        }

        if (source is IDictionary<string, object> properties &&
            services.GetKeyedService<AdapterPropertyGetter>(serviceKey) is { } dictionaryRule)
        {
            return dictionaryRule(properties)!;
        }

        return source switch
        {
            IUObject gameObject => gameObject.GetProperty(key),
            IDictionary<string, object> dictionary => dictionary[key],
            _ => _poco.GetProperty(key)
        };
    }

    public void SetProperty(string key, object value)
    {
        var serviceKey = (contract, key);
        var rule = services.GetKeyedService<Action<object, object?>>(serviceKey);
        if (rule is not null)
        {
            rule(source, value);
            return;
        }

        if (source is IDictionary<string, object> properties &&
            services.GetKeyedService<AdapterPropertySetter>(serviceKey) is { } dictionaryRule)
        {
            dictionaryRule(properties, value);
            return;
        }

        switch (source)
        {
            case IUObject gameObject:
                gameObject.SetProperty(key, value);
                break;
            case IDictionary<string, object> dictionary:
                dictionary[key] = value;
                break;
            default:
                _poco.SetProperty(key, value);
                break;
        }
    }
}
