using System.Reflection;
using System.Runtime.CompilerServices;

namespace GameServer.Adapters;

internal static class AdapterContract
{
    internal static Type RequireVisibleClosedInterface(Type contract, string parameter)
    {
        ArgumentNullException.ThrowIfNull(contract, parameter);
        return contract switch
        {
            { IsInterface: true, IsVisible: true, ContainsGenericParameters: false } => contract,
            _ => throw new ArgumentException("Expected a visible, closed interface.", parameter)
        };
    }

    internal static bool IsInstancePropertyAccessor(MethodInfo method) =>
        !method.IsStatic && method.IsSpecialName &&
        (method.Name.StartsWith("get_", StringComparison.Ordinal) ||
         method.Name.StartsWith("set_", StringComparison.Ordinal));

    internal static bool HasSupportedPropertySignature(PropertyInfo property) =>
        property.GetIndexParameters().Length == 0 &&
        property.PropertyType is { IsByRef: false, IsByRefLike: false, IsPointer: false, IsFunctionPointer: false } &&
        property.SetMethod?.ReturnParameter.GetRequiredCustomModifiers()
            .Contains(typeof(IsExternalInit)) != true;
}
