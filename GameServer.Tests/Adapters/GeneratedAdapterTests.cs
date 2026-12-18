using GameServer.Commands;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class GeneratedAdapterTests
{
    [Fact]
    public void DiscoversMoveAndRotateAndAdaptsDictionaryProperties()
    {
        using var provider = new ServiceCollection()
            .AddGeneratedGameCommands(typeof(MoveCommand).Assembly)
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;
        var properties = new Dictionary<string, object>
        {
            ["Location"] = new Vector(12, 5),
            ["Velocity"] = new Vector(-4, 1),
            ["Angle"] = new Angle(1, 8),
            ["AngularVelocity"] = new Angle(1, 8)
        };

        services.GetRequiredKeyedService<GameCommandFactory>("Commands.Move")(properties).Execute();
        services.GetRequiredKeyedService<GameCommandFactory>("Commands.GameServer_Commands_RotateCommand")(properties).Execute();
        var adapter = services.GetRequiredKeyedService<ObjectAdapterFactory<IMovingObject>>(
            "Adapters.GameServer_Interfaces_IMovingObjectAdapter")(properties);

        Assert.Equal(new Vector(8, 6), adapter.Location);
        Assert.Equal(new Angle(2, 8), properties["Angle"]);
    }

}
