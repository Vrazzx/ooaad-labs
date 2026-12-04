using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class Torpedo(Guid sourceId, Vector location, Vector velocity) : IMovingObject
{
    public Guid SourceId => sourceId;
    public Guid Id { get; } = Guid.NewGuid();
    public Vector Location { get; set; } = location;
    public Vector Velocity { get; } = velocity;

    public TorpedoSnapshot Snapshot() => new(Id, sourceId, Location, Velocity);
}
