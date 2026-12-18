using GameServer.Repositories;
using Xunit;

namespace GameServer.Tests.Repositories;

public sealed class GameObjectRepositoryTests
{
    [Fact]
    public void StoresObjectsByIdAndRejectsDuplicateIds()
    {
        var repository = new GameObjectRepository<string>();
        var id = Guid.NewGuid();

        repository.Add(id, "ship");

        Assert.Throws<ArgumentException>(() => repository.Add(id, "duplicate"));
        Assert.Throws<KeyNotFoundException>(() => repository.Get(Guid.NewGuid()));
        Assert.Equal("ship", repository.Get(id));
        Assert.Equal("ship", Assert.Single(repository.Objects));
    }
}
