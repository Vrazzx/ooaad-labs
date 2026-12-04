namespace GameServer.Models.Collisions;

internal sealed class GameCollisions(CollisionTable table)
{
    private readonly CollisionSweep _sweep = new(table);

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
