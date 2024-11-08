using System.Windows.Media;

namespace Lab2.Core;

public class Astroid(double centerX, double centerY, double radius, int segments, Brush color, double thickness)
{
    public double CenterX { get; set; } = centerX;
    public double CenterY { get; set; } = centerY;
    public double Radius { get; set; } = radius;
    public int Segments { get; set; } = segments;
    public Brush Color { get; set; } = color;
    public double Thickness { get; set; } = thickness;
}