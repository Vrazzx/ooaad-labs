using GameServer.Commands;
using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class TorpedoArmory(TorpedoField field, IEnumerable<ITorpedoLoadoutRule> rules) : IGameSnapshotContributor
{
    private readonly Dictionary<Guid, ITorpedoLauncher> _launchers = [];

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

    public void Fire(Ship ship) => new FireCommand(LauncherFor(ship.Id), field).Execute();

    private ITorpedoLauncher LauncherFor(Guid shipId) =>
        _launchers.GetValueOrDefault(shipId, UnarmedShip.Instance);

    public GameSnapshot Contribute(GameSnapshot snapshot) => snapshot with
    {
        Ships = snapshot.Ships.Select(ship => ship with
        {
            Ammunition = LauncherFor(ship.Id).Ammunition
        }).ToArray()
    };

    private sealed class UnarmedShip : ITorpedoLauncher
    {
        public static UnarmedShip Instance { get; } = new();

        public int Ammunition => 0;

        public void Fire(TorpedoField field) =>
            throw new InvalidOperationException("The ship has no torpedo launcher.");
    }
}
