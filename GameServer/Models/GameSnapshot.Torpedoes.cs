namespace GameServer.Models;

public sealed partial record GameSnapshot
{
    public IReadOnlyList<TorpedoSnapshot> Torpedoes { get; init; } = [];
}
