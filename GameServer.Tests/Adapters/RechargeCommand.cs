using GameServer.Interfaces;

namespace GameServer.Tests.Adapters;

public sealed class RechargeCommand(IRechargeable target) : ICommand
{
    public void Execute() => target.Charge += target.Rate;
}
