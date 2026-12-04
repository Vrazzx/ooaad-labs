using GameServer.Models;

namespace GameServer.Interfaces;

internal interface ITorpedoLoadoutRule
{
    void Validate(TorpedoLoadout loadout);
}
