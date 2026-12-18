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

        var offsetLimit = range + 2 * extent;
        var intervals = BuildIntervals(delta, offsetLimit);
        for (var first = 0; first < shapes.Count; first++)
        for (var second = 0; second < shapes.Count; second++)
        {
            var cellOffsets = shapes[first]
                .SelectMany(a => shapes[second], (a, b) => new GridCell(b.X - a.X, b.Y - a.Y))
                .Distinct()
                .ToArray();

            for (var vx = -delta; vx <= delta; vx++)
            for (var vy = -delta; vy <= delta; vy++)
            {
                var horizontal = intervals[vx + delta];
                var vertical = intervals[vy + delta];
                for (var x = -range; x <= range; x++)
                for (var y = -range; y <= range; y++)
                {
                    var collides = Intersects(cellOffsets, horizontal, vertical,
                        x + offsetLimit, y + offsetLimit);
                    table.Mark(first, second, x, y, vx, vy, collides);
                }
            }
        }

        return table;
    }

    private static TimeInterval[][] BuildIntervals(int delta, int offsetLimit)
    {
        var offsets = Enumerable.Range(-offsetLimit, 2 * offsetLimit + 1).ToArray();
        var intervals = new TimeInterval[2 * delta + 1][];

        // Stationary unit cells overlap for the full tick only at offset zero.
        intervals[delta] = offsets.Select(offset => new TimeInterval(Math.Abs(offset), 1d)).ToArray();
        for (var speed = 1; speed <= delta; speed++)
        {
            intervals[delta + speed] = offsets.Select(offset => MovingInterval(offset, speed)).ToArray();
            intervals[delta - speed] = offsets.Select(offset => MovingInterval(offset, -speed)).ToArray();
        }

        return intervals;
    }

    private static TimeInterval MovingInterval(int offset, int velocity)
    {
        var entry = (-1d - offset) / velocity;
        var exit = (1d - offset) / velocity;
        return new TimeInterval(Math.Max(0d, Math.Min(entry, exit)), Math.Min(1d, Math.Max(entry, exit)));
    }

    private static bool Intersects(GridCell[] cellOffsets, TimeInterval[] horizontal, TimeInterval[] vertical,
        int x, int y)
    {
        var collides = false;
        for (var index = 0; index < cellOffsets.Length && !collides; index++)
        {
            var cell = cellOffsets[index];
            var horizontalTime = horizontal[x + cell.X];
            var verticalTime = vertical[y + cell.Y];
            collides = Math.Max(horizontalTime.Start, verticalTime.Start)
                < Math.Min(horizontalTime.End, verticalTime.End);
        }

        return collides;
    }

    private readonly record struct TimeInterval(double Start, double End);
}
