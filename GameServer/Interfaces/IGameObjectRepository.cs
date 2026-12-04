using System.Diagnostics.CodeAnalysis;

namespace GameServer.Interfaces;

public interface IGameObjectRepository<T>
{
    IEnumerable<T> Objects { get; }
    void Add(Guid id, T item);
    T Get(Guid id);
    bool TryGet(Guid id, [MaybeNullWhen(false)] out T item);
    void Remove(Guid id);
}
