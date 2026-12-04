using GameServer.Actors;
using GameServer.DependencyInjection;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class FireAuthorizationTests
{
    [Fact]
    public async Task OnlyTheOwnerCanFireAndTheTorpedoMovesInItsInitialDirection()
    {
        using var services = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        await using var game = await services.GetRequiredService<GameSessionFactory>().CreateAsync();
        var ship = CreateShip();
        var token = TestContext.Current.CancellationToken;

        await game.AddArmedShipAsync(ship, new TorpedoLoadout(ammunition: 1, torpedoSpeed: 2), token);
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
    public async Task AShipWithoutALauncherCannotFire()
    {
        using var services = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        await using var game = await services.GetRequiredService<GameSessionFactory>().CreateAsync();
        var ship = CreateShip();
        var token = TestContext.Current.CancellationToken;

        await game.AddShipAsync(ship, token);

        await Assert.ThrowsAsync<InvalidOperationException>(() => game.FireAsync(ship.OwnerId, ship.Id, token));
        Assert.Empty((await game.ReadAsync(token)).Torpedoes);
    }

    private static ShipDefinition CreateShip() =>
        new(Guid.NewGuid(), Guid.NewGuid(), new Vector(0, 0), new Vector(1, 0), default, new Angle(1, 4));
}
