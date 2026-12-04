using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

public static partial class GameServices
{
    static partial void AddSimulation(IServiceCollection services)
    {
        services.AddScoped<TorpedoField>();
        services.AddScoped<AdvanceTorpedoesCommand>();
        services.AddScoped<IGameTickStep>(scope => scope.GetRequiredService<AdvanceTorpedoesCommand>());
        services.AddScoped<IGameSnapshotContributor>(scope => scope.GetRequiredService<AdvanceTorpedoesCommand>());
    }
}
