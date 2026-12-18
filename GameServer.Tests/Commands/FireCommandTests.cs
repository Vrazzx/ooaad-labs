using GameServer.Commands;
using GameServer.Models;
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
        var torpedoes = new TorpedoField();
        var command = new FireCommand(launcher, torpedoes);

        command.Execute();

        var torpedo = Assert.Single(torpedoes.Objects);
        Assert.Equal(ship.Id, torpedo.SourceId);
        Assert.Equal(ship.Location, torpedo.Location);
        Assert.Equal(new Vector(0, 3), torpedo.Velocity);
        Assert.Equal(0, launcher.Ammunition);

        Assert.Equal("The ship has no torpedoes left.",
            Assert.Throws<InvalidOperationException>(command.Execute).Message);
        Assert.Single(torpedoes.Objects);
    }

    [Fact]
    public void MissingAndEmptyLaunchersFailWithoutLaunching()
    {
        var ship = new Ship(new ShipDefinition(
            Guid.NewGuid(), Guid.NewGuid(), new Vector(0, 0), new Vector(0, 0), default, default));
        var torpedoes = new TorpedoField();
        var armory = new TorpedoArmory(torpedoes, []);

        Assert.Equal("The ship has no torpedo launcher.",
            Assert.Throws<InvalidOperationException>(() => armory.Fire(ship)).Message);

        armory.Mount(ship, new TorpedoLoadout(ammunition: 0, torpedoSpeed: 3));

        Assert.Equal("The ship has no torpedoes left.",
            Assert.Throws<InvalidOperationException>(() => armory.Fire(ship)).Message);
        Assert.Empty(torpedoes.Objects);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    public void RejectsInvalidLoadouts(int ammunition, int speed)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TorpedoLoadout(ammunition, speed));
    }
}
