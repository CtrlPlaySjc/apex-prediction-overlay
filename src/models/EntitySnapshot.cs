namespace ApexPredictionOverlay.Models;

public sealed class EntitySnapshot
{
    public DateTime TimestampUtc { get; set; }
    public LocalPlayer LocalPlayer { get; set; } = new();
    public List<PlayerEntity> Players { get; set; } = new();
}