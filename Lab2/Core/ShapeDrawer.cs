using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab2.Core;

public class ShapeDrawer(Canvas canvas)
{
    private readonly Canvas _canvas = canvas;
    public void DrawLine(double x1, double y1, double x2, double y2, Brush color, double thickness)
    {
        var wpfLine = new Line()
        {
            X1 = x1,
            Y1 = y1,
            X2 = x2,
            Y2 = y2,
            Stroke = color,
            StrokeThickness = thickness
        };
        
        _canvas.Children.Add(wpfLine);
    }
}