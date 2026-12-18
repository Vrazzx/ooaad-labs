using GameServer.Interfaces;

namespace GameServer.Models;

public sealed class GameObject : IUObject
{
    private readonly Dictionary<string, object> _properties = new(StringComparer.Ordinal);

    public object GetProperty(string key) => _properties[key];

    public void SetProperty(string key, object value) => _properties[key] = value;
}
