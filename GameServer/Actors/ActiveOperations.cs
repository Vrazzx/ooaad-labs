using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Actors;

public sealed class ActiveOperations : ICommand
{
    private readonly LinkedList<OperationKey> _queue = [];
    private readonly Dictionary<OperationKey, (LinkedListNode<OperationKey> Node, ICommand Command)> _operations = [];

    internal void Start(OperationKey key, ICommand command)
    {
        var node = _operations.TryGetValue(key, out var existing) ? existing.Node : _queue.AddLast(key);
        _operations[key] = (node, command);
    }

    internal void Stop(OperationKey key)
    {
        if (_operations.Remove(key, out var operation))
        {
            _queue.Remove(operation.Node);
        }
    }

    internal void StopAll(Guid objectId)
    {
        foreach (var key in _queue.Where(key => key.ObjectId == objectId).ToArray())
        {
            Stop(key);
        }
    }

    public void Execute()
    {
        foreach (var key in _queue.ToArray())
        {
            if (_operations.TryGetValue(key, out var operation))
            {
                operation.Command.Execute();
            }
        }
    }
}
