using GameServer.Actors;
using GameServer.Commands;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Models;

internal sealed class Game(
    IGameObjectRepository<Ship> ships,
    IGameObjectRepository<Torpedo> torpedoes,
    ActiveOperations operations,
    [FromKeyedServices("Actions.Start")] GameCommandFactory start,
    [FromKeyedServices("Actions.Stop")] GameCommandFactory stop)
{
    private readonly Dictionary<Guid, TorpedoLauncher> _launchers = [];
    private long _tick;

    public void AddShip(ShipDefinition definition)
    {
        if (definition.Location.Dimension != 2 || definition.Velocity.Dimension != 2)
        {
            throw new ArgumentException("Expected 2D coordinates.", nameof(definition));
        }

        ships.Add(definition.Id, new Ship(definition));
    }

    public void AddArmedShip(ShipDefinition definition, TorpedoLoadout loadout)
    {
        ArgumentNullException.ThrowIfNull(loadout);
        AddShip(definition);
        _launchers.Add(definition.Id, new TorpedoLauncher(ships.Get(definition.Id), loadout));
    }

    public void Fire(Guid player, Guid shipId)
    {
        var ship = OwnedShip(player, shipId);
        if (!_launchers.TryGetValue(ship.Id, out var launcher))
        {
            throw new InvalidOperationException("The ship has no torpedo launcher.");
        }

        new FireCommand(launcher, torpedoes).Execute();
    }

    public void Start(Guid player, Guid shipId, string operation) =>
        ChangeOperation(start, player, shipId, operation);

    public void Stop(Guid player, Guid shipId, string operation) =>
        ChangeOperation(stop, player, shipId, operation);

    public GameSnapshot Advance()
    {
        operations.Execute();
        foreach (var torpedo in torpedoes.Objects)
        {
            new MoveCommand(torpedo).Execute();
        }

        _tick++;
        return Snapshot();
    }

    public GameSnapshot Snapshot() =>
        new(_tick, ships.Objects.Select(SnapshotShip).ToArray(),
            torpedoes.Objects.Select(torpedo => torpedo.Snapshot()).ToArray());

    private ShipSnapshot SnapshotShip(Ship ship) => ship.Snapshot() with
    {
        Ammunition = _launchers.GetValueOrDefault(ship.Id)?.Ammunition ?? 0
    };

    private Ship OwnedShip(Guid player, Guid shipId)
    {
        var ship = ships.Get(shipId);
        return ship.OwnerId == player
            ? ship
            : throw new UnauthorizedAccessException("The ship belongs to another player.");
    }

    private void ChangeOperation(GameCommandFactory factory, Guid player, Guid shipId, string operation)
    {
        var ship = OwnedShip(player, shipId);
        ship.Properties["Macro"] = $"Macro.{operation}";
        factory(ship.Properties).Execute();
    }
}
