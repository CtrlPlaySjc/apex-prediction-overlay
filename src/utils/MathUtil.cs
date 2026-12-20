namespace ApexPredictionOverlay.Utils;

public static class MathUtil
{
    public static double Clamp(double value, double min, double max) =>
        value < min ? min : value > max ? max : value;

    public static double Deg2Rad(double deg) => deg * Math.PI / 180.0;
    public static double Rad2Deg(double rad) => rad * 180.0 / Math.PI;

    public static double Lerp(double a, double b, double t) => a + (b - a) * t;

    public static double NormalizeAngle(double deg)
    {
        while (deg > 180) deg -= 360;
        while (deg < -180) deg += 360;
        return deg;
    }
}