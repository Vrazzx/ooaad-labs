using GameServer.Commands;
using GameServer.Interfaces;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class SendCommandTests
{
    [Fact]
    public void SendsTheSameCommandWithoutExecutingIt()
    {
        var receiver = new Receiver();
        var sent = new ActionCommand(() => throw new InvalidOperationException());
        new SendCommand(sent, receiver).Execute();
        Assert.Same(sent, receiver.Received);
    }

    [Fact]
    public void PropagatesRejectionFromTheReceiver()
    {
        var rejection = new InvalidOperationException("The receiver has stopped.");
        var send = new SendCommand(new ActionCommand(() => { }), new Receiver(rejection));
        Assert.Same(rejection, Assert.Throws<InvalidOperationException>(send.Execute));
    }

    private sealed class Receiver(Exception? error = null) : ICommandReceiver
    {
        public ICommand? Received { get; private set; }

        public void Receive(ICommand command) => Received = error is null ? command : throw error;
    }
}
