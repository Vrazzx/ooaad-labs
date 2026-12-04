using System.Threading.Channels;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Actors;

public sealed class GameSession : IAsyncDisposable
{
    private readonly Channel<Action> _mailbox = Channel.CreateBounded<Action>(
        new BoundedChannelOptions(64) { SingleReader = true });
    private readonly Game _game;
    private readonly Task _loop;

    internal GameSession(Game game, AsyncServiceScope scope)
    {
        _game = game;
        _loop = RunAsync(scope);
    }

    public Task AddShipAsync(ShipDefinition ship, CancellationToken cancellationToken = default) =>
        SendAsync(() => _game.AddShip(ship), cancellationToken);

    public Task AddArmedShipAsync(ShipDefinition ship, TorpedoLoadout loadout, CancellationToken cancellationToken = default) =>
        SendAsync(() => _game.AddArmedShip(ship, loadout), cancellationToken);

    public Task FireAsync(Guid player, Guid ship, CancellationToken cancellationToken = default) =>
        SendAsync(() => _game.Fire(player, ship), cancellationToken);

    public Task StartAsync(Guid player, Guid ship, string operation, CancellationToken cancellationToken = default) =>
        SendAsync(() => _game.Start(player, ship, operation), cancellationToken);

    public Task StopAsync(Guid player, Guid ship, string operation, CancellationToken cancellationToken = default) =>
        SendAsync(() => _game.Stop(player, ship, operation), cancellationToken);

    public Task<GameSnapshot> TickAsync(CancellationToken cancellationToken = default) =>
        SendAsync(_game.Advance, cancellationToken);

    public Task<GameSnapshot> ReadAsync(CancellationToken cancellationToken = default) =>
        SendAsync(_game.Snapshot, cancellationToken);

    public ValueTask DisposeAsync()
    {
        _mailbox.Writer.TryComplete();
        return new ValueTask(_loop);
    }

    private Task SendAsync(Action action, CancellationToken cancellationToken) =>
        SendAsync(() =>
        {
            action();
            return true;
        }, cancellationToken);

    private async Task<T> SendAsync<T>(Func<T> action, CancellationToken cancellationToken)
    {
        var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        await _mailbox.Writer.WriteAsync(() =>
        {
            try
            {
                result.SetResult(action());
            }
            catch (Exception error)
            {
                result.SetException(error);
            }
        }, cancellationToken).ConfigureAwait(false);

        return await result.Task.ConfigureAwait(false);
    }

    private async Task RunAsync(AsyncServiceScope scope)
    {
        await using var lifetime = scope.ConfigureAwait(false);
        await foreach (var message in _mailbox.Reader.ReadAllAsync().ConfigureAwait(false))
        {
            message();
        }
    }
}
