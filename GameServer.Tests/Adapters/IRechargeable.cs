namespace GameServer.Tests.Adapters;

public interface IRechargeable : IChargeLevel
{
    int Rate { get; }
}
