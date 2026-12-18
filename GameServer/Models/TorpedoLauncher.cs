using GameServer.Interfaces;

namespace GameServer.Models;

internal sealed class TorpedoLauncher(Ship ship, TorpedoLoadout loadout) : ITorpedoLauncher
{
    private IMagazine _magazine = CreateMagazine(loadout.Ammunition);

    public int Ammunition => _magazine.Ammunition;

    public void Fire(TorpedoField field) => _magazine = _magazine.Fire(this, field);

    private void Launch(TorpedoField field)
    {
        var speed = loadout.TorpedoSpeed;
        var velocity = new Vector(
            (int)Math.Round(speed * Math.Cos(ship.Angle)),
            (int)Math.Round(speed * Math.Sin(ship.Angle)));
        field.Launch(new Torpedo(ship.Id, ship.Location, velocity));
    }

    private static IMagazine CreateMagazine(int ammunition) => ammunition switch
    {
        0 => EmptyMagazine.Instance,
        _ => new LoadedMagazine(ammunition)
    };

    private interface IMagazine
    {
        int Ammunition { get; }
        IMagazine Fire(TorpedoLauncher launcher, TorpedoField field);
    }

    private sealed class LoadedMagazine(int ammunition) : IMagazine
    {
        public int Ammunition { get; } = ammunition;

        public IMagazine Fire(TorpedoLauncher launcher, TorpedoField field)
        {
            launcher.Launch(field);
            return CreateMagazine(Ammunition - 1);
        }
    }

    private sealed class EmptyMagazine : IMagazine
    {
        public static EmptyMagazine Instance { get; } = new();

        public int Ammunition => 0;

        public IMagazine Fire(TorpedoLauncher launcher, TorpedoField field) =>
            throw new InvalidOperationException("The ship has no torpedoes left.");
    }
}
