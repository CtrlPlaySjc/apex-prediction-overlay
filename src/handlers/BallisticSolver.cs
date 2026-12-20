using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Handlers;

public sealed class BallisticSolver
{
    public Vec3 Predict(Vec3 position, Vec3 velocity, double horizonMs)
    {
        var t = horizonMs / 1000.0;
        return position + velocity * t;
    }
}