using GameServer.Adapters;
using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterFactoryFactoryTests
{
    [Fact]
    public void CreatesDistinctAdaptersForSourcesUsingTheSameFactory()
    {
        var factory = new AdapterFactoryFactory().GetFactory(typeof(IMovingObject));
        var first = new GameObject();
        var second = new GameObject();

        var a = Assert.IsAssignableFrom<IMovingObject>(factory(first));
        var b = Assert.IsAssignableFrom<IMovingObject>(factory(second));
        a.Location = new Vector(1, 2);
        b.Location = new Vector(3, 4);

        Assert.NotSame(a, b);
        Assert.Equal(new Vector(1, 2), first.GetProperty(nameof(IMovingObject.Location)));
        Assert.Equal(new Vector(3, 4), b.Location);
    }

    [Fact]
    public void RejectsInvalidContractsAndSources()
    {
        var factories = new AdapterFactoryFactory();

        Assert.Throws<ArgumentNullException>(() => factories.GetFactory(null!));
        Assert.Throws<ArgumentException>(() => factories.GetFactory(typeof(GameObject)));
        var factory = factories.GetFactory(typeof(IMovingObject));
        Assert.Throws<ArgumentNullException>(() => factory(null!));
        Assert.Throws<ArgumentException>(() => factory(new object()));
    }
}
