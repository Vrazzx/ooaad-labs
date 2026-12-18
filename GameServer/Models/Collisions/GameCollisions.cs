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
        const string message = "The speed exceeds the prepared collision profile.";
        CollisionProfile.RequireStep(ship.Velocity[0], table.MaximumStep, nameof(ship), message);
        CollisionProfile.RequireStep(ship.Velocity[1], table.MaximumStep, nameof(ship), message);
    }

    public void Validate(TorpedoLoadout loadout) =>
        CollisionProfile.RequireStep(loadout.TorpedoSpeed, table.MaximumStep, nameof(loadout),
            "The torpedo speed exceeds the prepared collision profile.");

    public IReadOnlyList<CollisionEvent> Detect(IReadOnlyList<ObjectPath> paths)
    {
        var motions = paths.Select(path => path.Motion).ToArray();
        var collisions = new List<CollisionEvent>();
        foreach (var (first, second) in _sweep.Candidates(motions))
        {
            var a = paths[first];
            var b = paths[second];
            if (a.Id != b.Source && b.Id != a.Source && table.Collides(a.Motion, b.Motion))
            {
                collisions.Add(new CollisionEvent(a.Id, b.Id));
            }
        }

        return collisions.AsReadOnly();
    }
}
