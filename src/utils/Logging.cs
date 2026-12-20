using System.Diagnostics;

namespace ApexPredictionOverlay.Utils;

public static class Logging
{
    private static readonly object Gate = new();
    private static readonly string LogPath = Path.Combine("logs", "overlay.log");

    public static void Info(string msg) => Write("INFO", msg);
    public static void Warn(string msg) => Write("WARN", msg);
    public static void Error(string msg) => Write("ERR ", msg);

    private static void Write(string level, string msg)
    {
        lock (Gate)
        {
            Directory.CreateDirectory("logs");
            File.AppendAllText(LogPath, $"[{DateTime.UtcNow:O}] {level} {msg}\n");
        }
        Debug.WriteLine($"[{level}] {msg}");
    }
}