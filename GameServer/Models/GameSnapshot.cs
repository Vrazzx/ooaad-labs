namespace GameServer.Models;

public sealed partial record GameSnapshot(long Tick, IReadOnlyList<ShipSnapshot> Ships);
