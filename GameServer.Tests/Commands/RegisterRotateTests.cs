using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RegisterRotateTests
{
    [Fact]
    public void ResolvesARotationThroughTheScopedAdapter()
    {
        var gameObject = new Dictionary<string, object>();
        var target = new RotatingObject();
        var services = new ServiceCollection();
        services.AddKeyedScoped<ObjectAdapterFactory<IRotatingObject>>("Adapters.IRotatingObject", (_, _) => received =>
        {
            Assert.Same(gameObject, received);
            return target;
        });
        new RegisterIoCDependencyRotateCommand(services).Execute();
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();

        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.Rotate")(gameObject).Execute();

        Assert.Equal(new Angle(1, 4), target.Angle);
    }

    private sealed class RotatingObject : IRotatingObject
    {
        public Angle Angle { get; set; } = new(1, 8);
        public Angle AngularVelocity { get; } = new(1, 8);
    }
}
