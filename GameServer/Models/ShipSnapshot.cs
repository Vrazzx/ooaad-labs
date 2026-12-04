namespace GameServer.Models;

public sealed record ShipSnapshot(Guid Id, Vector Location, Angle Angle)
{
    public int Ammunition { get; init; }
    public bool IsDisabled { get; init; }
}
