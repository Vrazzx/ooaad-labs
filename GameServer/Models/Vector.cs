namespace GameServer.Models;

public sealed class Vector(params int[] components) : IEquatable<Vector>
{
    private readonly int[] _components = (int[])components.Clone();

    public int Dimension => _components.Length;

    public int this[int index] => _components[index];

    public static Vector operator +(Vector left, Vector right)
    {
        var dimension = right.RequireDimension(left.Dimension, nameof(right), "Vector dimensions must match.");
        var result = new int[dimension];
        for (var index = 0; index < result.Length; index++)
        {
            result[index] = checked(left[index] + right[index]);
        }

        return new Vector(result);
    }

    internal int RequireDimension(int expected, string parameter, string message) => Dimension switch
    {
        var actual when actual == expected => actual,
        _ => throw new ArgumentException(message, parameter)
    };

    public bool Equals(Vector? other) =>
        other is not null && _components.AsSpan().SequenceEqual(other._components);

    public override bool Equals(object? obj) => obj is Vector other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var component in _components)
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }

    public static bool operator ==(Vector? left, Vector? right) => Equals(left, right);

    public static bool operator !=(Vector? left, Vector? right) => !(left == right);
}
