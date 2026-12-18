using GameServer.Commands;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class UObjectAdapterTests
{
    [Fact]
    public void MoveReadsAndWritesTheUnderlyingGameObject()
    {
        using var provider = new ServiceCollection()
            .AddUObjectAdapter<IMovingObject>()
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<UObjectAdapterFactory<IMovingObject>>();
        IUObject ship = new GameObject();
        ship.SetProperty(nameof(IMovingObject.Location), new Vector(2, 3));
        ship.SetProperty(nameof(IMovingObject.Velocity), new Vector(1, -2));

        new MoveCommand(factory(ship)).Execute();

        Assert.Equal(new Vector(3, 1), ship.GetProperty(nameof(IMovingObject.Location)));
    }

    [Fact]
    public void RotateReadsAndWritesTheUnderlyingGameObject()
    {
        using var provider = new ServiceCollection()
            .AddUObjectAdapter<IRotatingObject>()
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<UObjectAdapterFactory<IRotatingObject>>();
        IUObject ship = new GameObject();
        ship.SetProperty(nameof(IRotatingObject.Angle), new Angle(1, 4));
        ship.SetProperty(nameof(IRotatingObject.AngularVelocity), new Angle(1, 4));

        new RotateCommand(factory(ship)).Execute();

        Assert.Equal(new Angle(1, 2), ship.GetProperty(nameof(IRotatingObject.Angle)));
    }

    [Fact]
    public void FactoryRejectsANullObject()
    {
        using var provider = new ServiceCollection()
            .AddUObjectAdapter<IMovingObject>()
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<UObjectAdapterFactory<IMovingObject>>();

        Assert.Throws<ArgumentNullException>(() => factory(null!));
    }
}
