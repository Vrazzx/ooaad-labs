namespace GameServer.Models;

public sealed record ShipDefinition(
    Guid Id, Guid OwnerId, Vector Location, Vector Velocity,
    Angle Angle, Angle AngularVelocity, int Ammunition, int TorpedoSpeed, int CollisionShape = 0);
