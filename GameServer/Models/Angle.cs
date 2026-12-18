using System.Collections.Frozen;

namespace GameServer.Models;

public readonly record struct Angle
{
    public const int Denominator = 3600;

    private static readonly FrozenDictionary<int, int?> UnitsPerSubdivision =
        Enumerable.Range(1, Denominator)
            .Where(subdivisions => Denominator % subdivisions == 0)
            .ToFrozenDictionary(subdivisions => subdivisions, subdivisions => (int?)(Denominator / subdivisions));

    public Angle(int numerator, int denominator)
        : this((long)numerator * (UnitsPerSubdivision.GetValueOrDefault(denominator)
            ?? throw new ArgumentOutOfRangeException(nameof(denominator))))
    {
    }

    private Angle(long units)
    {
        Units = (int)((units % Denominator + Denominator) % Denominator);
    }

    public int Units { get; }

    public static Angle operator +(Angle left, Angle right) => new(left.Units + right.Units);

    public static implicit operator double(Angle angle) => angle.Units * (2 * Math.PI / Denominator);
}
