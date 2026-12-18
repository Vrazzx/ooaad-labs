using System.Reflection;
using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class ValidatedAdapterFactoryFactory(IAdapterFactoryFactory inner) : IAdapterFactoryFactory
{
    public Func<object, object> GetFactory(Type interfaceType)
    {
        var validated = AdapterContract.RequireVisibleClosedInterface(interfaceType, nameof(interfaceType));
        foreach (var contract in AdapterContract.InterfaceHierarchy(validated))
        {
            ValidateMembers(contract);
        }

        return inner.GetFactory(interfaceType);
    }

    private static void ValidateMembers(Type contract)
    {
        const BindingFlags members = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var accessors = new HashSet<MethodInfo>();
        foreach (var property in contract.GetProperties(members))
        {
            accessors.UnionWith(RequireSupportedProperty(property).GetAccessors());
        }

        foreach (var method in contract.GetMethods(members)
                     .Where(method => method.IsStatic || !accessors.Contains(method)))
        {
            throw new NotSupportedException($"Unsupported adapter member '{method.Name}'.");
        }
    }

    private static PropertyInfo RequireSupportedProperty(PropertyInfo property) => property switch
    {
        var member when AdapterContract.HasSupportedPropertySignature(member) => member,
        _ => throw new NotSupportedException($"Unsupported adapter property '{property.Name}'.")
    };
}
