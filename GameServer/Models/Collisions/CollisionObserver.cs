using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Models.Collisions;

internal sealed class CollisionObserver(
    IGameObjectRepository<Ship> ships,
    TorpedoField torpedoes,
    GameCollisions collisions,
    [FromKeyedServices("Actions.Stop")] GameCommandFactory stop) : IGameTickObserver, IGameSnapshotContributor
{
    private Dictionary<Guid, (Ship Ship, GridCell From)> _ships = [];
    private (Torpedo Torpedo, GridCell From)[] _torpedoes = [];
    private IReadOnlyList<CollisionEvent> _lastCollisions = [];

    public void BeforeTick()
    {
        _ships = ships.Objects.Where(ship => !collisions.IsDisabled(ship.Id))
            .ToDictionary(ship => ship.Id, ship => (ship, GridCell.From(ship.Location)));
        _torpedoes = torpedoes.Objects.Select(torpedo => (torpedo, GridCell.From(torpedo.Location))).ToArray();
    }

    public void AfterTick()
    {
        var paths = _ships.Values.Select(entry => new ObjectPath(entry.Ship.Id, null,
            new CollisionMotion(entry.Ship.Definition.CollisionShape, entry.From, GridCell.From(entry.Ship.Location)))).ToList();
        paths.AddRange(_torpedoes.Select(entry => new ObjectPath(entry.Torpedo.Id, entry.Torpedo.SourceId,
            new CollisionMotion(0, entry.From, GridCell.From(entry.Torpedo.Location)))));
        _lastCollisions = collisions.Detect(paths);

        var spent = new HashSet<Guid>();
        foreach (var (torpedo, target) in TorpedoHits(_lastCollisions))
        {
            ApplyHit(target);
            spent.Add(torpedo);
        }

        foreach (var id in spent)
        {
            torpedoes.Remove(id);
        }
    }

    public GameSnapshot Contribute(GameSnapshot snapshot) => snapshot with
    {
        Collisions = _lastCollisions,
        Ships = snapshot.Ships.Select(ship => ship with { IsDisabled = collisions.IsDisabled(ship.Id) }).ToArray()
    };

    private IEnumerable<(Guid Torpedo, Ship Target)> TorpedoHits(IEnumerable<CollisionEvent> events) =>
        events.SelectMany(BothDirections)
            .Where(pair => torpedoes.Contains(pair.First))
            .Select(pair => (Torpedo: pair.First, Target: _ships.GetValueOrDefault(pair.Second).Ship))
            .Where(hit => hit.Target is not null);

    private static IEnumerable<CollisionEvent> BothDirections(CollisionEvent collision)
    {
        yield return collision;
        yield return new CollisionEvent(collision.Second, collision.First);
    }

    private void ApplyHit(Ship target)
    {
        collisions.Disable(target);
        foreach (var operation in target.ActiveOperations)
        {
            Game.ExecuteOperation(stop, target, operation);
        }

        target.ActiveOperations.Clear();
    }
}
