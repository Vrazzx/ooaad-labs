using GameServer.Actors;
using GameServer.DependencyInjection;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class GameSessionTests
{
    [Fact]
    public async Task OnlyTheOwnerCanFireAndTheTorpedoMovesInItsInitialDirection()
    {
        using var services = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        await using var game = await services.GetRequiredService<GameSessionFactory>().CreateAsync();
        var ship = CreateShip();
        var token = TestContext.Current.CancellationToken;

        await game.AddShipAsync(ship, token);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => game.FireAsync(Guid.NewGuid(), ship.Id, token));
        var before = await game.ReadAsync(token);
        Assert.Empty(before.Torpedoes);
        Assert.Equal(1, Assert.Single(before.Ships).Ammunition);

        await game.FireAsync(ship.OwnerId, ship.Id, token);
        await Assert.ThrowsAsync<InvalidOperationException>(() => game.FireAsync(ship.OwnerId, ship.Id, token));
        await game.StartAsync(ship.OwnerId, ship.Id, "Rotate", token);
        var first = await game.TickAsync(token);
        var second = await game.TickAsync(token);

        Assert.Equal(new Angle(1, 4), Assert.Single(first.Ships).Angle);
        Assert.Equal(0, Assert.Single(first.Ships).Ammunition);
        Assert.Equal(ship.Id, Assert.Single(first.Torpedoes).SourceId);
        Assert.Equal(new Vector(2, 0), Assert.Single(first.Torpedoes).Location);
        Assert.Equal(new Vector(4, 0), Assert.Single(second.Torpedoes).Location);
        Assert.Equal(2, second.Tick);
    }

    [Fact]
    public async Task ShipsAndNavigationAreIsolatedByGame()
    {
        using var services = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        var factory = services.GetRequiredService<GameSessionFactory>();
        await using var game = await factory.CreateAsync();
        await using var otherGame = await factory.CreateAsync();
        var ship = CreateShip();
        var token = TestContext.Current.CancellationToken;
        await game.AddShipAsync(ship, token);

        await Assert.ThrowsAsync<ArgumentException>(() => game.AddShipAsync(ship, token));
        await Assert.ThrowsAsync<ArgumentException>(() => game.AddShipAsync(ship with { TorpedoSpeed = 0 }, token));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => otherGame.FireAsync(ship.OwnerId, ship.Id, token));

        await game.StartAsync(ship.OwnerId, ship.Id, "Move", token);
        Assert.Equal(new Vector(1, 0), Assert.Single((await game.TickAsync(token)).Ships).Location);

        await game.StopAsync(ship.OwnerId, ship.Id, "Move", token);
        Assert.Equal(new Vector(1, 0), Assert.Single((await game.TickAsync(token)).Ships).Location);
        Assert.Empty((await otherGame.ReadAsync(token)).Ships);
    }

    private static ShipDefinition CreateShip() =>
        new(Guid.NewGuid(), Guid.NewGuid(), new Vector(0, 0), new Vector(1, 0), default, new Angle(1, 4), 1, 2);
}
