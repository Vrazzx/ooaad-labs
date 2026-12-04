using GameServer.Commands;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RegisterInjectableTests
{
    [Theory]
    [InlineData("Commands.CommandInjectable")]
    [InlineData("Commands.CommadInjectable")]
    public void ResolvesAllThreeCommandContracts(string key)
    {
        var services = new ServiceCollection();
        new RegisterDependencyCommandInjectableCommand(services).Execute();
        using var provider = services.BuildServiceProvider();
        Assert.IsType<CommandInjectableCommand>(provider.GetRequiredKeyedService<ICommand>(key));
        Assert.IsType<CommandInjectableCommand>(provider.GetRequiredKeyedService<ICommandInjectable>(key));
        Assert.NotNull(provider.GetRequiredKeyedService<CommandInjectableCommand>(key));
    }
}
