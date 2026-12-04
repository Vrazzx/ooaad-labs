using GameServer.Commands;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Models;

public sealed class TorpedoMovementTests
{
    [Fact]
    public void ALaunchedTorpedoKeepsItsVelocityWhenTheShipRotates()
    {
        using var provider = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;
        var game = services.GetRequiredService<Game>();
        var ship = new ShipDefinition(Guid.NewGuid(), Guid.NewGuid(), new Vector(0, 0), new Vector(0, 0),
            default, new Angle(1, 4));
        game.AddShip(ship);

        var launchedFrom = services.GetRequiredService<IGameObjectRepository<Ship>>().Get(ship.Id);
        var launcher = new TorpedoLauncher(launchedFrom, new TorpedoLoadout(ammunition: 1, torpedoSpeed: 2));
        new FireCommand(launcher,
            services.GetRequiredService<IGameObjectRepository<Torpedo>>()).Execute();
        game.Start(ship.OwnerId, ship.Id, "Rotate");
        var first = game.Advance();
        var second = game.Advance();

        Assert.Equal(new Angle(1, 4), Assert.Single(first.Ships).Angle);
        Assert.Equal(new Vector(2, 0), Assert.Single(first.Torpedoes).Location);
        Assert.Equal(new Vector(4, 0), Assert.Single(second.Torpedoes).Location);
    }
}
