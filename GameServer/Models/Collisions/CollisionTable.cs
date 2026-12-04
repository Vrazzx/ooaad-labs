using System.Text.Json;

namespace GameServer.Models.Collisions;

public sealed class CollisionTable
{
    private readonly CollisionTableData _data;
    private readonly int _offsetSize;
    private readonly int _speedSize;

    internal CollisionTable(CollisionTableData data)
    {
        if (data.MaximumStep is < 0 or > 16 || data.Range is < 1 or > 128 ||
            data.Shapes is not { Length: > 0 } || data.Classifications is null ||
            data.Classifications.Length != StorageSize(data.Shapes.Length, data.Range, data.MaximumStep))
        {
            throw new InvalidDataException("Invalid collision table dimensions.");
        }

        _data = data;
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
        if (Math.Abs(x) > _data.Range || Math.Abs(y) > _data.Range)
        {
            return false;
        }

        var index = Index(first.Shape, second.Shape, (int)x, (int)y,
            secondVelocity.X - firstVelocity.X, secondVelocity.Y - firstVelocity.Y);
        return (_data.Classifications[index / 8] & (1 << (index % 8))) != 0;
    }

    public void Save(Stream target) => JsonSerializer.Serialize(target, _data);

    public static CollisionTable Load(Stream source) => new(
        JsonSerializer.Deserialize<CollisionTableData>(source) ?? throw new InvalidDataException("Empty collision table."));

    internal void Mark(int first, int second, int x, int y, int vx, int vy)
    {
        var index = Index(first, second, x, y, vx, vy);
        _data.Classifications[index / 8] |= (byte)(1 << (index % 8));
    }

    internal static int StorageSize(int shapeCount, int range, int maximumStep)
    {
        var offsets = (long)range * 2 + 1;
        var speeds = (long)maximumStep * 4 + 1;
        var bits = checked((long)shapeCount * shapeCount * offsets * offsets * speeds * speeds);
        if (bits > 50_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(shapeCount), "Collision profile exceeds the table capacity.");
        }

        return (int)((bits + 7) / 8);
    }

    private GridCell Velocity(CollisionMotion motion)
    {
        _ = Bounds(motion.Shape);
        var x = (long)motion.To.X - motion.From.X;
        var y = (long)motion.To.Y - motion.From.Y;
        if (Math.Abs(x) > MaximumStep || Math.Abs(y) > MaximumStep)
        {
            throw new ArgumentOutOfRangeException(nameof(motion), "Movement exceeds the prepared collision profile.");
        }

        return new GridCell((int)x, (int)y);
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
