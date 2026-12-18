namespace GameServer.Models;

internal sealed partial class Torpedo(Guid sourceId, Vector location, Vector velocity)
{
    public Guid SourceId => sourceId;
    public Guid Id { get; } = Guid.NewGuid();
    public Vector Location { get; private set; } = location;
    public Vector Velocity { get; } = velocity;
}
