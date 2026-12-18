using GameServer.Adapters;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterContractDiscoveryTests
{
    [Fact]
    public void FindsMarkedClosedContractsWithoutLookingForCommands()
    {
        var assembly = typeof(AdapterContractDiscoveryTests).Assembly;

        var contracts = AdapterContractDiscovery.Discover(assembly, assembly);

        Assert.Single(contracts, type => type == typeof(ITracked));
        Assert.DoesNotContain(typeof(IUnmarked), contracts);
        Assert.DoesNotContain(typeof(IOpen<>), contracts);
    }

    [AdapterContract]
    public interface ITracked { int Value { get; } }

    public interface IUnmarked : ITracked;

    [AdapterContract]
    public interface IOpen<T> { T Value { get; } }
}
