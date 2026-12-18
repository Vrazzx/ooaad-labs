using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Commands;

public sealed class RegisterIoCDependencySendCommand(IServiceCollection services) : ICommand
{
    public void Execute() => services.AddKeyedSingleton<SendCommandFactory>("Commands.Send",
        (_, _) => (command, receiver) => new SendCommand(command, receiver));
}
