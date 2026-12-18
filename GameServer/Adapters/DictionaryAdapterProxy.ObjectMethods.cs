namespace GameServer.Adapters;

public partial class DictionaryAdapterProxy
{
    public override string ToString()
    {
        var contracts = GetType().GetInterfaces();
        var contract = contracts.FirstOrDefault(candidate =>
            !contracts.Any(other => other.GetInterfaces().Contains(candidate)));

        return contract is null ? base.ToString()! : $"Adapter<{contract.FullName}>";
    }
}
