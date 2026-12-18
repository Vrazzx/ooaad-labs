using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class Ship(ShipDefinition definition)
{
    public ShipDefinition Definition { get; } = definition;
    public HashSet<string> ActiveOperations { get; } = [];

    public Guid Id => Definition.Id;
    public Guid OwnerId => Definition.OwnerId;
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

    public Ship ForOwner(Guid player) => OwnerId switch
    {
        var owner when owner == player => this,
        _ => throw new UnauthorizedAccessException("The ship belongs to another player.")
    };

    public ShipSnapshot Snapshot() => new(Id, Location, Angle);
}
