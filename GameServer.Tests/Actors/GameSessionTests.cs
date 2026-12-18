using GameServer.Actors;
using GameServer.DependencyInjection;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class GameSessionTests
{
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
        await Assert.ThrowsAsync<ArgumentException>(() => game.AddShipAsync(ship with { Velocity = new Vector(1) }, token));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => otherGame.StartAsync(ship.OwnerId, ship.Id, "Move", token));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => game.StartAsync(Guid.NewGuid(), ship.Id, "Move", token));
        await game.StartAsync(ship.OwnerId, ship.Id, "Move", token);
        Assert.Equal(new Vector(1, 0), Assert.Single((await game.TickAsync(token)).Ships).Location);

        await game.StopAsync(ship.OwnerId, ship.Id, "Move", token);
        Assert.Equal(new Vector(1, 0), Assert.Single((await game.TickAsync(token)).Ships).Location);
        Assert.Empty((await otherGame.ReadAsync(token)).Ships);
    }

    [Fact]
    public async Task InvalidCoordinatesDoNotRegisterTheShip()
    {
        using var services = new ServiceCollection().AddGameServer()
            .BuildServiceProvider(validateScopes: true);
        await using var game = await services.GetRequiredService<GameSessionFactory>().CreateAsync();
        var ship = CreateShip();
        var token = TestContext.Current.CancellationToken;

        await Assert.ThrowsAsync<ArgumentException>("definition",
            () => game.AddShipAsync(ship with { Location = new Vector(1) }, token));
        await Assert.ThrowsAsync<ArgumentException>("definition",
            () => game.AddShipAsync(ship with { Velocity = new Vector(1, 2, 3) }, token));
        Assert.Empty((await game.ReadAsync(token)).Ships);

        await game.AddShipAsync(ship, token);
        Assert.Equal(ship.Id, Assert.Single((await game.ReadAsync(token)).Ships).Id);
    }

    private static ShipDefinition CreateShip() =>
        new(Guid.NewGuid(), Guid.NewGuid(), new Vector(0, 0), new Vector(1, 0), default, new Angle(1, 4));
}
