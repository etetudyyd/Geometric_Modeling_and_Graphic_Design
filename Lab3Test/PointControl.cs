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

    public PointControl(double x, double y, bool isConnection, Canvas canvas)
    {
        X = x;
        Y = y;

        if (isConnection)
        {
            Visual = new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = Brushes.Black
            };
        }
        else
        {
            Visual = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = Brushes.Green
            };
        }

        Canvas.SetLeft(Visual, X - Visual.Width / 2);
        Canvas.SetTop(Visual, Y - Visual.Height / 2);
        canvas.Children.Add(Visual);
    }


    public void UpdatePosition(double x, double y)
    {
        X = x;
        Y = y;
        Canvas.SetLeft(Visual, X - Visual.Width / 2);
        Canvas.SetTop(Visual, Y - Visual.Height / 2);
    }
}

  
        

























