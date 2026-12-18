namespace GameServer.Models;

public sealed class TorpedoLoadout
{
    public TorpedoLoadout(int ammunition, int torpedoSpeed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ammunition);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(torpedoSpeed);
        Ammunition = ammunition;
        TorpedoSpeed = torpedoSpeed;
    }

    public int Ammunition { get; }
    public int TorpedoSpeed { get; }
}
