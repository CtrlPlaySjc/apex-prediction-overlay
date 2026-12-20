using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Handlers;

public sealed class EspRenderer
{
    private readonly Canvas _canvas = new();
    private readonly Dictionary<string, Rectangle> _boxes = new();
    private readonly Dictionary<string, Line> _snaplines = new();

    public bool Enabled { get; set; } = true;

    public void Render(IReadOnlyList<PlayerEntity> players)
    {
        if (!Enabled) return;
        foreach (var p in players)
        {
            var screen = WorldToScreen(p.Position);
            if (screen is null) continue;
            if (!_boxes.TryGetValue(p.Name, out var box))
            {
                box = new Rectangle
                {
                    Stroke = new SolidColorBrush(Color.FromRgb(255, 59, 48)),
                    StrokeThickness = 1.5,
                    Fill = Brushes.Transparent
                };
                _boxes[p.Name] = box;
                _canvas.Children.Add(box);
            }

            var height = 60.0 * (100.0 / Math.Max(1, screen.Value.Distance));
            box.Width = height * 0.45;
            box.Height = height;
            Canvas.SetLeft(box, screen.Value.X - box.Width / 2);
            Canvas.SetTop(box, screen.Value.Y - box.Height);
        }
    }

    private static ScreenPoint? WorldToScreen(Vec3 world)
    {
        if (world.Z <= 0.1) return null;
        var fov = 90.0 * Math.PI / 180.0;
        var x = (world.X / world.Z) / Math.Tan(fov / 2) * 960 + 960;
        var y = -(world.Y / world.Z) / Math.Tan(fov / 2) * 540 + 540;
        return new ScreenPoint(x, y, world.Z);
    }
}

public readonly record struct ScreenPoint(double X, double Y, double Distance);