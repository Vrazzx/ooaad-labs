using System.Reflection;

namespace GameServer.Adapters;

public static class AdapterContractDiscovery
{
    public static IReadOnlyList<Type> Discover(params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        return assemblies.Distinct()
            .SelectMany(assembly => assembly.GetExportedTypes())
            .Where(type => type.IsInterface && !type.ContainsGenericParameters &&
                           type.IsDefined(typeof(AdapterContractAttribute), inherit: false))
            .OrderBy(type => type.AssemblyQualifiedName, StringComparer.Ordinal)
            .ToArray();
    }
}
