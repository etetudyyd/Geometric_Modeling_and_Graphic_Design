using System.Windows.Controls;
using System.Windows.Media;

namespace Lab2.Core;

public class CoordinateSystem(Canvas canvas, ShapeDrawer shapeDrawer)
{
    private readonly Canvas _canvas = canvas;
    private readonly ShapeDrawer _shapeDrawer = shapeDrawer;

    public double PxPerCm { get; private set; } = 5;
    private static readonly double LineThickness = 1;
    private static readonly double AxisThickness = 3;
    private double _gridlenght = 500;

    public void ApplyCoordinateSystemTransformation()
    {
        TransformGroup transformGroup = new TransformGroup();
        transformGroup.Children.Add(new ScaleTransform(1, -1));
        transformGroup.Children.Add(new TranslateTransform(_canvas.ActualWidth/2, _canvas.ActualHeight/2));
        _canvas.RenderTransform = transformGroup;
    }
    
    public void DrawCoordinateSystem()
    {
        _canvas.Children.Clear();

        double centerX = _canvas.ActualWidth / 2;
        double centerY = _canvas.ActualHeight / 2;
        
        double gridSize = PxPerCm;
        double cellCountX = _gridlenght;
        double cellCountY = _gridlenght;
        for (double i = -cellCountX; i <= cellCountX; i++)
        {
            if (i == 0)
            {
                _shapeDrawer.DrawLine(-centerX, i * gridSize, cellCountX * gridSize, i * gridSize,
                    Brushes.LimeGreen, AxisThickness);
                _shapeDrawer.DrawLine(i * gridSize, -centerY, i * gridSize, cellCountY * gridSize,
                    Brushes.Red, AxisThickness);
            }
            else
            {
                _shapeDrawer.DrawLine(-centerX, i * gridSize, cellCountX * gridSize, i * gridSize,
                    Brushes.LightGray, LineThickness);
                _shapeDrawer.DrawLine( i * gridSize, -centerY, i * gridSize, cellCountY * gridSize,
                    Brushes.LightGray, LineThickness);
            }
        }
    }
}