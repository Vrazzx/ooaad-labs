using GameServer.Commands;
using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class TorpedoArmory(TorpedoField field, IEnumerable<ITorpedoLoadoutRule> rules) : IGameSnapshotContributor
{
    private readonly Dictionary<Guid, TorpedoLauncher> _launchers = [];

    public void Validate(TorpedoLoadout loadout)
    {
        ArgumentNullException.ThrowIfNull(loadout);
        foreach (var rule in rules)
        {
            rule.Validate(loadout);
        }
    }

    public void Mount(Ship ship, TorpedoLoadout loadout) =>
        _launchers.Add(ship.Id, new TorpedoLauncher(ship, loadout));

    public void Fire(Ship ship)
    {
        if (!_launchers.TryGetValue(ship.Id, out var launcher))
        {
            throw new InvalidOperationException("The ship has no torpedo launcher.");
        }

        new FireCommand(launcher, field).Execute();
    }

    public GameSnapshot Contribute(GameSnapshot snapshot) => snapshot with
    {
        Ships = snapshot.Ships.Select(ship => ship with
        {
            Ammunition = _launchers.GetValueOrDefault(ship.Id)?.Ammunition ?? 0
        }).ToArray()
    };
}
