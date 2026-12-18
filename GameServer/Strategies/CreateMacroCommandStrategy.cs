using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Strategies;

public sealed class CreateMacroCommandStrategy(IServiceProvider services, string specificationKey)
{
    public ICommand Resolve(IDictionary<string, object> gameObject)
    {
        var specification = services.GetRequiredKeyedService<IReadOnlyList<string>>(specificationKey);
        var commands = specification
            .Select(name => services.GetRequiredKeyedService<GameCommandFactory>(name)(gameObject))
            .ToArray();

        return services.GetRequiredKeyedService<MacroCommandFactory>("Commands.Macro")(commands);
    }
}
