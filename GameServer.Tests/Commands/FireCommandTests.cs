using GameServer.Commands;
using GameServer.Models;
using GameServer.Repositories;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class FireCommandTests
{
    [Fact]
    public void FiresInTheCurrentDirectionAndSpendsOneTorpedo()
    {
        var ship = new Ship(new ShipDefinition(
            Guid.NewGuid(), Guid.NewGuid(), new Vector(5, 6), new Vector(0, 0), new Angle(1, 4), default));
        var launcher = new TorpedoLauncher(ship, new TorpedoLoadout(ammunition: 1, torpedoSpeed: 3));
        var torpedoes = new GameObjectRepository<Torpedo>();
        var command = new FireCommand(launcher, torpedoes);

        command.Execute();

        var torpedo = Assert.Single(torpedoes.Objects).Snapshot();
        Assert.Equal(ship.Id, torpedo.SourceId);
        Assert.Equal(ship.Location, torpedo.Location);
        Assert.Equal(new Vector(0, 3), torpedo.Velocity);
        Assert.Equal(0, launcher.Ammunition);

        Assert.Throws<InvalidOperationException>(command.Execute);
        Assert.Single(torpedoes.Objects);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    public void RejectsInvalidLoadouts(int ammunition, int speed)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TorpedoLoadout(ammunition, speed));
    }
}
