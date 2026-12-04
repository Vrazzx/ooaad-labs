using GameServer.Models;

namespace GameServer.Interfaces;

internal interface IGameShipRule
{
    void Validate(ShipDefinition definition);
    void CheckAvailable(Ship ship);
}
