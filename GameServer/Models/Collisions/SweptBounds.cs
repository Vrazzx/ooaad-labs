namespace GameServer.Models.Collisions;

internal readonly record struct SweptBounds(long MinX, long MinY, long MaxX, long MaxY)
{
    public static SweptBounds From(CollisionMotion motion, ShapeBounds shape) => new(
        (long)Math.Min(motion.From.X, motion.To.X) + shape.MinX,
        (long)Math.Min(motion.From.Y, motion.To.Y) + shape.MinY,
        (long)Math.Max(motion.From.X, motion.To.X) + shape.MaxX,
        (long)Math.Max(motion.From.Y, motion.To.Y) + shape.MaxY);

    public bool OverlapsOnY(SweptBounds other) => MinY < other.MaxY && other.MinY < MaxY;
}
