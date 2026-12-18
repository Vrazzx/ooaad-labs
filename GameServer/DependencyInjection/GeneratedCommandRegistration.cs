using GameServer.Commands;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.DependencyInjection;

// Keep the command type on its DI descriptor so later assembly scans can reconsider aliases.
internal sealed class GeneratedCommandRegistration(
    Type command, Func<IServiceProvider, GameCommandFactory> create)
    : ServiceDescriptor(typeof(GameCommandFactory), FullKey(command), (scope, _) => create(scope), ServiceLifetime.Scoped)
{
    internal Type Command { get; } = command;

    internal ServiceDescriptor Alias { get; } = KeyedScoped<GameCommandFactory>(
        ShortKey(command), (scope, _) => scope.GetRequiredKeyedService<GameCommandFactory>(FullKey(command)));

    private static string FullKey(Type type) => $"Commands.{type.FullName!.Replace('.', '_')}";

    private static string ShortKey(Type type) => $"Commands.{type.Name[..^"Command".Length]}";

    internal static HashSet<Type> ResolveAliases(Type[] commands)
    {
        var fullKeys = commands.GroupBy(FullKey, StringComparer.Ordinal).ToArray();
        foreach (var conflict in fullKeys.Where(group => group.Count() > 1))
        {
            throw new InvalidOperationException($"Duplicate command key '{conflict.Key}'.");
        }

        var reserved = fullKeys.Select(group => group.Key).ToHashSet(StringComparer.Ordinal);
        Type[] navigation = [typeof(MoveCommand), typeof(RotateCommand)];
        reserved.UnionWith(navigation.Select(ShortKey));
        var unique = commands.GroupBy(ShortKey, StringComparer.Ordinal)
            .Where(group => group.Count() == 1 && !reserved.Contains(group.Key))
            .Select(group => group.Single());

        return unique.Concat(commands.Intersect(navigation)).ToHashSet();
    }
}
