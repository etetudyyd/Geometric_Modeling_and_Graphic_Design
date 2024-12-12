using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab3Test;

public class PointControl
{
    public double X { get; set; }
    public double Y { get; set; }
    
    public bool IsConnection { get; set; }
    public Ellipse Visual { get; set; }
    
    public Canvas DrawingCanvas { get; set; }

    public PointControl(double x, double y, bool isConnection, Canvas canvas)
    {
        X = x;
        Y = y;
        DrawingCanvas = canvas;

        if (isConnection)
        {
            Visual = new Ellipse
            {
                Width = 10,
                Height = 10,
                Fill = Brushes.Black
            };
        }
        else
        {
            Visual = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = Brushes.Green
            };
        }

        Canvas.SetLeft(Visual, X - Visual.Width / 2);
        Canvas.SetTop(Visual, Y - Visual.Height / 2);
        canvas.Children.Add(Visual);
    }
    
    public static Point operator +(PointControl p1, PointControl p2)
    {
        return new Point(p1.X + p2.X, p1.Y + p2.Y);
    }

    // Перевантаження оператора -
    public static Point operator -(PointControl p1, PointControl p2)
    {
        return new Point(p1.X - p2.X, p1.Y - p2.Y);
    }


    public void UpdatePosition(double x, double y)
    {
        X = x;
        Y = y;
        Canvas.SetLeft(Visual, X - Visual.Width / 2);
        Canvas.SetTop(Visual, Y - Visual.Height / 2);
    }
}

  
        

























