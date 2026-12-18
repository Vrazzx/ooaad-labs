using System.Reflection;
using System.Runtime.CompilerServices;
using GameServer.Interfaces;

namespace GameServer.Adapters;

public sealed class ValidatedAdapterFactoryFactory(IAdapterFactoryFactory inner) : IAdapterFactoryFactory
{
    public Func<object, object> GetFactory(Type interfaceType)
    {
        ArgumentNullException.ThrowIfNull(interfaceType);
        if (!interfaceType.IsInterface || !interfaceType.IsVisible || interfaceType.ContainsGenericParameters)
        {
            throw new ArgumentException("Expected a visible, closed interface.", nameof(interfaceType));
        }

        foreach (var contract in interfaceType.GetInterfaces().Prepend(interfaceType))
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
            var type = property.PropertyType;
            if (property.GetIndexParameters().Length != 0 || type.IsByRef || type.IsByRefLike ||
                type.IsPointer || type.IsFunctionPointer ||
                property.SetMethod?.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)) == true)
            {
                throw new NotSupportedException($"Unsupported adapter property '{property.Name}'.");
            }

            accessors.UnionWith(property.GetAccessors());
        }

        foreach (var method in contract.GetMethods(members))
        {
            if (method.IsStatic || !accessors.Contains(method))
            {
                throw new NotSupportedException($"Unsupported adapter member '{method.Name}'.");
            }
        }
    }
}
