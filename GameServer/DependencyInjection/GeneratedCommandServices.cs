using System.Linq.Expressions;
using System.Reflection;
using GameServer.Adapters;
using GameServer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameServer.DependencyInjection;

public static partial class GeneratedCommandServices
{
    public static IServiceCollection AddGeneratedGameCommands(this IServiceCollection services, params Assembly[] assemblies)
    {
        var existing = services.OfType<GeneratedCommandRegistration>().ToArray();
        var constructors = assemblies.Distinct().SelectMany(assembly => assembly.GetExportedTypes())
            .Where(IsCommand)
            .Distinct()
            .Except(existing.Select(entry => entry.Command))
            .SelectMany(command => command.GetConstructors().Where(IsAdapterConstructor))
            .GroupBy(constructor => constructor.DeclaringType!)
            .Select(SelectConstructor)
            .ToArray();

        var commands = existing.Select(entry => entry.Command)
            .Concat(constructors.Select(constructor => constructor.DeclaringType!)).ToArray();
        var aliases = GeneratedCommandRegistration.ResolveAliases(commands);
        var register = typeof(GeneratedCommandServices).GetMethod(nameof(Register), BindingFlags.Static | BindingFlags.NonPublic)!;
        foreach (var constructor in constructors)
        {
            var contract = constructor.GetParameters()[0].ParameterType;
            register.MakeGenericMethod(contract).Invoke(null, [services, constructor]);
        }

        foreach (var entry in existing.Where(entry => !aliases.Contains(entry.Command)))
        {
            services.Remove(entry.Alias);
        }

        aliases.ExceptWith(existing.Select(entry => entry.Command));
        foreach (var entry in services.OfType<GeneratedCommandRegistration>()
                     .Where(entry => aliases.Contains(entry.Command)).ToArray())
        {
            services.Add(entry.Alias);
        }

        return services;
    }

    private static ConstructorInfo SelectConstructor(IGrouping<Type, ConstructorInfo> candidates)
    {
        var constructors = candidates.ToArray();
        var signatures = constructors.Select(constructor => constructor.GetParameters()[0].ParameterType.FullName)
            .Order(StringComparer.Ordinal);
        return constructors switch
        {
            [var constructor] => constructor,
            _ => throw new InvalidOperationException(
                $"Ambiguous constructors for '{candidates.Key.FullName}': {string.Join(", ", signatures)}.")
        };
    }

    private static bool IsCommand(Type type) =>
        type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters && typeof(ICommand).IsAssignableFrom(type) &&
        type.Name.EndsWith("Command", StringComparison.Ordinal);

    private static bool IsAdapterConstructor(ConstructorInfo constructor) =>
        constructor.GetParameters() is [{ ParameterType: var contract }] &&
        contract.IsInterface && contract.IsVisible &&
        contract.GetInterfaces().Prepend(contract).All(type => type.GetMethods().All(IsPropertyAccessor)) &&
        Properties(contract).Any();

    private static bool IsPropertyAccessor(MethodInfo method) =>
        !method.IsStatic && method.IsSpecialName &&
        ((method.Name.StartsWith("get_", StringComparison.Ordinal) && method.GetParameters().Length == 0) ||
         (method.Name.StartsWith("set_", StringComparison.Ordinal) && method.GetParameters().Length == 1));

    private static IEnumerable<PropertyInfo> Properties(Type contract) =>
        contract.GetInterfaces().Prepend(contract).SelectMany(type => type.GetProperties());

    private static void Register<TContract>(IServiceCollection services, ConstructorInfo constructor)
        where TContract : class
    {
        var contract = typeof(TContract);
        var command = constructor.DeclaringType!;
        var adapterKey = $"Adapters.{contract.Name}";
        var parameter = Expression.Parameter(contract);
        var createCommand = Expression.Lambda<Func<TContract, ICommand>>(
            Expression.New(constructor, parameter), parameter).Compile();

        services.TryAddKeyedScoped<ObjectAdapterFactory<TContract>>(adapterKey,
            (scope, _) => properties => DictionaryAdapterProxy.Create<TContract>(properties, scope));
        services.TryAddKeyedScoped<ObjectAdapterFactory<TContract>>(
            $"Adapters.{contract.FullName!.Replace('.', '_')}Adapter",
            (scope, _) => scope.GetRequiredKeyedService<ObjectAdapterFactory<TContract>>(adapterKey));

        services.Add(new GeneratedCommandRegistration(command, scope =>
            properties => createCommand(scope.GetRequiredKeyedService<ObjectAdapterFactory<TContract>>(adapterKey)(properties))));
    }
}
