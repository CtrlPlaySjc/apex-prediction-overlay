namespace ApexPredictionOverlay.Models;

public readonly record struct Vec3(float X, float Y, float Z)
{
    public static Vec3 Zero => new(0, 0, 0);

    public static double Distance(Vec3 a, Vec3 b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        var dz = a.Z - b.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public static Vec3 operator +(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vec3 operator -(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vec3 operator *(Vec3 a, double s) => new((float)(a.X * s), (float)(a.Y * s), (float)(a.Z * s));
    public static Vec3 operator /(Vec3 a, double s) => new((float)(a.X / s), (float)(a.Y / s), (float)(a.Z / s));
}