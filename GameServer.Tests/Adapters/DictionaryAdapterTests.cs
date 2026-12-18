using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class DictionaryAdapterTests
{
    [Fact]
    public void GeneratedAdapterReadsAndWritesTheUnderlyingDictionary()
    {
        using var provider = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredKeyedService<ObjectAdapterFactory<IMovingObject>>("Adapters.IMovingObject");
        var properties = new Dictionary<string, object>
        {
            ["Location"] = new Vector(1, 2),
            ["Velocity"] = new Vector(3, 4)
        };

        var target = factory(properties);
        Assert.Equal(new Vector(3, 4), target.Velocity);

        target.Location += target.Velocity;
        Assert.Equal(new Vector(4, 6), properties["Location"]);
    }

    [Fact]
    public void RotateUpdatesOnlyTheAngleInTheSuppliedDictionary()
    {
        using var provider = new ServiceCollection().AddGameServer().BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var rotate = scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.Rotate");
        var marker = new object();
        var properties = new Dictionary<string, object>
        {
            ["Angle"] = new Angle(1, 8),
            ["AngularVelocity"] = new Angle(1, 4),
            ["Marker"] = marker
        };

        rotate(properties).Execute();

        Assert.Equal(new Angle(3, 8), properties["Angle"]);
        Assert.Equal(new Angle(1, 4), properties["AngularVelocity"]);
        Assert.Same(marker, properties["Marker"]);
        Assert.Equal(["Angle", "AngularVelocity", "Marker"], properties.Keys.Order(StringComparer.Ordinal));
    }
}
