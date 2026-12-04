using GameServer.Models;

namespace GameServer.Interfaces;

internal interface IGameSnapshotContributor
{
    GameSnapshot Contribute(GameSnapshot snapshot);
}
