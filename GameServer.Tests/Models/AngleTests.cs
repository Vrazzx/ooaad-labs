using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Models;

public sealed class AngleTests
{
    [Fact]
    public void AddsModuloOneTurn()
    {
        Assert.Equal(new Angle(4, 8), new Angle(5, 8) + new Angle(7, 8));
        Assert.Equal(new Angle(7, 8), new Angle(-1, 8));
    }

    [Fact]
    public void NormalizedAnglesHaveValueEqualityAndHash()
    {
        var first = new Angle(15, 8);
        var equal = new Angle(23, 8);
        Assert.True(first.Equals(equal));
        Assert.True(first == equal);
        Assert.False(new Angle(1, 8).Equals(new Angle(2, 8)));
        Assert.True(new Angle(1, 8) != new Angle(2, 8));
        Assert.Equal(first.GetHashCode(), equal.GetHashCode());
    }

    [Fact]
    public void ConvertsImplicitlyForTrigonometry()
    {
        var angle = new Angle(1, 4);
        Assert.Equal(1, Math.Sin(angle), 10);
        Assert.Equal(0, Math.Cos(angle), 10);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-8)]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(3601)]
    public void RejectsUnsupportedDenominators(int denominator) =>
        Assert.Throws<ArgumentOutOfRangeException>(nameof(denominator), () => new Angle(1, denominator));

    [Fact]
    public void ConvertsEverySupportedSubdivisionToWholeUnits()
    {
        foreach (var denominator in Enumerable.Range(1, Angle.Denominator)
                     .Where(value => Angle.Denominator % value == 0))
        {
            Assert.Equal(Angle.Denominator / denominator % Angle.Denominator,
                new Angle(1, denominator).Units);
        }
    }
}
