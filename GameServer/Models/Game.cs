using GameServer.Actors;
using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models.Collisions;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Models;

internal sealed class Game(
    IGameObjectRepository<Ship> ships,
    IGameObjectRepository<Torpedo> torpedoes,
    ActiveOperations operations,
    GameCollisions collisions,
    [FromKeyedServices("Actions.Start")] GameCommandFactory start,
    [FromKeyedServices("Actions.Stop")] GameCommandFactory stop)
{
    private long _tick;
    private IReadOnlyList<CollisionEvent> _lastCollisions = [];

    public void AddShip(ShipDefinition definition)
    {
        if (definition.Location.Dimension != 2 || definition.Velocity.Dimension != 2 ||
            definition.Ammunition < 0 || definition.TorpedoSpeed <= 0)
        {
            throw new ArgumentException("Expected 2D coordinates, nonnegative ammunition and positive torpedo speed.", nameof(definition));
        }

        collisions.Validate(definition);
        ships.Add(definition.Id, new Ship(definition));
    }

    public void Fire(Guid player, Guid shipId) =>
        new FireCommand(ActiveShip(player, shipId), torpedoes).Execute();

    public void Start(Guid player, Guid shipId, string operation) =>
        ChangeOperation(start, player, shipId, operation);

    public void Stop(Guid player, Guid shipId, string operation) =>
        ChangeOperation(stop, player, shipId, operation);

    public GameSnapshot Advance()
    {
        var positions = ships.Objects.Where(ship => !ship.IsDisabled)
            .Select(ship => (Ship: ship, From: GridCell.From(ship.Location))).ToArray();
        operations.Execute();

        var paths = positions.Select(entry => new ObjectPath(entry.Ship.Id, null,
            new CollisionMotion(entry.Ship.CollisionShape, entry.From, GridCell.From(entry.Ship.Location)))).ToList();
        foreach (var torpedo in torpedoes.Objects)
        {
            var from = GridCell.From(torpedo.Location);
            new MoveCommand(torpedo).Execute();
            paths.Add(new ObjectPath(torpedo.Id, torpedo.SourceId, new CollisionMotion(0, from, GridCell.From(torpedo.Location))));
        }

        _lastCollisions = collisions.Detect(paths);
        ApplyTorpedoHits();
        _tick++;
        return Snapshot();
    }

    public GameSnapshot Snapshot() =>
        new(_tick, ships.Objects.Select(ship => ship.Snapshot()).ToArray(),
            torpedoes.Objects.Select(torpedo => torpedo.Snapshot()).ToArray(), _lastCollisions);

    private void ApplyTorpedoHits()
    {
        var spent = new HashSet<Guid>();
        foreach (var (first, second) in _lastCollisions)
        {
            ApplyHit(first, second, spent);
            ApplyHit(second, first, spent);
        }

        foreach (var id in spent)
        {
            torpedoes.Remove(id);
        }
    }

    private void ApplyHit(Guid torpedo, Guid target, HashSet<Guid> spent)
    {
        if (torpedoes.TryGet(torpedo, out _) && ships.TryGet(target, out var ship))
        {
            ship.IsDisabled = true;
            operations.StopAll(target);
            spent.Add(torpedo);
        }
    }

    private Ship ActiveShip(Guid player, Guid shipId)
    {
        var ship = ships.Get(shipId);
        if (ship.OwnerId != player)
        {
            throw new UnauthorizedAccessException("The ship belongs to another player.");
        }

        return ship.IsDisabled ? throw new InvalidOperationException("The ship is disabled.") : ship;
    }

    private void ChangeOperation(GameCommandFactory factory, Guid player, Guid shipId, string operation)
    {
        var ship = ActiveShip(player, shipId);
        ship.Properties["Macro"] = $"Macro.{operation}";
        factory(ship.Properties).Execute();
    }
}
