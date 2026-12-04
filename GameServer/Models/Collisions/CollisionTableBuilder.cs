namespace GameServer.Models.Collisions;

public static class CollisionTableBuilder
{
    public static CollisionTable Build(IReadOnlyList<IReadOnlyList<GridCell>> shapes, int maximumStep)
    {
        if (maximumStep is < 0 or > 16 || shapes.Count == 0 ||
            shapes.Any(shape => shape.Count == 0 || shape.Any(cell =>
                Math.Abs((long)cell.X) > 32 || Math.Abs((long)cell.Y) > 32)))
        {
            throw new ArgumentException("Expected occupied grid cells within 32 units and steps up to 16.");
        }

        var bounds = shapes.Select(shape => new ShapeBounds(
            shape.Min(cell => cell.X), shape.Min(cell => cell.Y),
            shape.Max(cell => cell.X) + 1, shape.Max(cell => cell.Y) + 1)).ToArray();
        var extent = shapes.SelectMany(shape => shape)
            .Max(cell => Math.Max(Math.Abs(cell.X), Math.Abs(cell.Y)));
        var delta = 2 * maximumStep;
        var range = 2 * extent + delta + 1;
        var table = new CollisionTable(new CollisionTableData(maximumStep, range, bounds,
            new byte[CollisionTable.StorageSize(shapes.Count, range, maximumStep)]));

        for (var first = 0; first < shapes.Count; first++)
        for (var second = 0; second < shapes.Count; second++)
        for (var vx = -delta; vx <= delta; vx++)
        for (var vy = -delta; vy <= delta; vy++)
        for (var x = -range; x <= range; x++)
        for (var y = -range; y <= range; y++)
        {
            var collides = shapes[first].Any(a => shapes[second].Any(b =>
                Intersects(x + b.X - a.X, y + b.Y - a.Y, vx, vy)));
            if (collides)
            {
                table.Mark(first, second, x, y, vx, vy);
            }
        }

        return table;
    }

    private static bool Intersects(int x, int y, int vx, int vy)
    {
        // Occupied unit cells collide when their interiors overlap at the same time.
        var start = 0d;
        var end = 1d;
        return Overlap(x, vx, ref start, ref end) && Overlap(y, vy, ref start, ref end);
    }

    private static bool Overlap(int offset, int velocity, ref double start, ref double end)
    {
        if (velocity == 0)
        {
            return offset == 0;
        }

        var entry = (-1d - offset) / velocity;
        var exit = (1d - offset) / velocity;
        start = Math.Max(start, Math.Min(entry, exit));
        end = Math.Min(end, Math.Max(entry, exit));
        return start < end;
    }
}
