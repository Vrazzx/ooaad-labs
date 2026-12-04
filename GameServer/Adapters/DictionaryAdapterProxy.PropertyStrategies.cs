using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy
{
    partial void Configure(IServiceProvider services, Type contract)
    {
        _read = property =>
        {
            var read = services.GetKeyedService<AdapterPropertyGetter>((contract, property));
            return read is null ? _properties[property] : read(_properties);
        };
        _write = (property, value) =>
        {
            var write = services.GetKeyedService<AdapterPropertySetter>((contract, property));
            if (write is null)
            {
                _properties[property] = value!;
            }
            else
            {
                write(_properties, value);
            }
        };
    }
}
