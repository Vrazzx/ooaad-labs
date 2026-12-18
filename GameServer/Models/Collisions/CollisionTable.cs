namespace GameServer.Models.Collisions;

public sealed partial class CollisionTable
{
    private readonly CollisionTableData _data;
    private readonly int _offsetSize;
    private readonly int _speedSize;

    internal CollisionTable(CollisionTableData data)
    {
        _data = CollisionProfile.ValidateTable(data);
        _offsetSize = data.Range * 2 + 1;
        _speedSize = data.MaximumStep * 4 + 1;
    }

    public int MaximumStep => _data.MaximumStep;

    public ShapeBounds Bounds(int shape)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(shape);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(shape, _data.Shapes.Length);
        return _data.Shapes[shape];
    }

    public bool Collides(CollisionMotion first, CollisionMotion second)
    {
        var firstVelocity = Velocity(first);
        var secondVelocity = Velocity(second);
        var x = (long)second.From.X - first.From.X;
        var y = (long)second.From.Y - first.From.Y;
        return Math.Abs(x) <= _data.Range && Math.Abs(y) <= _data.Range
            && IsMarked(first.Shape, second.Shape, (int)x, (int)y,
                secondVelocity.X - firstVelocity.X, secondVelocity.Y - firstVelocity.Y);
    }

    private bool IsMarked(int first, int second, int x, int y, int vx, int vy)
    {
        var index = Index(first, second, x, y, vx, vy);
        return (_data.Classifications[index / 8] & (1 << (index % 8))) != 0;
    }

    internal void Mark(int first, int second, int x, int y, int vx, int vy, bool collides)
    {
        var index = Index(first, second, x, y, vx, vy);
        _data.Classifications[index / 8] |= (byte)(Convert.ToInt32(collides) << (index % 8));
    }

    private GridCell Velocity(CollisionMotion motion)
    {
        _ = Bounds(motion.Shape);
        const string message = "Movement exceeds the prepared collision profile.";
        return new GridCell(
            CollisionProfile.RequireStep((long)motion.To.X - motion.From.X, MaximumStep, nameof(motion), message),
            CollisionProfile.RequireStep((long)motion.To.Y - motion.From.Y, MaximumStep, nameof(motion), message));
    }

    private int Index(int first, int second, int x, int y, int vx, int vy)
    {
        var shapePair = first * _data.Shapes.Length + second;
        var xVelocity = shapePair * _speedSize + vx + MaximumStep * 2;
        var yVelocity = xVelocity * _speedSize + vy + MaximumStep * 2;
        var xOffset = yVelocity * _offsetSize + x + _data.Range;
        return xOffset * _offsetSize + y + _data.Range;
    }
}
