using GameServer.Models.Collisions;
using Xunit;

namespace GameServer.Tests.Models.Collisions;

public sealed class CollisionTablePersistenceTests
{
    [Fact]
    public void ReloadedTableClassifiesSweptPaths()
    {
        var table = CollisionTableBuilder.Build([[new GridCell(0, 0)]], 2);
        using var file = new MemoryStream();

        table.Save(file);
        file.Position = 0;
        var loaded = CollisionTable.Load(file);
        var moving = new CollisionMotion(0, new(0, 0), new(2, 0));

        Assert.Equal(2, loaded.MaximumStep);
        Assert.True(loaded.Collides(moving, new CollisionMotion(0, new(2, 0), new(0, 0))));
        Assert.False(loaded.Collides(moving, new CollisionMotion(0, new(2, 2), new(0, 2))));
    }

    [Fact]
    public void RejectsAnEmptyTable()
    {
        using var file = new MemoryStream("null"u8.ToArray());
        Assert.Throws<InvalidDataException>(() => CollisionTable.Load(file));
    }

    [Theory]
    [InlineData(0, 0, "AAA=")]
    [InlineData(17, 1, "AAA=")]
    [InlineData(0, 129, "AAA=")]
    [InlineData(0, 1, "AA==")]
    public void RejectsInvalidPersistedDimensions(int maximumStep, int range, string classifications)
    {
        var json = $$"""
            {"MaximumStep":{{maximumStep}},"Range":{{range}},"Shapes":[{}],"Classifications":"{{classifications}}"}
            """;
        using var file = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));

        var error = Assert.Throws<InvalidDataException>(() => CollisionTable.Load(file));
        Assert.Equal("Invalid collision table dimensions.", error.Message);
    }
}
