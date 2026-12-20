using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Handlers;

public sealed class AimbotHandler
{
    private readonly BallisticSolver _solver;
    public bool Enabled { get; set; }
    public double Smoothing { get; set; } = 3.5;
    public double Fov { get; set; } = 120;
    public double PredictionMs { get; set; } = 180;

    public AimbotHandler(BallisticSolver solver)
    {
        _solver = solver;
    }

    public void Tick(EntitySnapshot snapshot)
    {
        if (!Enabled || snapshot.Players.Count == 0) return;

        var target = SelectTarget(snapshot);
        if (target is null) return;

        var predicted = _solver.Predict(target.Position, target.Velocity, PredictionMs);
        var delta = ComputeDelta(snapshot.LocalPlayer, predicted);
        ApplyAim(delta, Smoothing);
    }

    private static PlayerEntity? SelectTarget(EntitySnapshot snapshot)
    {
        PlayerEntity? best = null;
        var bestDist = double.MaxValue;
        foreach (var p in snapshot.Players)
        {
            if (!p.IsVisible || p.Health <= 0) continue;
            var d = Vec3.Distance(p.Position, snapshot.LocalPlayer.Position);
            if (d < bestDist) { bestDist = d; best = p; }
        }
        return best;
    }

    private static Vec3 ComputeDelta(LocalPlayer me, Vec3 target)
    {
        var dx = target.X - me.Position.X;
        var dy = target.Y - me.Position.Y;
        var dz = target.Z - me.Position.Z;
        var yaw = Math.Atan2(dy, dx) * 180.0 / Math.PI;
        var pitch = Math.Atan2(dz, Math.Sqrt(dx * dx + dy * dy)) * 180.0 / Math.PI;
        return new Vec3(yaw - me.Yaw, pitch - me.Pitch, 0);
    }

    private static void ApplyAim(Vec3 delta, double smoothing)
    {
        // Hooked into mouse input subsystem elsewhere; stub records delta for the injector.
        _ = delta / Math.Max(1, smoothing);
    }
}