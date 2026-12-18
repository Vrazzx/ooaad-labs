using System.Reflection;
using GameServer.Interfaces;

namespace GameServer.Adapters;

public static class AdapterBuilderExtensions
{
    public static void AddInterfaceProperties(this IAdapterBuilder builder, Type contract)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var properties = AdapterContract.InterfaceHierarchy(contract)
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .DistinctBy(property => (property.Name, property.PropertyType, property.CanRead, property.CanWrite,
                Indexer: property.GetIndexParameters().Length != 0))
            .OrderBy(property => property.Name, StringComparer.Ordinal);

        foreach (var property in properties)
        {
            builder.AddMember(property);
        }
    }
}
