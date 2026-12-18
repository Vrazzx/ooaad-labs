using GameServer.Adapters;
using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class CachedAdapterFactoryFactoryTests
{
    [Fact]
    public void ReusesOneFactoryUnderConcurrentAccess()
    {
        var inner = new CountingFactory();
        var cache = new CachedAdapterFactoryFactory(inner);
        var factories = new Func<object, object>[32];
        Parallel.For(0, factories.Length, new ParallelOptions
        {
            CancellationToken = TestContext.Current.CancellationToken
        }, i => factories[i] = cache.GetFactory(typeof(IMovingObject)));

        Assert.All(factories, factory => Assert.Same(factories[0], factory));
        Assert.Equal(1, inner.Calls);
        Assert.NotSame(factories[0](new GameObject()), factories[0](new GameObject()));
        Assert.NotSame(factories[0], cache.GetFactory(typeof(IRotatingObject)));
    }

    [Fact]
    public void RetriesAfterTheInnerFactoryFails()
    {
        Func<object, object> factory = source => source;
        var attempts = new Queue<Func<Func<object, object>>>([
            () => throw new InvalidOperationException("Factory temporarily unavailable."),
            () => factory
        ]);
        var cache = new CachedAdapterFactoryFactory(new StubFactory(() => attempts.Dequeue()()));

        Assert.Throws<InvalidOperationException>(() => cache.GetFactory(typeof(IMovingObject)));
        Assert.Same(factory, cache.GetFactory(typeof(IMovingObject)));
        Assert.Same(factory, cache.GetFactory(typeof(IMovingObject)));
        Assert.Empty(attempts);
    }

    private sealed class StubFactory(Func<Func<object, object>> create) : IAdapterFactoryFactory
    {
        public Func<object, object> GetFactory(Type interfaceType) => create();
    }

    private sealed class CountingFactory : IAdapterFactoryFactory
    {
        private int _calls;
        public int Calls => _calls;

        public Func<object, object> GetFactory(Type interfaceType)
        {
            Interlocked.Increment(ref _calls);
            return new AdapterFactoryFactory().GetFactory(interfaceType);
        }
    }
}
