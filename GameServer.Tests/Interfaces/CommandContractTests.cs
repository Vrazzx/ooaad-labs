using GameServer.Commands;
using GameServer.Interfaces;
using Xunit;

namespace GameServer.Tests.Interfaces;

public sealed class CommandContractTests
{
    [Fact]
    public void CommandExecutesItsOperation()
    {
        var executed = false;
        ICommand command = new ActionCommand(() => executed = true);

        command.Execute();

        Assert.True(executed);
    }
}
