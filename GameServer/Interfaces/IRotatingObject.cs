using GameServer.Models;

namespace GameServer.Interfaces;

public interface IRotatingObject
{
    Angle Angle { get; set; }
    Angle AngularVelocity { get; }
}
