namespace ApexPredictionOverlay.Models;

public sealed class PlayerEntity
{
    public string Name { get; set; } = "";
    public Vec3 Position { get; set; }
    public Vec3 Velocity { get; set; }
    public int Health { get; set; }
    public bool IsVisible { get; set; }
    public bool IsTeammate { get; set; }
}