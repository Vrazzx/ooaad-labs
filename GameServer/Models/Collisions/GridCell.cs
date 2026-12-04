namespace GameServer.Models.Collisions;

public readonly record struct GridCell(int X, int Y)
{
    internal static GridCell From(Vector location) => new(location[0], location[1]);
}
