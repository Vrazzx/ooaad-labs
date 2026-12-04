namespace GameServer.Models;

public sealed record ShipDefinition(
    Guid Id, Guid OwnerId, Vector Location, Vector Velocity,
    Angle Angle, Angle AngularVelocity)
{
    public int CollisionShape { get; init; }
}
