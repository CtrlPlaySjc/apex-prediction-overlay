using System.Text.Json;

namespace ApexPredictionOverlay.Services;

public sealed class OffsetsRegistry
{
    public long LocalPlayerBase { get; private set; }
    public long VecPosition { get; private set; }
    public long VecHealth { get; private set; }
    public long VecYaw { get; private set; }
    public long VecPitch { get; private set; }
    public long VecVisCheck { get; private set; }
    public List<PlayerOffsetEntry> PlayerOffsets { get; } = new();

    public void Load(string path)
    {
        using var fs = File.OpenRead(path);
        using var doc = JsonDocument.Parse(fs);
        var root = doc.RootElement;

        LocalPlayerBase = root.GetProperty("local_player").GetInt64();
        VecPosition = root.GetProperty("vec_position").GetInt64();
        VecHealth = root.GetProperty("vec_health").GetInt64();
        VecYaw = root.GetProperty("vec_yaw").GetInt64();
        VecPitch = root.GetProperty("vec_pitch").GetInt64();
        VecVisCheck = root.GetProperty("vec_vis_check").GetInt64();

        PlayerOffsets.Clear();
        foreach (var p in root.GetProperty("players").EnumerateArray())
        {
            PlayerOffsets.Add(new PlayerOffsetEntry
            {
                Base = p.GetProperty("base").GetInt64(),
                Name = p.GetProperty("name").GetString() ?? "unknown"
            });
        }
    }
}

public sealed class PlayerOffsetEntry
{
    public long Base { get; init; }
    public string Name { get; init; } = "";
}