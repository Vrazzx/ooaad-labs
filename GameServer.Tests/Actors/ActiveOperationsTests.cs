using GameServer.Actors;
using GameServer.Commands;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class ActiveOperationsTests
{
    [Fact]
    public void StartsDuringTickWaitAndStoppedOperationsAreSkipped()
    {
        var operations = new ActiveOperations();
        var ship = Guid.NewGuid();
        var first = new OperationKey(ship, "First");
        var second = new OperationKey(ship, "Second");
        var third = new OperationKey(ship, "Third");
        var calls = new List<string>();

        operations.Start(first, new ActionCommand(() =>
        {
            calls.Add("first");
            operations.Stop(second);
            operations.Start(third, new ActionCommand(() => calls.Add("third")));
        }));
        operations.Start(second, new ActionCommand(() => calls.Add("second")));

        operations.Execute();
        Assert.Equal(["first"], calls);

        operations.Execute();
        Assert.Equal(["first", "first", "third"], calls);
    }
}
