using GameServer.Adapters;
using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterObjectMethodsTests
{
    [Fact]
    public void ToStringShowsTheRequestedContractEvenWithInheritedProperties()
    {
        var source = new GameObject();
        var adapter = new AdapterFactoryFactory().GetFactory(typeof(IInherited))(source);

        Assert.Equal($"Adapter<{typeof(IInherited).FullName}>", adapter.ToString());
    }

    [Fact]
    public void EqualityAndHashCodeFollowProxyIdentityAcrossPropertyChanges()
    {
        var source = new GameObject();
        var factory = new AdapterFactoryFactory().GetFactory(typeof(IMovingObject));
        var adapter = (IMovingObject)factory(source);
        var another = (IMovingObject)factory(source);
        var set = new HashSet<IMovingObject> { adapter, another };
        var hash = adapter.GetHashCode();

        adapter.Location = new Vector(2, 4);

        Assert.True(adapter.Equals(adapter));
        Assert.False(adapter.Equals(another));
        Assert.False(adapter.Equals(source));
        Assert.False(adapter.Equals(null));
        Assert.Equal(hash, adapter.GetHashCode());
        Assert.Equal(2, set.Count);
        Assert.Contains(adapter, set);
        Assert.Contains(another, set);
    }

    public interface IParent { int Value { get; } }
    public interface IInherited : IParent;
}
