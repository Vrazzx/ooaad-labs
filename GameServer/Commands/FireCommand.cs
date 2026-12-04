using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Commands;

internal sealed class FireCommand(IFiringShip ship, IGameObjectRepository<Torpedo> torpedoes) : ICommand
{
    public void Execute()
    {
        if (ship.Ammunition == 0)
        {
            throw new InvalidOperationException("The ship has no torpedoes left.");
        }

        var speed = ship.TorpedoSpeed;
        var velocity = new Vector(
            (int)Math.Round(speed * Math.Cos(ship.Angle)),
            (int)Math.Round(speed * Math.Sin(ship.Angle)));
        var torpedo = new Torpedo(ship.Id, ship.Location, velocity);
        torpedoes.Add(torpedo.Id, torpedo);
        ship.SpendTorpedo();
    }
}
