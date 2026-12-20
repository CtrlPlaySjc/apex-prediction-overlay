using System.Windows;
using ApexPredictionOverlay.Core;
using ApexPredictionOverlay.Services;

namespace ApexPredictionOverlay.Bootstrap;

public sealed class OverlayShell : Window
{
    private readonly OverlayRuntime _runtime;
    private readonly OverlayWindow _overlay;

    public OverlayShell(OverlayRuntime runtime, OverlayWindow overlay)
    {
        _runtime = runtime;
        _overlay = overlay;
        Title = "Apex Prediction Overlay";
        Width = 420;
        Height = 240;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _overlay.Show();
        _runtime.Start();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _runtime.Stop();
        _overlay.Close();
    }
}