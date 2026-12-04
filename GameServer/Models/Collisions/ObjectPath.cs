namespace GameServer.Models.Collisions;

internal readonly record struct ObjectPath(Guid Id, Guid? Source, CollisionMotion Motion);
