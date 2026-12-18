using System.Reflection;
using GameServer.Interfaces;
using Scriban;

namespace GameServer.Adapters;

public sealed class AdapterBuilder : IAdapterBuilder
{
    private static readonly Template SourceTemplate = Template.Parse("""
        #nullable disable
        namespace GameServer.Adapters.Generated;

        public sealed class {{ name }} : {{ contract }}
        {
            private readonly global::GameServer.Interfaces.IUObject _source;

            public {{ name }}(global::GameServer.Interfaces.IUObject source) =>
                _source = source ?? throw new global::System.ArgumentNullException(nameof(source));
        {{ for member in members }}
            public {{ member.type }} {{ member.name }}
            {
        {{ if member.readable }}        get => ({{ member.type }})_source.GetProperty(nameof({{ member.name }}));
        {{ end }}{{ if member.writable }}        set => _source.SetProperty(nameof({{ member.name }}), value);
        {{ end }}    }
        {{ end }}}
        """);

    private readonly Type _contract;
    private readonly List<PropertyInfo> _properties = [];

    public AdapterBuilder(Type contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        if (!contract.IsInterface || !contract.IsVisible || contract.ContainsGenericParameters)
        {
            throw new ArgumentException("Expected a visible, closed interface.", nameof(contract));
        }

        if (contract.GetInterfaces().Prepend(contract)
            .SelectMany(type => type.GetMethods())
            .Any(method => method.IsAbstract && (method.IsStatic || !method.IsSpecialName ||
                !(method.Name.StartsWith("get_", StringComparison.Ordinal) ||
                  method.Name.StartsWith("set_", StringComparison.Ordinal)))))
        {
            throw new NotSupportedException("The generated adapter supports instance properties.");
        }

        _contract = contract;
    }

    public void AddMember(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);
        if (property.DeclaringType is not { IsInterface: true } owner || !owner.IsAssignableFrom(_contract))
        {
            throw new ArgumentException("The property must belong to the adapter contract.", nameof(property));
        }

        if (property.GetIndexParameters().Length != 0 ||
            (property.GetMethod ?? property.SetMethod)!.IsStatic ||
            property.PropertyType.IsByRef || property.PropertyType.IsByRefLike ||
            property.PropertyType.IsPointer || property.PropertyType.IsFunctionPointer ||
            HasInitSetter(property))
        {
            throw new NotSupportedException($"Unsupported adapter property '{property.Name}'.");
        }

        if (_properties.Any(existing => existing.Name == property.Name && existing.PropertyType != property.PropertyType))
        {
            throw new NotSupportedException($"Conflicting types for adapter property '{property.Name}'.");
        }

        _properties.Add(property);
    }

    public string Build()
    {
        var members = _properties.GroupBy(property => property.Name, StringComparer.Ordinal).Select(group => new
        {
            Name = CSharpTypeName.Identifier(group.Key),
            Type = CSharpTypeName.Format(group.First().PropertyType),
            Readable = group.Any(property => property.GetMethod is { IsPublic: true }),
            Writable = group.Any(property => property.SetMethod is { IsPublic: true })
        }).ToArray();

        return SourceTemplate.Render(new
        {
            Name = _contract.Name.Split('`')[0] + "Adapter",
            Contract = CSharpTypeName.Format(_contract),
            Members = members
        });
    }

    private static bool HasInitSetter(PropertyInfo property) =>
        property.SetMethod?.ReturnParameter.GetRequiredCustomModifiers()
            .Contains(typeof(System.Runtime.CompilerServices.IsExternalInit)) == true;
}
