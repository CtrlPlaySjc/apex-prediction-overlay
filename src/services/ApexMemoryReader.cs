using System.Runtime.InteropServices;
using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Services;

public sealed class ApexMemoryReader
{
    private readonly ProcessWatcher _watcher;
    private readonly OffsetsRegistry _offsets;
    private IntPtr _handle;

    public ApexMemoryReader(ProcessWatcher watcher, OffsetsRegistry offsets)
    {
        _watcher = watcher;
        _offsets = offsets;
    }

    public EntitySnapshot ReadSnapshot()
    {
        var snapshot = new EntitySnapshot { TimestampUtc = DateTime.UtcNow };
        if (!_watcher.IsAttached) return snapshot;

        var localPlayer = ReadLocalPlayer();
        snapshot.LocalPlayer = localPlayer;

        foreach (var entry in _offsets.PlayerOffsets)
        {
            var position = ReadVec3(entry.Base + _offsets.VecPosition);
            var health = ReadInt(entry.Base + _offsets.VecHealth);
            if (position is null || health <= 0) continue;
            snapshot.Players.Add(new PlayerEntity
            {
                Name = entry.Name,
                Position = position.Value,
                Health = health,
                IsVisible = ReadByte(entry.Base + _offsets.VecVisCheck) > 0
            });
        }

        return snapshot;
    }

    private LocalPlayer ReadLocalPlayer() => new()
    {
        Position = ReadVec3(_offsets.LocalPlayerBase + _offsets.VecPosition) ?? Vec3.Zero,
        Yaw = ReadFloat(_offsets.LocalPlayerBase + _offsets.VecYaw),
        Pitch = ReadFloat(_offsets.LocalPlayerBase + _offsets.VecPitch)
    };

    private Vec3? ReadVec3(long addr)
    {
        var buf = new byte[12];
        if (!ReadProcessMemory(_handle, (IntPtr)addr, buf, buf.Length, out _)) return null;
        return new Vec3(
            BitConverter.ToSingle(buf, 0),
            BitConverter.ToSingle(buf, 4),
            BitConverter.ToSingle(buf, 8));
    }

    private int ReadInt(long addr) => ReadFloat(addr) is var f ? (int)f : 0;
    private float ReadFloat(long addr)
    {
        var buf = new byte[4];
        if (!ReadProcessMemory(_handle, (IntPtr)addr, buf, buf.Length, out _)) return 0f;
        return BitConverter.ToSingle(buf, 0);
    }
    private byte ReadByte(long addr)
    {
        var buf = new byte[1];
        if (!ReadProcessMemory(_handle, (IntPtr)addr, buf, 1, out _)) return 0;
        return buf[0];
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr baseAddress, byte[] buffer, int size, out IntPtr bytesRead);
}