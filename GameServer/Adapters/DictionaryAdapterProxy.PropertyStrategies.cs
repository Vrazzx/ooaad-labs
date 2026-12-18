using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy
{
    partial void Configure(IServiceProvider services, Type contract)
    {
        _read = property =>
        {
            var read = services.GetKeyedService<AdapterPropertyGetter>((contract, property)) ?? ReadDefault;
            return read(_properties);

            object? ReadDefault(IDictionary<string, object> properties) => properties[property];
        };
        _write = (property, value) =>
        {
            var write = services.GetKeyedService<AdapterPropertySetter>((contract, property)) ?? WriteDefault;
            write(_properties, value);

            void WriteDefault(IDictionary<string, object> properties, object? newValue) =>
                properties[property] = newValue!;
        };
    }
}
