using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RegisterMoveTests
{
    [Fact]
    public void ResolvesAMoveForTheDictionaryThroughTheScopedAdapter()
    {
        var gameObject = new Dictionary<string, object>();
        var target = new MovingObject();
        var services = new ServiceCollection();
        services.AddKeyedScoped<ObjectAdapterFactory<IMovingObject>>("Adapters.IMovingObject", (_, _) => received =>
        {
            Assert.Same(gameObject, received);
            return target;
        });
        new RegisterIoCDependencyMoveCommand(services).Execute();
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();

        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.Move")(gameObject).Execute();

        Assert.Equal(new Vector(8, 6), target.Location);
    }

    private sealed class MovingObject : IMovingObject
    {
        public Vector Location { get; set; } = new(12, 5);
        public Vector Velocity { get; } = new(-4, 1);
    }
}
