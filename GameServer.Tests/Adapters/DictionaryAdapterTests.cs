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
}
