namespace GameServer.Interfaces;

public interface IGameObjectRepository<T>
{
    IEnumerable<T> Objects { get; }
    void Add(Guid id, T item);
    T Get(Guid id);
}
