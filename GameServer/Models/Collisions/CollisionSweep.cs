namespace GameServer.Models.Collisions;

public sealed class CollisionSweep(CollisionTable table)
{
    public IEnumerable<(int First, int Second)> Candidates(IReadOnlyList<CollisionMotion> motions)
    {
        var ordered = motions.Select((motion, index) => (
                Index: index, Bounds: SweptBounds.From(motion, table.Bounds(motion.Shape))))
            .OrderBy(item => item.Bounds.MinX).ToArray();

        for (var first = 0; first < ordered.Length; first++)
        {
            var a = ordered[first];
            for (var second = first + 1; second < ordered.Length && ordered[second].Bounds.MinX < a.Bounds.MaxX; second++)
            {
                var b = ordered[second];
                if (a.Bounds.MinY < b.Bounds.MaxY && b.Bounds.MinY < a.Bounds.MaxY)
                {
                    yield return (a.Index, b.Index);
                }
            }
        }
    }
}
