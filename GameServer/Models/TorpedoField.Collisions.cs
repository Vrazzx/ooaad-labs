namespace GameServer.Models;

internal sealed partial class TorpedoField
{
    public bool Contains(Guid id) => _torpedoes.ContainsKey(id);
    public void Remove(Guid id) => _torpedoes.Remove(id);
}
