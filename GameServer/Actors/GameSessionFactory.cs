using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Actors;

public sealed class GameSessionFactory(IServiceScopeFactory scopes)
{
    public async ValueTask<GameSession> CreateAsync()
    {
        var scope = scopes.CreateAsyncScope();
        try
        {
            return new GameSession(scope.ServiceProvider.GetRequiredService<Game>(), scope);
        }
        catch
        {
            await scope.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }
}
