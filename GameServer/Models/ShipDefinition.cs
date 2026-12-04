namespace GameServer.Models;

public sealed partial record ShipDefinition(
    Guid Id, Guid OwnerId, Vector Location, Vector Velocity,
    Angle Angle, Angle AngularVelocity);
