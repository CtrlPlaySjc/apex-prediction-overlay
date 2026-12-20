using System.Text.Json;

namespace ApexPredictionOverlay.Utils;

public static class OffsetLoader
{
    public static Dictionary<string, long> LoadFlat(string path)
    {
        var result = new Dictionary<string, long>();
        using var fs = File.OpenRead(path);
        using var doc = JsonDocument.Parse(fs);
        Flatten(doc.RootElement, "", result);
        return result;
    }

    private static void Flatten(JsonElement el, string prefix, Dictionary<string, long> target)
    {
        switch (el.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var p in el.EnumerateObject())
                    Flatten(p.Value, $"{prefix}{p.Name}.", target);
                break;
            case JsonValueKind.Number:
                target[prefix.TrimEnd('.')] = el.GetInt64();
                break;
        }
    }
}