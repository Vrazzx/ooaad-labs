using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Actors;

public sealed partial class GameSession
{
    public Task AddArmedShipAsync(ShipDefinition ship, TorpedoLoadout loadout, CancellationToken cancellationToken = default) =>
        SendAsync(() =>
        {
            var armory = _services.GetRequiredService<TorpedoArmory>();
            armory.Validate(loadout);
            _game.AddShip(ship);
            armory.Mount(_game.OwnedShip(ship.OwnerId, ship.Id), loadout);
        }, cancellationToken);

    public Task FireAsync(Guid player, Guid ship, CancellationToken cancellationToken = default) =>
        SendAsync(() => _services.GetRequiredService<TorpedoArmory>().Fire(_game.OwnedShip(player, ship)), cancellationToken);
}
