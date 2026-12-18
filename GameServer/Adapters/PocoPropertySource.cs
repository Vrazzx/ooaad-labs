using System.Reflection;
using GameServer.Interfaces;

namespace GameServer.Adapters;

internal sealed class PocoPropertySource(object source) : IUObject
{
    public object GetProperty(string key) =>
        FindProperty(key, requireSetter: false).GetValue(source)!;

    public void SetProperty(string key, object value) =>
        FindProperty(key, requireSetter: true).SetValue(source, value);

    private PropertyInfo FindProperty(string key, bool requireSetter)
    {
        var property = source.GetType().GetProperty(key, BindingFlags.Public | BindingFlags.Instance);
        var accessor = requireSetter ? property?.SetMethod : property?.GetMethod;
        if (property is null || accessor is not { IsPublic: true } || property.GetIndexParameters().Length != 0)
        {
            var operation = requireSetter ? "write" : "read";
            throw new InvalidOperationException($"Cannot {operation} property '{key}' on '{source.GetType()}'.");
        }

        return property;
    }
}
