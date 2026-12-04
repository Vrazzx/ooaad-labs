using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class Ship(ShipDefinition definition) : IFiringShip
{
    public Guid Id => definition.Id;
    public Guid OwnerId => definition.OwnerId;
    public int CollisionShape => definition.CollisionShape;
    public int TorpedoSpeed => definition.TorpedoSpeed;
    public bool IsDisabled { get; set; }
    public int Ammunition { get; private set; } = definition.Ammunition;
    public IDictionary<string, object> Properties { get; } = new Dictionary<string, object>
    {
        ["ObjectId"] = definition.Id,
        [nameof(IMovingObject.Location)] = definition.Location,
        [nameof(IMovingObject.Velocity)] = definition.Velocity,
        [nameof(IRotatingObject.Angle)] = definition.Angle,
        [nameof(IRotatingObject.AngularVelocity)] = definition.AngularVelocity
    };

    public Vector Location => (Vector)Properties[nameof(IMovingObject.Location)];
    public Angle Angle => (Angle)Properties[nameof(IRotatingObject.Angle)];

    public void SpendTorpedo() => Ammunition--;
    public ShipSnapshot Snapshot() => new(Id, Location, Angle, Ammunition, IsDisabled);
}
