using GameServer.Adapters;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class PropertyResolvingAdapterTests
{
    [Fact]
    public void ExplicitRulesOverrideTheSourceForReadsAndWrites()
    {
        using var provider = new ServiceCollection()
            .AddObjectAdapterPropertyGetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity),
                (_, source) => (Vector)((IUObject)source).GetProperty("Heading"))
            .AddObjectAdapterPropertySetter<IMovingObject, Vector>(nameof(IMovingObject.Location),
                (_, source, value) => ((IUObject)source).SetProperty("Destination", value))
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var factory = new PropertyResolvingAdapterFactoryFactory(new AdapterFactoryFactory(), scope.ServiceProvider);
        var source = new GameObject();
        source.SetProperty("Heading", new Vector(2, 3));
        source.SetProperty(nameof(IMovingObject.Location), new Vector(0, 0));
        var adapter = (IMovingObject)factory.GetFactory(typeof(IMovingObject))(source);

        adapter.Location = adapter.Velocity;

        Assert.Equal(new Vector(2, 3), source.GetProperty("Destination"));
        Assert.Equal(new Vector(0, 0), adapter.Location);
    }

    [Fact]
    public void HonorsExistingDictionaryRulesAndUsesDictionaryFallback()
    {
        using var provider = new ServiceCollection()
            .AddAdapterPropertyGetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity),
                (_, source) => (Vector)source["Heading"])
            .AddAdapterPropertySetter<IMovingObject, Vector>(nameof(IMovingObject.Location),
                (_, source, value) => source["Destination"] = value)
            .BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var factory = new PropertyResolvingAdapterFactoryFactory(new AdapterFactoryFactory(), scope.ServiceProvider);
        var source = new Dictionary<string, object>
        {
            ["Heading"] = new Vector(1, 2),
            [nameof(IMovingObject.Location)] = new Vector(0, 0)
        };
        var adapter = (IMovingObject)factory.GetFactory(typeof(IMovingObject))(source);

        adapter.Location = adapter.Velocity;

        Assert.Equal(new Vector(1, 2), source["Destination"]);
        Assert.Equal(new Vector(0, 0), adapter.Location);
    }

    [Fact]
    public void FallsBackToAnOrdinaryObjectsProperties()
    {
        using var provider = new ServiceCollection().BuildServiceProvider();
        var factory = new PropertyResolvingAdapterFactoryFactory(new AdapterFactoryFactory(), provider);
        var source = new MovingData();
        var adapter = (IMovingObject)factory.GetFactory(typeof(IMovingObject))(source);

        adapter.Location = adapter.Velocity;

        Assert.Equal(new Vector(2, 4), source.Location);
    }

    [Fact]
    public void ARegisteredGetterReturningNullDoesNotUseTheDictionaryRule()
    {
        var key = (typeof(IMovingObject), nameof(IMovingObject.Velocity));
        var calls = new List<string>();
        using var provider = new ServiceCollection()
            .AddKeyedSingleton<Func<object, object?>>(key, _ =>
            {
                calls.Add("object rule");
                return null;
            })
            .AddKeyedSingleton<AdapterPropertyGetter>(key, _ =>
            {
                calls.Add("dictionary rule");
                return new Vector(2, 3);
            })
            .BuildServiceProvider();
        var factory = new PropertyResolvingAdapterFactoryFactory(new AdapterFactoryFactory(), provider);
        var source = new DualSource { [key.Item2] = new Vector(1, 2) };
        var adapter = (IMovingObject)factory.GetFactory(typeof(IMovingObject))(source);

        Assert.Null(adapter.Velocity);
        Assert.Equal(["object rule"], calls);
    }

    [Fact]
    public void DictionaryRulesTakePriorityOverUObjectFallback()
    {
        using var provider = new ServiceCollection()
            .AddAdapterPropertyGetter<IMovingObject, Vector>(nameof(IMovingObject.Velocity),
                (_, source) => (Vector)source["Heading"])
            .BuildServiceProvider();
        var factory = new PropertyResolvingAdapterFactoryFactory(new AdapterFactoryFactory(), provider);
        var source = new DualSource { ["Heading"] = new Vector(1, 2) };
        source.SetProperty(nameof(IMovingObject.Velocity), new Vector(3, 4));
        source.SetProperty(nameof(IMovingObject.Location), new Vector(5, 6));
        var adapter = (IMovingObject)factory.GetFactory(typeof(IMovingObject))(source);

        Assert.Equal(new Vector(1, 2), adapter.Velocity);
        Assert.Equal(new Vector(5, 6), adapter.Location);
        adapter.Location = new Vector(7, 8);
        Assert.Equal(new Vector(7, 8), source.GetProperty(nameof(IMovingObject.Location)));
        Assert.False(source.ContainsKey(nameof(IMovingObject.Location)));
    }

    private sealed class DualSource : Dictionary<string, object>, IUObject
    {
        private readonly GameObject _gameObject = new();

        public object GetProperty(string key) => _gameObject.GetProperty(key);
        public void SetProperty(string key, object value) => _gameObject.SetProperty(key, value);
    }

    private sealed class MovingData
    {
        public Vector Location { get; set; } = new(0, 0);
        public Vector Velocity { get; } = new(2, 4);
    }
}
