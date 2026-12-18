using GameServer.Actors;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterIntegrationTests
{
    [Fact]
    public void DiscoversANewCommandAndUsesRulesFromItsOwnScope()
    {
        var assembly = typeof(RechargeEnergyCommand).Assembly;
        using var provider = new ServiceCollection()
            .AddGeneratedGameCommands(assembly)
            .AddDiscoveredGameAdapters(assembly)
            .AddScoped<RechargeSettings>()
            .AddObjectAdapterPropertyGetter<IEnergyStore, int>(nameof(IEnergyStore.RechargeRate),
                (scope, _) => scope.GetRequiredService<RechargeSettings>().Rate)
            .BuildServiceProvider(validateScopes: true);
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        first.ServiceProvider.GetRequiredService<RechargeSettings>().Rate = 2;
        second.ServiceProvider.GetRequiredService<RechargeSettings>().Rate = 7;

        var firstFactory = first.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.RechargeEnergy");
        var secondFactory = second.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.RechargeEnergy");
        var firstSource = new Dictionary<string, object> { [nameof(IEnergyStore.Energy)] = 10 };
        var secondSource = new Dictionary<string, object> { [nameof(IEnergyStore.Energy)] = 10 };

        firstFactory(firstSource).Execute();
        secondFactory(secondSource).Execute();
        firstFactory(firstSource).Execute();

        Assert.Equal(14, firstSource[nameof(IEnergyStore.Energy)]);
        Assert.Equal(17, secondSource[nameof(IEnergyStore.Energy)]);
    }

    [Fact]
    public async Task GameSessionUsesGeneratedNavigationAdapters()
    {
        using var provider = new ServiceCollection()
            .AddGameServer()
            .AddDiscoveredGameAdapters()
            .AddObjectAdapterPropertyGetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity), (_, _) => new Vector(2, 3))
            .BuildServiceProvider(validateScopes: true);
        await using var game = await provider.GetRequiredService<GameSessionFactory>().CreateAsync();
        var token = TestContext.Current.CancellationToken;
        var ship = new ShipDefinition(Guid.NewGuid(), Guid.NewGuid(), new Vector(0, 0), new Vector(0, 0),
            default, new Angle(1, 4));

        await game.AddShipAsync(ship, token);
        await game.StartAsync(ship.OwnerId, ship.Id, "Move", token);
        await game.StartAsync(ship.OwnerId, ship.Id, "Rotate", token);
        var snapshot = await game.TickAsync(token);
        var moved = Assert.Single(snapshot.Ships);

        Assert.Equal(new Vector(2, 3), moved.Location);
        Assert.Equal(new Angle(1, 4), moved.Angle);
    }
}
