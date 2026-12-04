using System.Text.Json;

namespace GameServer.Models.Collisions;

public sealed partial class CollisionTable
{
    public void Save(Stream target) => JsonSerializer.Serialize(target, _data);

    public static CollisionTable Load(Stream source) => new(
        JsonSerializer.Deserialize<CollisionTableData>(source) ?? throw new InvalidDataException("Empty collision table."));
}
