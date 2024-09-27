using System.Windows;
using System.Windows.Controls;

namespace Lab1;

public class CircleSegment : Shape
{

    public Point Center { get; set; }
    public double Radius { get; set; }

    public CircleSegment(Point center, double diameter)
    {
        Center = center;
        Radius = diameter/2;
    }

    public override void Draw(Canvas canvas)
    {
        for (int i = 0; i < 360; ++i)
        {
            double rad1 = degToRad(i);
            double rad2 = degToRad(i + 1);

            Point Pbeg = new Point(
                Center.X + Radius * Math.Cos(rad1),
                Center.Y - Radius * Math.Sin(rad1)
            );

            Point Pend = new Point(
                Center.X + Radius * Math.Cos(rad2),
                Center.Y - Radius * Math.Sin(rad2)
            );

            new LineSegment(Pbeg, Pend).Draw(canvas); // Викликаємо метод для малювання лінії
        }
    }

    private double degToRad(double degrees)
    {
        return degrees * (Math.PI / 180);
    }
}