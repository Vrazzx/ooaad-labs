using GameServer.Actors;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Models;

internal sealed class Game(
    IGameObjectRepository<Ship> ships,
    ActiveOperations operations,
    IEnumerable<IGameTickStep> tickSteps,
    IEnumerable<IGameTickObserver> tickObservers,
    IEnumerable<IGameSnapshotContributor> snapshotContributors,
    IEnumerable<IGameShipRule> shipRules,
    [FromKeyedServices("Actions.Start")] GameCommandFactory start,
    [FromKeyedServices("Actions.Stop")] GameCommandFactory stop)
{
    private long _tick;

    public void AddShip(ShipDefinition definition)
    {
        if (definition.Location.Dimension != 2 || definition.Velocity.Dimension != 2)
        {
            throw new ArgumentException("Expected 2D coordinates.", nameof(definition));
        }

        foreach (var rule in shipRules)
        {
            rule.Validate(definition);
        }

        ships.Add(definition.Id, new Ship(definition));
    }

    public void Start(Guid player, Guid shipId, string operation)
    {
        var ship = OwnedShip(player, shipId);
        ExecuteOperation(start, ship, operation);
        ship.ActiveOperations.Add(operation);
    }

    public void Stop(Guid player, Guid shipId, string operation)
    {
        var ship = OwnedShip(player, shipId);
        ExecuteOperation(stop, ship, operation);
        ship.ActiveOperations.Remove(operation);
    }

    public GameSnapshot Advance()
    {
        foreach (var observer in tickObservers)
        {
            observer.BeforeTick();
        }

        operations.Execute();
        foreach (var step in tickSteps)
        {
            step.Execute();
        }

        foreach (var observer in tickObservers)
        {
            observer.AfterTick();
        }

        _tick++;
        return Snapshot();
    }

    public GameSnapshot Snapshot()
    {
        var snapshot = new GameSnapshot(_tick, ships.Objects.Select(ship => ship.Snapshot()).ToArray());
        foreach (var contributor in snapshotContributors)
        {
            snapshot = contributor.Contribute(snapshot);
        }

        return snapshot;
    }

    internal Ship OwnedShip(Guid player, Guid shipId)
    {
        var ship = ships.Get(shipId);
        if (ship.OwnerId != player)
        {
            throw new UnauthorizedAccessException("The ship belongs to another player.");
        }

        foreach (var rule in shipRules)
        {
            rule.CheckAvailable(ship);
        }

        return ship;
    }

    internal static void ExecuteOperation(GameCommandFactory factory, Ship ship, string operation)
    {
        ship.Properties["Macro"] = $"Macro.{operation}";
        factory(ship.Properties).Execute();
    }
}
