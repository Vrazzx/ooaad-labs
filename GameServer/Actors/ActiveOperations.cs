using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Actors;

public sealed class ActiveOperations : ICommand
{
    private readonly LinkedList<OperationKey> _queue = [];
    private readonly Dictionary<OperationKey, Operation> _operations = [];

    internal void Start(OperationKey key, ICommand command)
    {
        var node = Find(key).Node ?? _queue.AddLast(key);
        _operations[key] = new Operation(node, command);
    }

    internal void Stop(OperationKey key)
    {
        _operations.Remove(key, out var operation);
        (operation ?? Operation.Absent).Detach();
    }

    public void Execute()
    {
        foreach (var key in _queue.ToArray())
        {
            Find(key).Execute();
        }
    }

    private Operation Find(OperationKey key) => _operations.GetValueOrDefault(key, Operation.Absent);

    private sealed class Operation(LinkedListNode<OperationKey>? node, ICommand command) : ICommand
    {
        public static Operation Absent { get; } = new(null, new ActionCommand(static () => { }));

        public LinkedListNode<OperationKey>? Node { get; } = node;

        public void Detach() => Node?.List?.Remove(Node);

        public void Execute() => command.Execute();
    }
}
