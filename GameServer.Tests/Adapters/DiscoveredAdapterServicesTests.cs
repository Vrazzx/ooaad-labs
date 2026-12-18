using GameServer.Adapters;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class DiscoveredAdapterServicesTests
{
    [Fact]
    public void RegistersMarkedContractsWithBothAdapterKeys()
    {
        using var provider = new ServiceCollection().AddDiscoveredGameAdapters(typeof(ICharge).Assembly)
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;
        var source = new Dictionary<string, object> { [nameof(ICharge.Charge)] = 9 };
        var shortFactory = services.GetRequiredKeyedService<ObjectAdapterFactory<ICharge>>("Adapters.ICharge");
        var fullFactory = services.GetRequiredKeyedService<ObjectAdapterFactory<ICharge>>(
            $"Adapters.{typeof(ICharge).FullName!.Replace('.', '_')}Adapter");

        Assert.Same(shortFactory, fullFactory);
        Assert.Equal(9, fullFactory(source).Charge);
    }

    [Fact]
    public void ExistingNavigationCommandsUseTheRegisteredPropertyRules()
    {
        using var provider = new ServiceCollection().AddGameServer().AddDiscoveredGameAdapters()
            .AddObjectAdapterPropertyGetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity), (_, _) => new Vector(2, 3))
            .AddObjectAdapterPropertyGetter<IRotatingObject, Angle>(nameof(IRotatingObject.AngularVelocity), (_, _) => new Angle(1, 4))
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;
        var source = new Dictionary<string, object>
        {
            [nameof(IMovingObject.Location)] = new Vector(0, 0),
            [nameof(IRotatingObject.Angle)] = new Angle(0, 4)
        };

        services.GetRequiredKeyedService<GameCommandFactory>("Commands.Move")(source).Execute();
        services.GetRequiredKeyedService<GameCommandFactory>("Commands.Rotate")(source).Execute();

        Assert.Equal(new Vector(2, 3), source[nameof(IMovingObject.Location)]);
        Assert.Equal(new Angle(1, 4), source[nameof(IRotatingObject.Angle)]);
    }

    [AdapterContract]
    public interface ICharge { int Charge { get; } }
}
