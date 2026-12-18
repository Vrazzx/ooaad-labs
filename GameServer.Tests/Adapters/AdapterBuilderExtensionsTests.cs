using GameServer.Adapters;
using GameServer.Interfaces;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class AdapterBuilderExtensionsTests
{
    [Fact]
    public void CollectsInheritedPropertiesAndDeduplicatesRedeclarations()
    {
        IAdapterBuilder builder = new AdapterBuilder(typeof(IDiamond));
        builder.AddInterfaceProperties(typeof(IDiamond));

        var source = builder.Build();

        Assert.Equal(1, source.Split("public global::System.Int32 Level").Length - 1);
        Assert.Contains("public global::System.Int32 Rate", source);
        Assert.Contains("_source.SetProperty(nameof(Level), value);", source);
        Assert.True(source.IndexOf("Int32 Level", StringComparison.Ordinal) <
                    source.IndexOf("Int32 Rate", StringComparison.Ordinal));
    }

    [Fact]
    public void RetainsAccessorsDeclaredOnDifferentBaseInterfaces()
    {
        IAdapterBuilder builder = new AdapterBuilder(typeof(ICombined));
        builder.AddInterfaceProperties(typeof(ICombined));

        var source = builder.Build();

        Assert.Contains("_source.GetProperty(nameof(Count))", source);
        Assert.Contains("_source.SetProperty(nameof(Count), value);", source);
    }

    public interface ILevel
    {
        int Level { get; set; }
    }

    public interface ILeft : ILevel
    {
        new int Level { get; set; }
    }

    public interface IRight : ILevel
    {
        int Rate { get; }
    }

    public interface IDiamond : ILeft, IRight;

    public interface IReadable
    {
        int Count { get; }
    }

    public interface IWritable
    {
        int Count { set; }
    }

    public interface ICombined : IReadable, IWritable;
}
