using GameServer.Adapters;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Adapters;

public sealed class ValidatedAdapterFactoryFactoryTests
{
    private static ValidatedAdapterFactoryFactory Factory() => new(new AdapterFactoryFactory());

    [Fact]
    public void AcceptsInheritedPropertyContracts()
    {
        var factory = Factory().GetFactory(typeof(IInherited));
        var source = new GameObject();
        source.SetProperty(nameof(IInherited.Value), 4);

        Assert.Equal(4, ((IInherited)factory(source)).Value);
    }

    [Theory]
    [InlineData(typeof(string))]
    [InlineData(typeof(IGeneric<>))]
    public void RejectsInvalidInterfaceTypes(Type contract) =>
        Assert.Throws<ArgumentException>(() => Factory().GetFactory(contract));

    [Theory]
    [InlineData(typeof(IWithMethod))]
    [InlineData(typeof(IWithIndexer))]
    [InlineData(typeof(IWithEvent))]
    public void RejectsUnsupportedMembersBeforeCreatingAnAdapter(Type contract) =>
        Assert.Throws<NotSupportedException>(() => Factory().GetFactory(contract));

    public interface IProperty { int Value { get; } }
    public interface IInherited : IProperty;
    public interface IGeneric<T> { T Value { get; } }
    public interface IWithMethod { void Run(); }
    public interface IWithIndexer { int this[int index] { get; } }
    public interface IWithEvent { event Action Changed; }
}
