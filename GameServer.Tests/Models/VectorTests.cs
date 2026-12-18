using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Models;

public sealed class VectorTests
{
    [Fact]
    public void AddsThreeDimensionalVectors()
    {
        Assert.Equal(new Vector(0, 0, 0), new Vector(1, -1, 2) + new Vector(-1, 1, -2));
        Assert.Equal(new Vector(2, 4, 6, 8), new Vector(1, 2, 3, 4) + new Vector(1, 2, 3, 4));
        Assert.Equal(new Vector(), new Vector() + new Vector());
    }

    [Fact]
    public void MismatchedDimensionsFailInEitherOrder()
    {
        var two = new Vector(1, 2);
        var three = new Vector(1, 2, 3);
        Assert.Throws<ArgumentException>("right", () => two + three);
        Assert.Throws<ArgumentException>("right", () => three + two);
    }

    [Fact]
    public void EqualComponentsDefineEqualityAndHash()
    {
        var data = new[] { 1, 2, 3 };
        var first = new Vector(data);
        data[1] = 9;
        var equal = new Vector(1, 2, 3);
        var different = new Vector(1, 4, 3);

        Assert.True(first.Equals((object)equal));
        Assert.True(first == equal);
        Assert.False(first.Equals(different));
        Assert.True(first != different);
        Assert.False(first.Equals((object?)null));
        Assert.True(first != null);
        Assert.Equal(first.GetHashCode(), equal.GetHashCode());
    }
}
