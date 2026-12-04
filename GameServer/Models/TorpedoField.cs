namespace GameServer.Models;

internal sealed partial class TorpedoField
{
    private readonly Dictionary<Guid, Torpedo> _torpedoes = [];

    public IEnumerable<Torpedo> Objects => _torpedoes.Values;

    public void Launch(Torpedo torpedo) => _torpedoes.Add(torpedo.Id, torpedo);
}
