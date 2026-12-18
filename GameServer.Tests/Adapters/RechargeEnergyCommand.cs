using GameServer.Interfaces;

namespace GameServer.Tests.Adapters;

public sealed class RechargeEnergyCommand(IEnergyStore target) : ICommand
{
    public void Execute() => target.Energy += target.RechargeRate;
}
