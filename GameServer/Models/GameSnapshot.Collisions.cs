using GameServer.Models.Collisions;

namespace GameServer.Models;

public sealed partial record GameSnapshot
{
    public IReadOnlyList<CollisionEvent> Collisions { get; init; } = [];
}
