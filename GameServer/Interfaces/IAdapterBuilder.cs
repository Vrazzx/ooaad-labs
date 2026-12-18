using System.Reflection;

namespace GameServer.Interfaces;

public interface IAdapterBuilder
{
    void AddMember(PropertyInfo property);
    string Build();
}
