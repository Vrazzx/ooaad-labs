using GameServer.Models;

namespace GameServer.Interfaces;

internal interface ITorpedoLauncher
{
    int Ammunition { get; }
    void Fire(TorpedoField field);
}
