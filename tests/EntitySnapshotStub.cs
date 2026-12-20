using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Tests;

public static class EntitySnapshotStub
{
    public static EntitySnapshot TwoPlayersVisible()
    {
        var snapshot = new EntitySnapshot
        {
            TimestampUtc = DateTime.UtcNow,
            LocalPlayer = new LocalPlayer { Position = new Vec3(0, 0, 0), Yaw = 0, Pitch = 0 }
        };
        snapshot.Players.Add