using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Tests.Actors;

internal sealed class NavigationFixture : IMovingObject, IRotatingObject
{
    public Vector Location { get; set; } = new(12, 5);
    public Vector Velocity { get; } = new(-4, 1);
    public Angle Angle { get; set; } = new(1, 8);
    public Angle AngularVelocity { get; } = new(1, 8);

    public IServiceCollection Services() => new ServiceCollection()
        .AddNavigation()
        .AddKeyedScoped<ObjectAdapterFactory<IMovingObject>>("Adapters.IMovingObject", (_, _) => _ => this)
        .AddKeyedScoped<ObjectAdapterFactory<IRotatingObject>>("Adapters.IRotatingObject", (_, _) => _ => this);

    public static IDictionary<string, object> Order(Guid id, string macro) => new Dictionary<string, object>
    {
        ["ObjectId"] = id,
        ["Macro"] = macro
    };
}
