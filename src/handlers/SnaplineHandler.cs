using System.Windows.Shapes;
using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Handlers;

public sealed class SnaplineHandler
{
    public bool Enabled { get; set; } = true;
    public double OriginX { get; set; } = 960;
    public double OriginY { get; set; } = 1080;

    public void Render(IReadOnlyList<PlayerEntity> players)
    {
        if (!Enabled) return;
        foreach (var p in players)
        {
            if (!p.IsVisible) continue;
            var line = new Line
            {
                X1 = OriginX,
                Y1 = OriginY,
                X2 = OriginX + p.Position.X * 0.1,
                Y2 = OriginY - p.Position.Y * 0.1,
                StrokeThickness = 1,
                Stroke = System.Windows.Media.Brushes.OrangeRed
            };
            _ = line;
        }
    }
}