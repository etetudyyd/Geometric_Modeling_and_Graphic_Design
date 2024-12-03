using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab3;

public class BezierCurve
{
    public Point StartPoint { get; set; }
    public List<Point> ControlPoints { get; set; } = new List<Point>();
    public Point EndPoint { get; set; }
    
    public Path Path { get; set; } = new Path
    {
        Stroke = Brushes.Black,
        StrokeThickness = 2
    };

    public BezierCurve(Point start, Point end, params Point[] controlPoints)
    {
        StartPoint = start;
        EndPoint = end;
        ControlPoints.AddRange(controlPoints);
    }
}
