using GameServer.Interfaces;
using GameServer.Models;

namespace GameServer.Commands;

internal sealed class FireCommand(ITorpedoLauncher launcher, TorpedoField torpedoes) : ICommand
{
    public void Execute() => launcher.Fire(torpedoes);
}
