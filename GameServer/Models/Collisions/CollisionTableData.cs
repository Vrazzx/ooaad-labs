namespace GameServer.Models.Collisions;

internal sealed record CollisionTableData(int MaximumStep, int Range, ShapeBounds[] Shapes, byte[] Classifications);
