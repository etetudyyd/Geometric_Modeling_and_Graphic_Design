using System.Windows;
using System.Windows.Media;

namespace Lab1Test.Core.Models;

public class Line
{
    public double X1 { get; set; }
    public double Y1 { get; set; }
    public double X2 { get; set; }
    public double Y2 { get; set; }
    public Brush Stroke { get; set; }
    public double StrokeThickness { get; set; } = 1;
    public Dot StartDot { get; set; }
    public Dot EndDot { get; set; }

    public Line(Dot startDot, Dot endDot, Brush stroke, double thickness)
    {
        StartDot = startDot;
        EndDot = endDot;
        Stroke = stroke;
        StrokeThickness = thickness;
    }
    
    public Line(double x1, double y1, double x2, double y2, Brush stroke)
    {
        Stroke = stroke;
        StartDot = new Dot(x1, y1);
        EndDot = new Dot(x2, y2);
    }

    
}
