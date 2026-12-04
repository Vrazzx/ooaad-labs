using GameServer.Models.Collisions;
using Xunit;

namespace GameServer.Tests.Models.Collisions;

public sealed class CollisionTableTests
{
    [Fact]
    public void RoundTripPreservesHitsBetweenTicksAndHolesInShapes()
    {
        var table = CollisionTableBuilder.Build([
            [new GridCell(0, 0)],
            [new GridCell(0, 0), new GridCell(2, 0)]
        ], 2);
        using var file = new MemoryStream();
        table.Save(file);
        file.Position = 0;
        var loaded = CollisionTable.Load(file);

        Assert.Equal(2, loaded.MaximumStep);
        Assert.True(loaded.Collides(new CollisionMotion(0, new(0, 0), new(2, 0)),
            new CollisionMotion(0, new(2, 0), new(0, 0))));
        Assert.True(loaded.Collides(new CollisionMotion(1, new(0, 0), new(0, 0)),
            new CollisionMotion(0, new(2, 0), new(2, 0))));
        Assert.False(loaded.Collides(new CollisionMotion(1, new(0, 0), new(0, 0)),
            new CollisionMotion(0, new(1, 0), new(1, 0))));
        Assert.False(loaded.Collides(new CollisionMotion(0, new(0, 0), new(0, 0)),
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
    public void RejectsUnsupportedShapesStepsAndInvalidFiles()
    {
        var table = CollisionTableBuilder.Build([[new GridCell(0, 0)]], 1);
        using var file = new MemoryStream("null"u8.ToArray());

        Assert.Throws<InvalidDataException>(() => CollisionTable.Load(file));
        Assert.Throws<ArgumentException>(() => CollisionTableBuilder.Build([[]], 1));
        Assert.Throws<ArgumentException>(() => CollisionTableBuilder.Build([[new GridCell(0, 0)]], -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Collides(
            new CollisionMotion(1, new(0, 0), new(0, 0)), new CollisionMotion(0, new(0, 0), new(0, 0))));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Collides(
            new CollisionMotion(0, new(0, 0), new(2, 0)), new CollisionMotion(0, new(0, 0), new(0, 0))));
    }
}
