using System.Windows.Media;

namespace Lab2.Core;

public class Astroid(double centerX, double centerY, double radius, double angle)
{
    public double CenterX { get; set; } = centerX;
    public double CenterY { get; set; } = centerY;
    public double Radius { get; set; } = radius;
    public double RotationAngle { get; set; } = angle;
    public int Segments { get; set; } = 360;
    public Brush Color { get; set; } = Brushes.Black;
    public double Thickness { get; set; } = 2;
}