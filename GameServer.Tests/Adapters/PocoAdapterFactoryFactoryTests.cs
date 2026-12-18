using GameServer.Adapters;
using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class PocoAdapterFactoryFactoryTests
{
    [Fact]
    public void MoveCommandUpdatesAnOrdinaryObjectsLocation()
    {
        var factory = new PocoAdapterFactoryFactory(new AdapterFactoryFactory()).GetFactory(typeof(IMovingObject));
        var ship = new MovingData { Location = new Vector(1, 2), Velocity = new Vector(2, 1) };

        new MoveCommand((IMovingObject)factory(ship)).Execute();

        Assert.Equal(new Vector(3, 3), ship.Location);
    }

    [Fact]
    public void ReportsMissingOrReadOnlyProperties()
    {
        var factory = new PocoAdapterFactoryFactory(new AdapterFactoryFactory()).GetFactory(typeof(IMovingObject));
        var proxy = (IMovingObject)factory(new { Location = new Vector(1, 2) });

        Assert.Throws<InvalidOperationException>(() => { _ = proxy.Velocity; });
        Assert.Throws<InvalidOperationException>(() => proxy.Location = new Vector(2, 3));
    }

    [Fact]
    public void PassesThroughIUObjectSources()
    {
        var factory = new PocoAdapterFactoryFactory(new AdapterFactoryFactory()).GetFactory(typeof(IMovingObject));
        var source = new GameObject();

        ((IMovingObject)factory(source)).Location = new Vector(1, 2);

        Assert.Equal(new Vector(1, 2), source.GetProperty(nameof(IMovingObject.Location)));
        Assert.Throws<ArgumentNullException>(() => factory(null!));
    }

    private sealed class MovingData
    {
        public Vector Location { get; set; } = null!;
        public Vector Velocity { get; init; } = null!;
    }
}
