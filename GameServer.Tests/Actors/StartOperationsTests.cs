using GameServer.Actors;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Actors;

public sealed class StartOperationsTests
{
    [Fact]
    public void StartSchedulesMovementAndRotationInTheCurrentGame()
    {
        var ship = new NavigationFixture();
        using var provider = ship.Services().BuildServiceProvider(validateScopes: true);
        using var game = provider.CreateScope();
        using var otherGame = provider.CreateScope();
        var services = game.ServiceProvider;
        var start = services.GetRequiredKeyedService<GameCommandFactory>("Actions.Start");
        var tick = services.GetRequiredService<ActiveOperations>();
        var id = Guid.NewGuid();

        start(NavigationFixture.Order(id, "Macro.Move")).Execute();
        start(NavigationFixture.Order(id, "Macro.Rotate")).Execute();
        start(NavigationFixture.Order(id, "Macro.Move")).Execute();
        otherGame.ServiceProvider.GetRequiredService<ActiveOperations>().Execute();
        Assert.Equal((new Vector(12, 5), new Angle(1, 8)), (ship.Location, ship.Angle));

        tick.Execute();
        Assert.Equal((new Vector(8, 6), new Angle(2, 8)), (ship.Location, ship.Angle));
        tick.Execute();
        Assert.Equal((new Vector(4, 7), new Angle(3, 8)), (ship.Location, ship.Angle));
    }
}
