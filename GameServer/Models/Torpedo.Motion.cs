using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed partial class Torpedo : IMovingObject
{
    Vector IMovingObject.Location
    {
        get => Location;
        set => Location = value;
    }

    public TorpedoSnapshot Snapshot() => new(Id, SourceId, Location, Velocity);
}
