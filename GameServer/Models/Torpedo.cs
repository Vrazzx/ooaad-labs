namespace GameServer.Models;

internal sealed class Torpedo(Guid sourceId, Vector location, Vector velocity)
{
    public Guid Id { get; } = Guid.NewGuid();
    public Vector Location { get; } = location;
    public Vector Velocity { get; } = velocity;

    public TorpedoSnapshot Snapshot() => new(Id, sourceId, Location, Velocity);
}
