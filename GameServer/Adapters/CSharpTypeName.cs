namespace GameServer.Adapters;

internal static class CSharpTypeName
{
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const",
        "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit",
        "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in",
        "int", "interface", "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator",
        "out", "override", "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte",
        "sealed", "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw",
        "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void",
        "volatile", "while"
    };

    internal static string Identifier(string name) => Keywords.Contains(name) ? $"@{name}" : name;

    internal static string Format(Type type) => type switch
    {
        { IsArray: true } array => FormatArray(array),
        _ => FormatNamedType(type, type.GetGenericArguments())
    };

    private static string FormatArray(Type type) =>
        $"{Format(type.GetElementType()!)}[{new string(',', type.GetArrayRank() - 1)}]";

    private static string FormatNamedType(Type type, Type[] arguments)
    {
        var declaringType = type.DeclaringType;
        var outerCount = declaringType?.GetGenericArguments().Length ?? 0;
        var prefix = declaringType is not null
            ? $"{FormatNamedType(declaringType, arguments[..outerCount])}."
            : type.Namespace is { Length: > 0 } ns
                ? $"global::{string.Join(".", ns.Split('.').Select(Identifier))}."
                : "global::";
        var name = Identifier(type.Name.Split('`')[0]);
        var ownArguments = arguments[outerCount..];
        return ownArguments.Length == 0
            ? prefix + name
            : $"{prefix}{name}<{string.Join(", ", ownArguments.Select(Format))}>";
    }
}
