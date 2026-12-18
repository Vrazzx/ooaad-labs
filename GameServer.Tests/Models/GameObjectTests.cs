using GameServer.Interfaces;
using GameServer.Models;
using Xunit;

namespace GameServer.Tests.Models;

public sealed class GameObjectTests
{
    [Fact]
    public void StoresAndUpdatesPropertiesByName()
    {
        IUObject gameObject = new GameObject();
        gameObject.SetProperty("Speed", 4);
        gameObject.SetProperty("Name", "Ship");

        Assert.Equal(4, gameObject.GetProperty("Speed"));

        gameObject.SetProperty("Speed", 8);

        Assert.Equal(8, gameObject.GetProperty("Speed"));
        Assert.Equal("Ship", gameObject.GetProperty("Name"));
    }

    [Fact]
    public void ReportsMissingPropertiesOnTheCurrentObject()
    {
        IUObject first = new GameObject();
        IUObject second = new GameObject();
        first.SetProperty("Speed", 4);

        Assert.Throws<KeyNotFoundException>(() => second.GetProperty("Speed"));
    }
}
