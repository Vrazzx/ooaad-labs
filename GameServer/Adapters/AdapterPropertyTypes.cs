using System.Reflection;

namespace GameServer.Adapters;

internal static class AdapterPropertyTypes
{
    internal static void Validate(Type contract, string parameter)
    {
        var properties = contract.GetInterfaces().Prepend(contract)
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
        var conflicts = properties.GroupBy(property => property.Name, StringComparer.Ordinal)
            .Where(group => group.Select(property => property.PropertyType).Distinct().Skip(1).Any())
            .OrderBy(group => group.Key, StringComparer.Ordinal);

        foreach (var conflict in conflicts)
        {
            var types = conflict.Select(property => property.PropertyType).Distinct()
                .Select(type => type.FullName).Order(StringComparer.Ordinal);
            throw new ArgumentException(
                $"Conflicting types for '{contract.FullName}.{conflict.Key}': {string.Join(", ", types)}.", parameter);
        }
    }
}
