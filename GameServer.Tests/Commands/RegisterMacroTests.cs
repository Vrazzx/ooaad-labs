using GameServer.Commands;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RegisterMacroTests
{
    [Fact]
    public void RegisteredFactoryReturnsAMacroForTheProvidedCommands()
    {
        var services = new ServiceCollection();
        new RegisterIoCDependencyMacroCommand(services).Execute();
        using var provider = services.BuildServiceProvider();
        var called = false;
        var factory = provider.GetRequiredKeyedService<MacroCommandFactory>("Commands.Macro");
        var macro = Assert.IsType<MacroCommand>(factory([new ActionCommand(() => called = true)]));
        macro.Execute();
        Assert.True(called);
    }
}
