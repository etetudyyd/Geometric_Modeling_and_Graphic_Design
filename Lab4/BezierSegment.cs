using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Media;
using System.Windows.Shapes;
using static System.Math;

namespace Lab4;

public class BezierSegment
{
    private readonly Polyline CurveLine;
    public Point P0 { get; set; }

    public Point P5 { get; set; }

    public Point P4 { get; set; }

    public bool IsStroked { get; set; }

    public Point P3 { get; set; }

    public Point P2 { get; set; }

    public Point P1 { get; set; }
    
    public BezierSegment(Point p0, Point p1, Point p2, Point p3, Point p4, Point p5, bool isStroked, Canvas canvas, Brush stroke)
    {
        P0 = p0;
        P1 = p1;
        P2 = p2;
        P3 = p3;
        P4 = p4;
        P5 = p5;
        IsStroked = isStroked;

        // Візуалізація кривої
        CurveLine = new Polyline
        {
            Stroke = stroke,
            StrokeThickness = 2,
            Fill = Brushes.Transparent
        };
        canvas.Children.Add(CurveLine);

        // Малюємо криву
        Draw();
    }

    private Point CalculateBezierPoint(double t)
    {
        double X = Pow(1 - t, 5) * P0.X + 5 * t * Pow(1 - t, 4) * P1.X + 10 * Pow(t, 2) * Pow(1 - t, 3) * P2.X +
                   10 * Pow(t, 3) * Pow(1 - t, 2) * P3.X + 5 * Pow(t, 4) * (1 - t) * P4.X + Pow(t, 5) * P5.X;
        double Y = Pow(1 - t, 5) * P0.Y + 5 * t * Pow(1 - t, 4) * P1.Y + 10 * Pow(t, 2) * Pow(1 - t, 3) * P2.Y +
                   10 * Pow(t, 3) * Pow(1 - t, 2) * P3.Y + 5 * Pow(t, 4) * (1 - t) * P4.Y + Pow(t, 5) * P5.Y; ;
        return new Point(X, Y);
    }
    
    public void Update(Point p0, Point p1, Point p2, Point p3, Point p4, Point p5)
    {
        P0 = p0;
        P1 = p1;
        P2 = p2;
        P3 = p3;
        P4 = p4;
        P5 = p5;
        Draw(); // Перемалювати криву
    }
    
    public void Draw()
    {
        CurveLine.Points.Clear();
        const double minSegmentLength = 5; // Мінімальна довжина сегмента для адаптивного крокування

        Point previousPoint = CalculateBezierPoint(0);
        CurveLine.Points.Add(previousPoint);

        for (double t = 0.01; t <= 1; t += 0.01)
        {
            Point currentPoint = CalculateBezierPoint(t);
            if (DistanceBetween(previousPoint, currentPoint) >= minSegmentLength)
            {
                CurveLine.Points.Add(currentPoint);
                previousPoint = currentPoint;
            }
        }

        // Додаємо кінцеву точку кривої
        CurveLine.Points.Add(CalculateBezierPoint(1));
    }
    
    private static double DistanceBetween(Point p1, Point p2)
    {
        return Sqrt(Pow(p2.X - p1.X, 2) + Pow(p2.Y - p1.Y, 2));
    }
}