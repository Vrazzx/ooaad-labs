using GameServer.Models.Collisions;
using Xunit;

namespace GameServer.Tests.Models.Collisions;

public sealed class CollisionTableTests
{
    [Fact]
    public void DetectsHitsBetweenTicksAndHolesInShapes()
    {
        var table = CollisionTableBuilder.Build([
            [new GridCell(0, 0)],
            [new GridCell(0, 0), new GridCell(2, 0)]
        ], 2);
        Assert.Equal(2, table.MaximumStep);
        Assert.True(table.Collides(new CollisionMotion(0, new(0, 0), new(2, 0)),
            new CollisionMotion(0, new(2, 0), new(0, 0))));
        Assert.True(table.Collides(new CollisionMotion(1, new(0, 0), new(0, 0)),
            new CollisionMotion(0, new(2, 0), new(2, 0))));
        Assert.False(table.Collides(new CollisionMotion(1, new(0, 0), new(0, 0)),
            new CollisionMotion(0, new(1, 0), new(1, 0))));
        Assert.False(table.Collides(new CollisionMotion(0, new(0, 0), new(0, 0)),
            new CollisionMotion(0, new(int.MaxValue, 0), new(int.MaxValue, 0))));
    }

    [Fact]
    public void CrossingAtDifferentTimesDoesNotCollide()
    {
        var table = CollisionTableBuilder.Build([[new GridCell(0, 0)]], 4);

        Assert.False(table.Collides(new CollisionMotion(0, new(-1, 0), new(3, 0)),
            new CollisionMotion(0, new(0, -3), new(0, 1))));
    }

    [Fact]
    public void RejectsUnsupportedShapesAndSteps()
    {
        var table = CollisionTableBuilder.Build([[new GridCell(0, 0)]], 1);
        Assert.Throws<ArgumentException>(() => CollisionTableBuilder.Build([[]], 1));
        Assert.Throws<ArgumentException>(() => CollisionTableBuilder.Build([[new GridCell(0, 0)]], -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Collides(
            new CollisionMotion(1, new(0, 0), new(0, 0)), new CollisionMotion(0, new(0, 0), new(0, 0))));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Collides(
            new CollisionMotion(0, new(0, 0), new(2, 0)), new CollisionMotion(0, new(0, 0), new(0, 0))));
    }
}
