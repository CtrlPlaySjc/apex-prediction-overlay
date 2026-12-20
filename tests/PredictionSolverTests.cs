using ApexPredictionOverlay.Handlers;
using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Tests;

public sealed class PredictionSolverTests
{
    [Fact]
    public void Predicts_Forward_Motion_Linearly()
    {
        var solver = new BallisticSolver();
        var pos = new Vec3(0, 0, 0);
        var vel = new Vec3(100, 0, 0);

        var predicted = solver.Predict(pos, vel, 500);

        Assert.Equal(50f, predicted.X, 2);
        Assert.Equal(0f, predicted.Y, 2);
    }

    [Fact]
    public void Predicts_Negative_Horizon_Returns_Origin()
    {
        var solver = new BallisticSolver();
        var pos = new Vec3(10, 20, 30);
        var predicted = solver.Predict(pos, new Vec3(5, 5, 5), 0);
        Assert.Equal(pos, predicted);
    }

    [Fact]
    public void Distance_Computes_Euclidean()
    {
        var a = new Vec3(0, 0, 0);
        var b = new Vec3(3, 4, 0);
        Assert.Equal(5.0, Vec3.Distance(a, b), 6);
    }

    private static class Assert
    {
        public static void Equal(double expected, double actual, int precision) =>
            Xunit.Assert.Equal(expected, actual, precision);
        public static void Equal(Vec3 expected, Vec3 actual) =>
            Xunit.Assert.Equal(expected, actual);
    }
}