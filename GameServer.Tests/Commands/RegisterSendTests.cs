using GameServer.Commands;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RegisterSendTests
{
    [Fact]
    public void ResolvesSendingAsACommand()
    {
        var services = new ServiceCollection();
        new RegisterIoCDependencySendCommand(services).Execute();
        using var provider = services.BuildServiceProvider();
        var factory = provider.GetRequiredKeyedService<SendCommandFactory>("Commands.Send");
        var called = false;
        var command = new ActionCommand(() => called = true);
        Assert.IsType<SendCommand>(factory(command, new Receiver())).Execute();
        Assert.True(called);
    }

    private sealed class Receiver : ICommandReceiver
    {
        public void Receive(ICommand command) => command.Execute();
    }
}
