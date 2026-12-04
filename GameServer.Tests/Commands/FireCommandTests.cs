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
            Guid.NewGuid(), Guid.NewGuid(), new Vector(5, 6), new Vector(0, 0), new Angle(1, 4), default, 1, 3));
        var torpedoes = new GameObjectRepository<Torpedo>();
        var command = new FireCommand(ship, torpedoes);

        command.Execute();

        var torpedo = Assert.Single(torpedoes.Objects).Snapshot();
        Assert.Equal(ship.Id, torpedo.SourceId);
        Assert.Equal(ship.Location, torpedo.Location);
        Assert.Equal(new Vector(0, 3), torpedo.Velocity);
        Assert.Equal(0, ship.Ammunition);

        Assert.Throws<InvalidOperationException>(command.Execute);
        Assert.Single(torpedoes.Objects);
    }
}
