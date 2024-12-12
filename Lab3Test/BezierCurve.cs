using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab3Test
{
    public class BezierCurve
    {
        public List<PointControl> ControlPoints { get; set; }
        private readonly Polyline CurveLine;
        private readonly Canvas Canvas;

        public BezierCurve(List<PointControl> controlPoints, Canvas canvas)
        {
            ControlPoints = controlPoints;
            Canvas = canvas;

            // Візуалізація кривої
            CurveLine = new Polyline
            {
                Stroke = Brushes.Blue,
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            Canvas.Children.Add(CurveLine);

            // Малюємо криву
            Draw();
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

        private static double DistanceBetween(Point p1, Point p2)
        {
            return Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        }
    }
}
