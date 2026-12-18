namespace GameServer.Models.Collisions;

internal static class CollisionProfile
{
    private const int MaximumSupportedStep = 16;
    private const int MaximumStoredRange = 128;
    private const int MaximumCellCoordinate = 32;
    private const int MaximumTableBits = 50_000_000;

    public static IReadOnlyList<IReadOnlyList<GridCell>> BuildShapes(
        IReadOnlyList<IReadOnlyList<GridCell>> shapes, int maximumStep) => maximumStep switch
    {
        >= 0 and <= MaximumSupportedStep when shapes.Count > 0
            && shapes.All(shape => shape.Count > 0 && shape.All(IsSupportedCell)) => shapes,
        _ => throw new ArgumentException("Expected occupied grid cells within 32 units and steps up to 16.")
    };

    public static CollisionTableData ValidateTable(CollisionTableData data) => data switch
    {
        {
            MaximumStep: >= 0 and <= MaximumSupportedStep,
            Range: >= 1 and <= MaximumStoredRange,
            Shapes: { Length: > 0 } shapes,
            Classifications: { } classifications
        } when classifications.Length == StorageSize(shapes.Length, data.Range, data.MaximumStep) => data,
        _ => throw new InvalidDataException("Invalid collision table dimensions.")
    };

    public static int StorageSize(int shapeCount, int range, int maximumStep)
    {
        var offsets = (long)range * 2 + 1;
        var speeds = (long)maximumStep * 4 + 1;
        var bits = checked((long)shapeCount * shapeCount * offsets * offsets * speeds * speeds);
        return bits switch
        {
            <= MaximumTableBits => (int)((bits + 7) / 8),
            _ => throw new ArgumentOutOfRangeException(nameof(shapeCount),
                "Collision profile exceeds the table capacity.")
        };
    }

    public static int RequireStep(long step, int maximumStep, string parameter, string message) => step switch
    {
        var value when value >= -maximumStep && value <= maximumStep => (int)value,
        _ => throw new ArgumentOutOfRangeException(parameter, message)
    };

    private static bool IsSupportedCell(GridCell cell) =>
        cell is { X: >= -MaximumCellCoordinate and <= MaximumCellCoordinate,
                  Y: >= -MaximumCellCoordinate and <= MaximumCellCoordinate };
}
