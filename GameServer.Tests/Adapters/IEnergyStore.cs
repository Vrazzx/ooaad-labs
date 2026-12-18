using GameServer.Adapters;

namespace GameServer.Tests.Adapters;

[AdapterContract]
public interface IEnergyStore
{
    int Energy { get; set; }
    int RechargeRate { get; }
}
