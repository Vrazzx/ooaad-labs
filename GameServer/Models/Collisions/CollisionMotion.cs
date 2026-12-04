namespace GameServer.Models.Collisions;

public readonly record struct CollisionMotion(int Shape, GridCell From, GridCell To);
