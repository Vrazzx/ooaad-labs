using GameServer.Commands;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class MacroCommandTests
{
    [Fact]
    public void ExecutesAllCommandsInOrder()
    {
        var order = new List<int>();
        var macro = new MacroCommand(new ActionCommand(() => order.Add(1)),
            new ActionCommand(() => order.Add(2)), new ActionCommand(() => order.Add(3)));
        new MacroCommand().Execute();
        macro.Execute();
        Assert.Equal(new[] { 1, 2, 3 }, order);
    }

    [Fact]
    public void StopsAtTheFirstException()
    {
        var order = new List<int>();
        var error = new InvalidOperationException();
        var macro = new MacroCommand(new ActionCommand(() => order.Add(1)),
            new ActionCommand(() => throw error), new ActionCommand(() => order.Add(3)));
        Assert.Same(error, Assert.Throws<InvalidOperationException>(macro.Execute));
        Assert.Equal(new[] { 1 }, order);
    }
}
