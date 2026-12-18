using GameServer.Actors;
using GameServer.DependencyInjection;
using GameServer.Models;
using GameServer.Models.Collisions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class CollisionSessionTests
{
    [Fact]
    public async Task TickFindsShipsCrossingBetweenFramesAmongHundredsOfObjects()
    {
        using var services = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        await using var game = await services.GetRequiredService<GameSessionFactory>().CreateAsync();
        var token = TestContext.Current.CancellationToken;
        var left = ShipAt(0, 0, 2);
        var right = ShipAt(2, 0, -2);
        await game.AddShipAsync(left, token);
        await game.AddShipAsync(right, token);
        for (var index = 1; index <= 300; index++)
        {
            await game.AddShipAsync(ShipAt(10 * index, 10), token);
        }

        await game.StartAsync(left.OwnerId, left.Id, "Move", token);
        await game.StartAsync(right.OwnerId, right.Id, "Move", token);
        var snapshot = await game.TickAsync(token);
        var collision = Assert.Single(snapshot.Collisions);

        Assert.Equal(left.Id, collision.First);
        Assert.Equal(right.Id, collision.Second);
        Assert.Equal(new Vector(2, 0), snapshot.Ships.Single(ship => ship.Id == left.Id).Location);
        Assert.Equal(new Vector(0, 0), snapshot.Ships.Single(ship => ship.Id == right.Id).Location);
    }

    [Fact]
    public async Task TorpedoCanHitOtherShipsDuringItsFirstTick()
    {
        var table = CollisionTableBuilder.Build([[new GridCell(0, 0)]], 3);
        using var file = new MemoryStream();
        table.Save(file);
        file.Position = 0;
        using var services = new ServiceCollection().AddSingleton(CollisionTable.Load(file))
            .AddGameServer().BuildServiceProvider(validateScopes: true);
        var factory = services.GetRequiredService<GameSessionFactory>();
        await using var game = await factory.CreateAsync();
        await using var otherGame = await factory.CreateAsync();
        var token = TestContext.Current.CancellationToken;
        var source = ShipAt(0, 0);
        var target = ShipAt(1, 0) with { AngularVelocity = new Angle(1, 4) };
        await game.AddArmedShipAsync(source, new TorpedoLoadout(ammunition: 1, torpedoSpeed: 2), token);
        await game.AddShipAsync(target, token);
        await otherGame.AddShipAsync(target, token);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => game.AddArmedShipAsync(
            ShipAt(10, 10), new TorpedoLoadout(ammunition: 1, torpedoSpeed: 4), token));
        await game.StartAsync(target.OwnerId, target.Id, "Rotate", token);
        await game.FireAsync(source.OwnerId, source.Id, token);
        var torpedo = Assert.Single((await game.ReadAsync(token)).Torpedoes);

        var snapshot = await game.TickAsync(token);
        var hit = Assert.Single(snapshot.Collisions);
        Assert.Equal(torpedo.Id, hit.First);
        Assert.Equal(target.Id, hit.Second);
        Assert.Empty(snapshot.Torpedoes);
        Assert.True(snapshot.Ships.Single(ship => ship.Id == target.Id).IsDisabled);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => game.FireAsync(source.OwnerId, target.Id, token));
        var disabled = await Assert.ThrowsAsync<InvalidOperationException>(
            () => game.FireAsync(target.OwnerId, target.Id, token));
        Assert.Equal("The ship is disabled.", disabled.Message);

        await otherGame.StartAsync(target.OwnerId, target.Id, "Rotate", token);
        var otherSnapshot = Assert.Single((await otherGame.TickAsync(token)).Ships);
        Assert.False(otherSnapshot.IsDisabled);
        Assert.Equal(new Angle(1, 4), otherSnapshot.Angle);

        var next = await game.TickAsync(token);
        Assert.Equal(new Angle(1, 4), next.Ships.Single(ship => ship.Id == target.Id).Angle);
    }

    [Fact]
    public async Task OneTorpedoCanHitMultipleTargetsInTheSameTick()
    {
        var table = CollisionTableBuilder.Build([[new GridCell(0, 0)]], 2);
        using var services = new ServiceCollection().AddSingleton(table)
            .AddGameServer().BuildServiceProvider(validateScopes: true);
        await using var game = await services.GetRequiredService<GameSessionFactory>().CreateAsync();
        var token = TestContext.Current.CancellationToken;
        var source = ShipAt(0, 0);
        var firstTarget = ShipAt(1, 0);
        var secondTarget = ShipAt(2, 0);
        var adjacent = ShipAt(1, 1);
        await game.AddArmedShipAsync(source, new TorpedoLoadout(ammunition: 1, torpedoSpeed: 2), token);
        await game.AddShipAsync(firstTarget, token);
        await game.AddShipAsync(secondTarget, token);
        await game.AddShipAsync(adjacent, token);
        await game.FireAsync(source.OwnerId, source.Id, token);
        var torpedo = Assert.Single((await game.ReadAsync(token)).Torpedoes);

        var snapshot = await game.TickAsync(token);

        Assert.Equal([
            new CollisionEvent(torpedo.Id, firstTarget.Id),
            new CollisionEvent(torpedo.Id, secondTarget.Id)
        ], snapshot.Collisions);
        Assert.Equal([firstTarget.Id, secondTarget.Id], snapshot.Ships
            .Where(ship => ship.IsDisabled).Select(ship => ship.Id));
        Assert.Empty(snapshot.Torpedoes);
    }

    private static ShipDefinition ShipAt(int x, int y, int dx = 0) =>
        new(Guid.NewGuid(), Guid.NewGuid(), new Vector(x, y), new Vector(dx, 0), default, default);
}
