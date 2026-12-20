using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Handlers;

public sealed class PlayerTracker
{
    private readonly Dictionary<string, Vec3> _lastPosition = new();
    private readonly Dictionary<string, DateTime> _lastSeen = new();

    public void Update(EntitySnapshot snapshot)
    {
        foreach (var p in snapshot.Players)
        {
            if (_lastPosition.TryGetValue(p.Name, out var prev))
            {
                var dt = (snapshot.TimestampUtc - _lastSeen[p.Name]).TotalSeconds;
                if (dt > 0) p.Velocity = (p.Position - prev) / dt;
            }
            _lastPosition[p.Name] = p.Position;
            _lastSeen[p.Name] = snapshot.TimestampUtc;
        }
    }
}