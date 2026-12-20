using ApexPredictionOverlay.Core;
using ApexPredictionOverlay.Handlers;
using ApexPredictionOverlay.Ipc;
using ApexPredictionOverlay.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ApexPredictionOverlay.Bootstrap;

public static class DependencyGraph
{
    public static void Configure(IServiceCollection services)
    {
        services.AddSingleton<OverlayShell>();
        services.AddSingleton<OverlayWindow>();

        services.AddSingleton<ProcessWatcher>();
        services.AddSingleton<ApexMemoryReader>();
        services.AddSingleton<OffsetsRegistry>();
        services.AddSingleton<EntitySnapshotCache>();

        services.AddSingleton<AimPredictionEngine>();
        services.AddSingleton<PlayerTracker>();
        services.AddSingleton<BallisticSolver>();

        services.AddSingleton<EspRenderer>();
        services.AddSingleton<AimbotHandler>();
        services.AddSingleton<SnaplineHandler>();

        services.AddSingleton<HotkeyListener>();
        services.AddSingleton<OverlayIpcBus>();

        services.AddSingleton<OverlayRuntime>();
    }
}