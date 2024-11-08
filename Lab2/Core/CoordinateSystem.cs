using System.Windows.Controls;
using System.Windows.Media;

namespace Lab2.Core;

public class CoordinateSystem(Canvas canvas, ShapeDrawer shapeDrawer)
{
    private readonly Canvas _canvas = canvas;
    private readonly ShapeDrawer _shapeDrawer = shapeDrawer;

    public double PxPerCm { get; set; } = 5;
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
        double gridScale = 10;  // Масштаб сетки
        double gridSize = PxPerCm * gridScale;  // Размер клетки
        double cellCountX = _gridlenght;  // Количество клеток по оси X
        double cellCountY = _gridlenght;  // Количество клеток по оси Y
    
        // Рисуем сетку и добавляем значения
        for (double i = -cellCountX; i <= cellCountX; i++)
        {
            // Рисуем линии сетки по осям X и Y
            _shapeDrawer.DrawLine(-centerX, i * gridSize, cellCountX * gridSize, i * gridSize,
                Brushes.LightGray, LineThickness);
            _shapeDrawer.DrawLine(i * gridSize, -centerY, i * gridSize, cellCountY * gridSize,
                Brushes.LightGray, LineThickness);

            // Добавляем текст в те точки, где значения сетки имеют смысл (например, целые числа)
            if (i == 1)  // Пропускаем 0, т.к. это центральная линия, где оси пересекаются
            {
                // Создаем TextBlock и задаем его текст
                TextBlock gridScaleXTextBlock = new TextBlock();
                gridScaleXTextBlock.Text = (i * gridScale).ToString();
                TextBlock gridScaleYTextBlock = new TextBlock();
                gridScaleYTextBlock.Text = (i * gridScale).ToString();// Значение на сетке

                // Устанавливаем позицию для текста
                Canvas.SetLeft(gridScaleXTextBlock, i * gridSize);  // Позиция по оси X
          
                //Canvas.SetLeft(gridScaleYTextBlock, i * gridSize);  // Позиция по оси X
                Canvas.SetTop(gridScaleYTextBlock, i * gridSize); 
                // Позиция по оси Y, немного выше линии сетки

                gridScaleXTextBlock.RenderTransform = new ScaleTransform(1, -1);
                gridScaleYTextBlock.RenderTransform = new ScaleTransform(1, -1);
                // Добавляем TextBlock на Canvas
                _canvas.Children.Add(gridScaleXTextBlock);
                _canvas.Children.Add(gridScaleYTextBlock);
            }
        }

        // Рисуем оси (основные оси X и Y)
        _shapeDrawer.DrawLine(-centerX, 0, cellCountX * gridSize, 0,
            Brushes.LimeGreen, AxisThickness);
        _shapeDrawer.DrawLine(0, -centerY, 0, cellCountY * gridSize,
            Brushes.Red, AxisThickness);
    }

}