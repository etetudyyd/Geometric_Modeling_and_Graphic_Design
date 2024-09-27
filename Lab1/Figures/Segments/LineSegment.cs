using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab1;

public class LineSegment : Shape
{
    private Point StartPoint { get; set; }
    private Point EndPoint { get; set; }
    private double LineLenght { get; set; }

    public LineSegment(Point startPoint, Point endPoint)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
    }
    
    public LineSegment(Point startPoint, Point endPoint, double lineLenght)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
        LineLenght = lineLenght;
    }

    public override void Draw(Canvas canvas)
    {
        Line line = new Line
        {
            X1 = StartPoint.X,
            Y1 = StartPoint.Y,
            X2 = EndPoint.X,
            Y2 = EndPoint.Y,
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };
        canvas.Children.Add(line);
    }
}