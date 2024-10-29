using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AffineTransformationExample
{
    public partial class MainWindow : Window
    {
        private double _pxPerCm = 35;  // Пікселів на сантиметр
        private double _unitX = 1;     // Одиничний відрізок для осі X
        private double _unitY = 1;     // Одиничний відрізок для осі Y

        public MainWindow()
        {
            InitializeComponent();
            DrawCoordinateSystem();
        }

        private void DrawCoordinateSystem()
        {
            DrawingCanvas.Children.Clear(); // Очищуємо Canvas перед малюванням

            double width = DrawingCanvas.ActualWidth;
            double height = DrawingCanvas.ActualHeight;

            double originX = width / 2;  // Початок координат по X
            double originY = height / 2; // Початок координат по Y

            // Малюємо сітку
            DrawGrid(originX, originY, width, height);

            // Малюємо осі
            DrawLine(originX, 0, originX, height, Brushes.Red, 2);   // Вертикальна вісь Y
            DrawLine(0, originY, width, originY, Brushes.Green, 2);  // Горизонтальна вісь X

            // Малюємо коло, яке зміниться на еліпс при зміні одиничних відрізків
            DrawEllipse(originX, originY, _unitX * 100, _unitY * 100, Brushes.Blue, 2);
        }

        private void DrawGrid(double originX, double originY, double width, double height)
        {
            // Малюємо вертикальні лінії сітки
            for (double x = originX; x <= width; x += _pxPerCm * _unitX)
            {
                DrawLine(x, 0, x, height, Brushes.LightGray, 1);
            }
            for (double x = originX; x >= 0; x -= _pxPerCm * _unitX)
            {
                DrawLine(x, 0, x, height, Brushes.LightGray, 1);
            }

            // Малюємо горизонтальні лінії сітки
            for (double y = originY; y <= height; y += _pxPerCm * _unitY)
            {
                DrawLine(0, y, width, y, Brushes.LightGray, 1);
            }
            for (double y = originY; y >= 0; y -= _pxPerCm * _unitY)
            {
                DrawLine(0, y, width, y, Brushes.LightGray, 1);
            }
        }

        private void DrawLine(double x1, double y1, double x2, double y2, Brush color, double thickness)
        {
            Line line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = color,
                StrokeThickness = thickness
            };
            DrawingCanvas.Children.Add(line);
        }

        private void DrawEllipse(double centerX, double centerY, double radiusX, double radiusY, Brush color, double thickness)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = radiusX * 2,
                Height = radiusY * 2,
                Stroke = color,
                StrokeThickness = thickness
            };

            // Позиціонуємо еліпс так, щоб його центр був у (centerX, centerY)
            Canvas.SetLeft(ellipse, centerX - radiusX);
            Canvas.SetTop(ellipse, centerY - radiusY);

            DrawingCanvas.Children.Add(ellipse);
        }
    }
}
