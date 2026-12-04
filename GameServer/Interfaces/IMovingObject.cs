using GameServer.Models;

namespace GameServer.Interfaces;

public interface IMovingObject
{
    Vector Location { get; set; }
    Vector Velocity { get; }
}
