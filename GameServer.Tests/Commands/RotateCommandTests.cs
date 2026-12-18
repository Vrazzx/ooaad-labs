using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RotateCommandTests
{
    [Fact]
    public void AddsAngularVelocityToCurrentHeading()
    {
        var target = new RotatingObject();
        new RotateCommand(target).Execute();
        Assert.Equal(new Angle(1, 4), target.Angle);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void PropagatesEachAccessFailure(int access)
    {
        var target = new RotatingObject(access);
        Assert.Same(target.Error, Assert.Throws<InvalidOperationException>(new RotateCommand(target).Execute));
    }

    private sealed class RotatingObject(int failingAccess = 0) : IRotatingObject
    {
        private Angle _angle = new(1, 8);
        public InvalidOperationException Error { get; } = new("Unavailable game property.");

        public Angle Angle
        {
            get => failingAccess == 1 ? throw Error : _angle;
            set => _angle = failingAccess == 3 ? throw Error : value;
        }

        public Angle AngularVelocity => failingAccess == 2 ? throw Error : new Angle(1, 8);
    }
}
