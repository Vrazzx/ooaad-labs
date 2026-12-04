using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static partial class GameServices
{
    static partial void AddActions(IServiceCollection services)
    {
        services.AddScoped<TorpedoArmory>();
        services.AddScoped<IGameSnapshotContributor>(scope => scope.GetRequiredService<TorpedoArmory>());
    }
}
