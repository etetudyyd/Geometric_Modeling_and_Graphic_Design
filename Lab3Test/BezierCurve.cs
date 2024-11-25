using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab3Test;

public class BezierCurve
{
    private readonly List<PointControl> ControlPoints;
    private readonly Polyline CurveLine;
    private readonly Canvas Canvas;

    public BezierCurve(List<PointControl> controlPoints, Canvas canvas)
    {
        ControlPoints = controlPoints;
        Canvas = canvas;

        // Створюємо візуальний елемент кривої
        CurveLine = new Polyline
        {
            Stroke = Brushes.Blue,
            StrokeThickness = 1,
            Fill = Brushes.Transparent
        };
        canvas.Children.Add(CurveLine);

        // Малюємо криву
        Draw();
    }

    public void Draw()
    {
        CurveLine.Points.Clear();

        for (double t = 0; t <= 1; t += 0.01)
        {
            CurveLine.Points.Add(CalculateBezierPoint(t));
        }
    }

    private Point CalculateBezierPoint(double t)
    {
        // Алгоритм кривої Безьє
        double x = 0, y = 0;
        int n = ControlPoints.Count - 1;

        for (int i = 0; i <= n; i++)
        {
            double binomialCoefficient = Factorial(n) / (Factorial(i) * Factorial(n - i));
            double basis = binomialCoefficient * Math.Pow(t, i) * Math.Pow(1 - t, n - i);

            x += basis * ControlPoints[i].X;
            y += basis * ControlPoints[i].Y;
        }

        return new Point(x, y);
    }

    private static double Factorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        return n * Factorial(n - 1);
    }
}
