using GameServer.Commands;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class CommandInjectableTests
{
    [Fact]
    public void ExecutesTheInjectedCommand()
    {
        var calls = 0;
        var command = new CommandInjectableCommand();
        command.Inject(new ActionCommand(() => calls++));
        command.Execute();
        Assert.Equal(1, calls);
    }

    [Fact]
    public void RejectsExecutionBeforeInjection()
    {
        var command = new CommandInjectableCommand();
        Assert.Throws<InvalidOperationException>(command.Execute);
        Assert.Throws<ArgumentNullException>(() => command.Inject(null!));
    }
}
