using GameServer.Models;

namespace GameServer.Interfaces;

internal interface IFiringShip
{
    Guid Id { get; }
    Vector Location { get; }
    Angle Angle { get; }
    int Ammunition { get; }
    int TorpedoSpeed { get; }
    void SpendTorpedo();
}
