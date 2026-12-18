using GameServer.Commands;
using GameServer.Interfaces;
using GameServer.Strategies;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class MacroStrategyTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResolvesAMacroFromTheScope(bool empty)
    {
        var calls = new List<int>();
        var gameObject = new Dictionary<string, object>();
        var services = new ServiceCollection();
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Test", empty ? [] : ["First", "Second"]);
        services.AddKeyedScoped<GameCommandFactory>("First", (_, _) => received =>
            new ActionCommand(() => { Assert.Same(gameObject, received); calls.Add(1); }));
        services.AddKeyedScoped<GameCommandFactory>("Second", (_, _) => _ => new ActionCommand(() => calls.Add(2)));
        services.AddKeyedScoped<GameCommandFactory>("Macro.Test", (scope, _) =>
            new CreateMacroCommandStrategy(scope, "Specs.Test").Resolve);
        new RegisterIoCDependencyMacroCommand(services).Execute();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Macro.Test")(gameObject).Execute();
        Assert.Equal(empty ? [] : new[] { 1, 2 }, calls);
    }

    [Fact]
    public void MissingSpecificationFails()
    {
        var services = new ServiceCollection();
        RegisterStep(services);
        new RegisterIoCDependencyMacroCommand(services).Execute();

        AssertResolutionFails(services);
    }

    [Fact]
    public void MissingStepFails()
    {
        var services = new ServiceCollection();
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Test", ["Step"]);
        new RegisterIoCDependencyMacroCommand(services).Execute();

        AssertResolutionFails(services);
    }

    [Fact]
    public void MissingMacroFactoryFails()
    {
        var services = new ServiceCollection();
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Test", ["Step"]);
        RegisterStep(services);

        AssertResolutionFails(services);
    }

    private static void RegisterStep(IServiceCollection services) =>
        services.AddKeyedScoped<GameCommandFactory>("Step", (_, _) => _ => new ActionCommand(() => { }));

    private static void AssertResolutionFails(IServiceCollection services)
    {
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var strategy = new CreateMacroCommandStrategy(scope.ServiceProvider, "Specs.Test");
        Assert.Throws<InvalidOperationException>(() => strategy.Resolve(new Dictionary<string, object>()));
    }
}
