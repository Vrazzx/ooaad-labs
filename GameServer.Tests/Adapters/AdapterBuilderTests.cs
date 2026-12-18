using GameServer.Adapters;
using GameServer.Interfaces;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterBuilderTests
{
    [Fact]
    public void GeneratesSourceForReadWriteAndReadOnlyProperties()
    {
        IAdapterBuilder builder = new AdapterBuilder(typeof(IMovingObject));
        builder.AddMember(typeof(IMovingObject).GetProperty(nameof(IMovingObject.Location))!);
        builder.AddMember(typeof(IMovingObject).GetProperty(nameof(IMovingObject.Velocity))!);

        Assert.Equal("""
            #nullable disable
            namespace GameServer.Adapters.Generated;

            public sealed class IMovingObjectAdapter : global::GameServer.Interfaces.IMovingObject
            {
                private readonly global::GameServer.Interfaces.IUObject _source;

                public IMovingObjectAdapter(global::GameServer.Interfaces.IUObject source) =>
                    _source = source ?? throw new global::System.ArgumentNullException(nameof(source));

                public global::GameServer.Models.Vector Location
                {
                    get => (global::GameServer.Models.Vector)_source.GetProperty(nameof(Location));
                    set => _source.SetProperty(nameof(Location), value);
                }

                public global::GameServer.Models.Vector Velocity
                {
                    get => (global::GameServer.Models.Vector)_source.GetProperty(nameof(Velocity));
                }
            }
            """, builder.Build(), ignoreLineEndingDifferences: true);
    }

    [Fact]
    public void QualifiesTypesOfGenericAndArrayProperties()
    {
        IAdapterBuilder builder = new AdapterBuilder(typeof(IValues<string>));
        builder.AddMember(typeof(IValues<string>).GetProperty(nameof(IValues<string>.Values))!);

        var source = builder.Build();

        Assert.Contains("global::GameServer.Tests.Adapters.AdapterBuilderTests.IValues<global::System.String>", source);
        Assert.Contains("global::System.Collections.Generic.IReadOnlyList<global::System.String[]> Values", source);
    }

    [Fact]
    public void RejectsMembersFromAnUnrelatedContract()
    {
        IAdapterBuilder builder = new AdapterBuilder(typeof(IMovingObject));

        Assert.Throws<ArgumentException>(() =>
            builder.AddMember(typeof(IRotatingObject).GetProperty(nameof(IRotatingObject.Angle))!));
    }

    public interface IValues<T>
    {
        IReadOnlyList<T[]> Values { get; }
    }
}
