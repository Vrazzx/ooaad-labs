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
        {{ for accessor in member.accessors }}        {{ accessor }}
        {{ end }}    }
        {{ end }}}
        """);

    private readonly Type _contract;
    private readonly List<PropertyInfo> _properties = [];

    public AdapterBuilder(Type contract)
    {
        _contract = RequirePropertyContract(AdapterContract.RequireVisibleClosedInterface(contract, nameof(contract)));
    }

    public void AddMember(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);
        _properties.Add(RequireCompatibleMember(RequireSupportedMember(RequireDeclaredMember(property))));
    }

    private static Type RequirePropertyContract(Type contract) => contract switch
    {
        var type when type.GetInterfaces().Prepend(type).SelectMany(part => part.GetMethods())
            .All(method => !method.IsAbstract || AdapterContract.IsInstancePropertyAccessor(method)) => type,
        _ => throw new NotSupportedException("The generated adapter supports instance properties.")
    };

    private PropertyInfo RequireDeclaredMember(PropertyInfo property) => property.DeclaringType switch
    {
        { IsInterface: true } owner when owner.IsAssignableFrom(_contract) => property,
        _ => throw new ArgumentException("The property must belong to the adapter contract.", nameof(property))
    };

    private static PropertyInfo RequireSupportedMember(PropertyInfo property) => property switch
    {
        var member when AdapterContract.HasSupportedPropertySignature(member)
            && (member.GetMethod ?? member.SetMethod) is { IsStatic: false } => member,
        _ => throw new NotSupportedException($"Unsupported adapter property '{property.Name}'.")
    };

    private PropertyInfo RequireCompatibleMember(PropertyInfo property) => _properties
        .Find(existing => existing.Name == property.Name && existing.PropertyType != property.PropertyType) switch
    {
        null => property,
        _ => throw new NotSupportedException($"Conflicting types for adapter property '{property.Name}'.")
    };

    public string Build()
    {
        var members = _properties.GroupBy(property => property.Name, StringComparer.Ordinal).Select(group =>
        {
            var name = CSharpTypeName.Identifier(group.Key);
            var type = CSharpTypeName.Format(group.First().PropertyType);
            var getters = group.Where(property => property.GetMethod is { IsPublic: true }).Take(1)
                .Select(_ => $"get => ({type})_source.GetProperty(nameof({name}));");
            var setters = group.Where(property => property.SetMethod is { IsPublic: true }).Take(1)
                .Select(_ => $"set => _source.SetProperty(nameof({name}), value);");
            return new { Name = name, Type = type, Accessors = getters.Concat(setters).ToArray() };
        }).ToArray();

        return SourceTemplate.Render(new
        {
            Name = _contract.Name.Split('`')[0] + "Adapter",
            Contract = CSharpTypeName.Format(_contract),
            Members = members
        });
    }
}
