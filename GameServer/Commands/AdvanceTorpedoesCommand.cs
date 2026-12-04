using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Commands;

internal sealed class AdvanceTorpedoesCommand(TorpedoField field) : IGameTickStep, IGameSnapshotContributor
{
    public void Execute()
    {
        foreach (var torpedo in field.Objects)
        {
            new MoveCommand(torpedo).Execute();
        }
    }

    public GameSnapshot Contribute(GameSnapshot snapshot) =>
        snapshot with { Torpedoes = field.Objects.Select(torpedo => torpedo.Snapshot()).ToArray() };
}
