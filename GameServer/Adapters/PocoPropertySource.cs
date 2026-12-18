using System.Reflection;
using GameServer.Interfaces;

namespace GameServer.Adapters;

internal sealed class PocoPropertySource(object source) : IUObject
{
    public object GetProperty(string key) =>
        FindProperty(key, static property => property.GetMethod, "read").GetValue(source)!;

    public void SetProperty(string key, object value) =>
        FindProperty(key, static property => property.SetMethod, "write").SetValue(source, value);

    private PropertyInfo FindProperty(string key, Func<PropertyInfo, MethodInfo?> accessor, string operation)
    {
        var type = source.GetType();
        return type.GetProperty(key, BindingFlags.Public | BindingFlags.Instance) switch
        {
            { } property when accessor(property) is { IsPublic: true } && property.GetIndexParameters().Length == 0
                => property,
            _ => throw new InvalidOperationException($"Cannot {operation} property '{key}' on '{type}'.")
        };
    }
}
