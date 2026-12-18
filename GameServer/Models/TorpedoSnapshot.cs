namespace GameServer.Models;

public sealed record TorpedoSnapshot(Guid Id, Guid SourceId, Vector Location, Vector Velocity);
