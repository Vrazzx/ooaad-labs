namespace GameServer.Models.Collisions;

public sealed class CollisionSweep(CollisionTable table)
{
    public IEnumerable<(int First, int Second)> Candidates(IReadOnlyList<CollisionMotion> motions) =>
        OverlapsOnX(motions)
            .Where(pair => pair.First.Bounds.OverlapsOnY(pair.Second.Bounds))
            .Select(pair => (pair.First.Index, pair.Second.Index));

    private IEnumerable<(Entry First, Entry Second)> OverlapsOnX(IReadOnlyList<CollisionMotion> motions)
    {
        var ordered = motions.Select((motion, index) =>
                new Entry(index, SweptBounds.From(motion, table.Bounds(motion.Shape))))
            .OrderBy(item => item.Bounds.MinX).ToArray();

        for (var first = 0; first < ordered.Length; first++)
        {
            var a = ordered[first];
            for (var second = first + 1; second < ordered.Length && ordered[second].Bounds.MinX < a.Bounds.MaxX; second++)
            {
                yield return (a, ordered[second]);
            }
        }
    }

    private readonly record struct Entry(int Index, SweptBounds Bounds);
}
