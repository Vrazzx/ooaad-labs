namespace GameServer.Models;

public sealed record GameSnapshot(long Tick, IReadOnlyList<ShipSnapshot> Ships, IReadOnlyList<TorpedoSnapshot> Torpedoes);
