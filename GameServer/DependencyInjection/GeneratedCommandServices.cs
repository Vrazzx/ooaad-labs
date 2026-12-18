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
        var registrations = assemblies.Distinct().SelectMany(assembly => assembly.GetExportedTypes())
            .Where(IsCommand)
            .SelectMany(command => command.GetConstructors().Where(IsAdapterConstructor))
            .GroupBy(constructor => constructor.DeclaringType!.Name, StringComparer.Ordinal);

        var register = typeof(GeneratedCommandServices).GetMethod(nameof(Register), BindingFlags.Static | BindingFlags.NonPublic)!;
        foreach (var group in registrations)
        {
            var useShortKey = group.Select(constructor => constructor.DeclaringType).Distinct().Count() == 1;
            foreach (var constructors in group.GroupBy(constructor => constructor.DeclaringType))
            {
                var constructor = constructors.Single();
                var contract = constructor.GetParameters()[0].ParameterType;
                register.MakeGenericMethod(contract).Invoke(null, [services, constructor, useShortKey]);
            }
        }

        return services;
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

    private static void Register<TContract>(IServiceCollection services, ConstructorInfo constructor, bool useShortKey)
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

        var fullKey = $"Commands.{command.FullName!.Replace('.', '_')}";
        var shortKeys = Enumerable.Repeat(command, 1)
            .Where(_ => useShortKey)
            .Select(type => $"Commands.{type.Name[..^"Command".Length]}");
        foreach (var key in shortKeys.Prepend(fullKey))
        {
            RegisterCommand(key);
        }

        void RegisterCommand(string key) =>
            services.AddKeyedScoped<GameCommandFactory>(key, (scope, _) =>
                properties => createCommand(scope.GetRequiredKeyedService<ObjectAdapterFactory<TContract>>(adapterKey)(properties)));
    }
}
