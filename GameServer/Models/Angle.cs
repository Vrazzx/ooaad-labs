namespace GameServer.Models;

public readonly record struct Angle
{
    public const int Denominator = 3600;

    public Angle(int numerator, int denominator)
    {
        if (denominator <= 0 || Denominator % denominator != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(denominator));
        }

        var units = (long)numerator * (Denominator / denominator) % Denominator;
        Units = (int)((units + Denominator) % Denominator);
    }

    public int Units { get; }

    public static Angle operator +(Angle left, Angle right) => new(left.Units + right.Units, Denominator);

    public static implicit operator double(Angle angle) => angle.Units * (2 * Math.PI / Denominator);
}
