namespace GameServer.Models;

public sealed record ShipSnapshot(Guid Id, Vector Location, Angle Angle, int Ammunition, bool IsDisabled);
