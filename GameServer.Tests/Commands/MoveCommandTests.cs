using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class MoveCommandTests
{
    [Fact]
    public void AppliesOneDisplacement()
    {
        var target = new MovingObject();
        new MoveCommand(target).Execute();
        Assert.Equal(new Vector(8, 6), target.Location);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void PropagatesEachAccessFailure(int access)
    {
        var target = new MovingObject(access);
        Assert.Same(target.Error, Assert.Throws<InvalidOperationException>(new MoveCommand(target).Execute));
    }

    private sealed class MovingObject(int failingAccess = 0) : IMovingObject
    {
        private Vector _location = new(12, 5);
        public InvalidOperationException Error { get; } = new("Unavailable game property.");

        public Vector Location
        {
            get => failingAccess == 1 ? throw Error : _location;
            set => _location = failingAccess == 3 ? throw Error : value;
        }

        public Vector Velocity => failingAccess == 2 ? throw Error : new Vector(-4, 1);
    }
}
