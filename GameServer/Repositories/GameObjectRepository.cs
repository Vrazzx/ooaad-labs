using GameServer.Interfaces;

namespace GameServer.Repositories;

public sealed class GameObjectRepository<T> : IGameObjectRepository<T>
{
    private readonly Dictionary<Guid, T> _objects = [];

    public IEnumerable<T> Objects => _objects.Values;
    public void Add(Guid id, T item) => _objects.Add(id, item);
    public T Get(Guid id) => _objects[id];
}
