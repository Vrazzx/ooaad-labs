using GameServer.Interfaces;

namespace GameServer.Models.Collisions;

internal sealed class GameCollisions(CollisionTable table) : IGameShipRule, ITorpedoLoadoutRule
{
    private readonly CollisionSweep _sweep = new(table);
    private readonly HashSet<Guid> _disabled = [];

    public bool IsDisabled(Guid ship) => _disabled.Contains(ship);

    public void Disable(Ship ship) => _disabled.Add(ship.Id);

    public void CheckAvailable(Ship ship)
    {
        if (IsDisabled(ship.Id))
        {
            throw new InvalidOperationException("The ship is disabled.");
        }
    }

    public void Validate(ShipDefinition ship)
    {
        _ = table.Bounds(ship.CollisionShape);
        if (Math.Abs((long)ship.Velocity[0]) > table.MaximumStep ||
            Math.Abs((long)ship.Velocity[1]) > table.MaximumStep)
        {
            throw new ArgumentOutOfRangeException(nameof(ship), "The speed exceeds the prepared collision profile.");
        }
    }

    public void Validate(TorpedoLoadout loadout)
    {
        if (loadout.TorpedoSpeed > table.MaximumStep)
        {
            throw new ArgumentOutOfRangeException(nameof(loadout), "The torpedo speed exceeds the prepared collision profile.");
        }
    }

    public IReadOnlyList<CollisionEvent> Detect(IReadOnlyList<ObjectPath> paths)
    {
        var motions = paths.Select(path => path.Motion).ToArray();
        return _sweep.Candidates(motions)
            .Select(pair => (First: paths[pair.First], Second: paths[pair.Second]))
            .Where(pair => pair.First.Id != pair.Second.Source && pair.Second.Id != pair.First.Source)
            .Where(pair => table.Collides(pair.First.Motion, pair.Second.Motion))
            .Select(pair => new CollisionEvent(pair.First.Id, pair.Second.Id))
            .ToList()
            .AsReadOnly();
    }
}
