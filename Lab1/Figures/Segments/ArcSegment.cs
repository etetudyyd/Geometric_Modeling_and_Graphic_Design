/*
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab1;

public class ArcSegment : Shape
{
    private Point Center { get; set; }
    private double Radius { get; set; }
    private double DegreeStart { get; set; }
    private double DegreeEnd { get; set; }
 

    public ArcSegment(Point center, double diametr, double degreeStart, double degreeEnd)
    {
        Center = center;
        Radius = diametr/2;
        DegreeStart = degreeStart;
        DegreeEnd = degreeEnd;
    }


    public override void Draw(Canvas canvas)
    {
        for (int i = (int)DegreeStart; i < DegreeEnd; ++i)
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
    
}*/