using GameServer.Commands;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterPropertyStrategyTests
{
    [Fact]
    public void ConfiguresVelocityAsAnExplicitStrategy()
    {
        using var provider = new ServiceCollection()
            .AddGeneratedGameCommands(typeof(MoveCommand).Assembly)
            .AddAdapterPropertyGetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity), ReadVelocity)
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var properties = new Dictionary<string, object>
        {
            ["Location"] = new Vector(1, 2),
            ["Speed"] = 3
        };

        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.Move")(properties).Execute();

        Assert.Equal(new Vector(4, 2), properties["Location"]);
    }

    [Fact]
    public void DiscoversAnAdditionalCommandAndUsesStrategiesOnInheritedProperties()
    {
        using var provider = new ServiceCollection()
            .AddGeneratedGameCommands(typeof(RechargeCommand).Assembly)
            .AddAdapterPropertyGetter<IRechargeable, int>(nameof(IRechargeable.Charge), (_, values) => (int)values["Level"])
            .AddAdapterPropertySetter<IRechargeable, int>(nameof(IRechargeable.Charge), (_, values, charge) => values["Level"] = charge)
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var properties = new Dictionary<string, object> { ["Level"] = 10, ["Rate"] = 3 };

        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Commands.Recharge")(properties).Execute();

        Assert.Equal(13, properties["Level"]);
    }

    [Fact]
    public void RejectsAStrategyWithTheWrongTypeOrAccessor()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentException>(() =>
            services.AddAdapterPropertyGetter<IMovingObject, int>(nameof(IMovingObject.Velocity), (_, _) => 1));
        Assert.Throws<ArgumentException>(() =>
            services.AddAdapterPropertySetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity), (_, _, _) => { }));
    }

    private static Vector ReadVelocity(IServiceProvider services, IDictionary<string, object> properties) =>
        new((int)properties["Speed"], 0);

    [Fact]
    public void RejectsConflictingInheritedTypesBeforeRegisteringAnyStrategy()
    {
        var services = new ServiceCollection();
        var error = Assert.Throws<ArgumentException>(() =>
            services.AddAdapterPropertyGetter<IConflict, int>("Value", (_, _) => 1));
        Assert.Contains(nameof(IConflict), error.Message);
        Assert.Contains("Value", error.Message);
        Assert.Contains("System.Int32", error.Message);
        Assert.Contains("System.String", error.Message);
        Assert.Throws<ArgumentException>(() =>
            services.AddAdapterPropertyGetter<IReversed, string>("Value", (_, _) => "other"));
        Assert.Throws<ArgumentException>(() =>
            services.AddAdapterPropertySetter<IMixed, int>("Value", (_, _, _) => { }));
        Assert.Throws<ArgumentException>(() =>
            services.AddAdapterPropertyGetter<IMixed, string>("Value", (_, _) => "other"));
        Assert.Empty(services);
    }

    [Fact]
    public void CompatibleInheritedAccessorsShareOneProperty()
    {
        using var provider = new ServiceCollection()
            .AddAdapterPropertyGetter<ICombined, int>("Value", (_, data) => (int)data["Stored"])
            .AddAdapterPropertySetter<ICombined, int>("Value", (_, data, value) => data["Stored"] = value)
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var data = new Dictionary<string, object>();
        var adapter = GameServer.Adapters.DictionaryAdapterProxy.Create<ICombined>(data, scope.ServiceProvider);

        ((IWriteInt)adapter).Value = 42;

        Assert.Equal(42, ((IReadInt)adapter).Value);
        Assert.Equal(42, data["Stored"]);
    }

    public interface IReadInt { int Value { get; } }
    public interface IWriteInt { int Value { set; } }
    public interface IReadString { string Value { get; } }
    public interface IConflict : IReadInt, IReadString;
    public interface IReversed : IReadString, IReadInt;
    public interface IMixed : IWriteInt, IReadString;
    public interface ICombined : IReadInt, IWriteInt;
}
