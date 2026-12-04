using GameServer.Commands;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GameServer.Tests.Commands;

public sealed class RegisterNamedMacrosTests
{
    [Fact]
    public void MoveAndRotateReadTheirOwnSpecifications()
    {
        var calls = new List<string>();
        var services = new ServiceCollection();
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Move", ["MoveStep"]);
        services.AddKeyedSingleton<IReadOnlyList<string>>("Specs.Rotate", ["RotateStep"]);
        services.AddKeyedScoped<GameCommandFactory>("MoveStep",
            (_, _) => _ => new ActionCommand(() => calls.Add("move")));
        services.AddKeyedScoped<GameCommandFactory>("RotateStep",
            (_, _) => _ => new ActionCommand(() => calls.Add("rotate")));
        new RegisterIoCDependencyMacroCommand(services).Execute();
        new RegisterIoCDependencyMacroMoveRotate(services).Execute();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var gameObject = new Dictionary<string, object>();

        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Macro.Move")(gameObject).Execute();
        scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>("Macro.Rotate")(gameObject).Execute();
        Assert.Equal(new[] { "move", "rotate" }, calls);
    }
}
