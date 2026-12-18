namespace GameServer.Models;

internal readonly record struct OperationKey(Guid ObjectId, string Macro)
{
    internal static OperationKey FromOrder(IDictionary<string, object> order) =>
        new((Guid)order["ObjectId"], (string)order["Macro"]);
}
