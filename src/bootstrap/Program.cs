using System;
using System.Threading;
using System.Windows;
using ApexPredictionOverlay.Bootstrap;
using Microsoft.Extensions.DependencyInjection;

namespace ApexPredictionOverlay;

internal static class Program
{
    private const string MutexName = "Global\\ApexPredictionOverlay_SingleInstance";

    [STAThread]
    private static int Main(string[] args)
    {
        using var mutex = new Mutex(true, MutexName, out bool isFirst);
        if (!isFirst)
        {
            return 1;
        }

        var services = new ServiceCollection();
        DependencyGraph.Configure(services);

        using var provider = services.BuildServiceProvider();
        var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/ApexPredictionOverlay;component/shared/theme.xaml")
        });

        var shell = provider.GetRequiredService<OverlayShell>();
        return app.Run(shell);
    }
}