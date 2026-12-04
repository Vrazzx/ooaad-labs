using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class TorpedoLauncher(Ship ship, TorpedoLoadout loadout) : IFiringShip
{
    public Guid Id => ship.Id;
    public Vector Location => ship.Location;
    public Angle Angle => ship.Angle;
    public int TorpedoSpeed => loadout.TorpedoSpeed;
    public int Ammunition { get; private set; } = loadout.Ammunition;

    public void SpendTorpedo() => Ammunition--;
}
