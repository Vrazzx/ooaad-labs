using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Adapters;

internal sealed class ShipNavigationAdapter(IDictionary<string, object> properties) : IMovingObject, IRotatingObject
{
    public Vector Location
    {
        get => (Vector)properties[nameof(Location)];
        set => properties[nameof(Location)] = value;
    }

    public Vector Velocity => (Vector)properties[nameof(Velocity)];

    public Angle Angle
    {
        get => (Angle)properties[nameof(Angle)];
        set => properties[nameof(Angle)] = value;
    }

    public Angle AngularVelocity => (Angle)properties[nameof(AngularVelocity)];
}
