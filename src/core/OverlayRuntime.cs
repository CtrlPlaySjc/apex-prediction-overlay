using System.Diagnostics;
using ApexPredictionOverlay.Handlers;
using ApexPredictionOverlay.Services;
using Microsoft.Extensions.Logging;

namespace ApexPredictionOverlay.Core;

public sealed class OverlayRuntime
{
    private readonly ProcessWatcher _watcher;
    private readonly ApexMemoryReader _memory;
    private readonly EntitySnapshotCache _cache;
    private readonly EspRenderer _esp;
    private readonly AimbotHandler _aimbot;
    private readonly SnaplineHandler _snaplines;
    private readonly ILogger<OverlayRuntime> _log;

    private CancellationTokenSource? _cts;
    private Task? _loop;

    public OverlayRuntime(
        ProcessWatcher watcher,
        ApexMemoryReader memory,
        EntitySnapshotCache cache,
        EspRenderer esp,
        AimbotHandler aimbot,
        SnaplineHandler snaplines,
        ILogger<OverlayRuntime> log)
    {
        _watcher = watcher;
        _memory = memory;
        _cache = cache;
        _esp = esp;
        _aimbot = aimbot;
        _snaplines = snaplines;
        _log = log;
    }

    public bool IsRunning => _loop is { IsCompleted: false };

    public void Start()
    {
        if (IsRunning) return;
        _cts = new CancellationTokenSource();
        _watcher.Attach();
        _loop = Task.Run(() => TickAsync(_cts.Token));
        _log.LogInformation("overlay runtime started, target={Target}", _watcher.ProcessName);
    }

    public void Stop()
    {
        _cts?.Cancel();
        try { _loop?.Wait(TimeSpan.FromSeconds(2)); } catch { }
        _watcher.Detach();
        _log.LogInformation("overlay runtime stopped");
    }

    private async Task TickAsync(CancellationToken token)
    {
        var sw = Stopwatch.StartNew();
        while (!token.IsCancellationRequested)
        {
            if (!_watcher.IsAttached)
            {
                await Task.Delay(250, token);
                continue;
            }

            var snapshot = _memory.ReadSnapshot();
            _cache.Swap(snapshot);

            _snaplines.Render(snapshot.Players);
            _esp.Render(snapshot.Players);
            _aimbot.Tick(snapshot);

            var targetMs = 1000.0 / 144.0;
            var delay = Math.Max(0, targetMs - sw.Elapsed.TotalMilliseconds);
            sw.Restart();
            await Task.Delay((int)delay, token);
        }
    }
}