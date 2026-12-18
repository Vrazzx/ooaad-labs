using GameServer.Actors;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class StopOperationsTests
{
    [Fact]
    public void StopRemovesOnlyTheRequestedOperationAndAllowsRestart()
    {
        var ship = new NavigationFixture();
        using var provider = ship.Services().BuildServiceProvider(validateScopes: true);
        using var game = provider.CreateScope();
        var services = game.ServiceProvider;
        var start = services.GetRequiredKeyedService<GameCommandFactory>("Actions.Start");
        var stop = services.GetRequiredKeyedService<GameCommandFactory>("Actions.Stop");
        var tick = services.GetRequiredService<ActiveOperations>();
        var id = Guid.NewGuid();
        var move = NavigationFixture.Order(id, "Macro.Move");

        start(move).Execute();
        start(NavigationFixture.Order(id, "Macro.Rotate")).Execute();
        tick.Execute();

        stop(move).Execute();
        stop(move).Execute();
        tick.Execute();
        Assert.Equal((new Vector(8, 6), new Angle(3, 8)), (ship.Location, ship.Angle));

        start(move).Execute();
        tick.Execute();
        Assert.Equal((new Vector(4, 7), new Angle(4, 8)), (ship.Location, ship.Angle));
    }
}
