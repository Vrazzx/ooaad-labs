using GameServer.Models.Collisions;

namespace GameServer.Models;

public sealed record GameSnapshot(
    long Tick, IReadOnlyList<ShipSnapshot> Ships, IReadOnlyList<TorpedoSnapshot> Torpedoes,
    IReadOnlyList<CollisionEvent> Collisions);
