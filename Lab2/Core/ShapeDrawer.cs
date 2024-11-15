using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Lab1Test.Core.Models;

namespace Lab2.Core
{
    public class ShapeDrawer
    {
        private readonly Canvas _canvas;

        public ShapeDrawer(Canvas canvas)
        {
            _canvas = canvas;
        }

        public void DrawLine(double x1, double y1, double x2, double y2, Brush color, double thickness)
        {
            var wpfLine = new Line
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

        public void DrawRotatedAstroid(Astroid shape, Dot rotateCenter)
        {
            // Кут обертання у радіанах
            double angleRadians = shape.RotationAngle * Math.PI / 180;

            // Матриця обертання
            double cosAngle = Math.Cos(angleRadians);
            double sinAngle = Math.Sin(angleRadians);

            // Початкові координати астроїди
            double prevX = shape.CenterX + shape.Radius * Math.Pow(Math.Cos(0), 3);
            double prevY = shape.CenterY + shape.Radius * Math.Pow(Math.Sin(0), 3);

            // Обчислення з урахуванням обертання
            for (int i = 1; i <= shape.Segments; i++)
            {
                double t = i * 2 * Math.PI / shape.Segments;

                // Координати точки астроїди
                double x = shape.CenterX + shape.Radius * Math.Pow(Math.Cos(t), 3);
                double y = shape.CenterY + shape.Radius * Math.Pow(Math.Sin(t), 3);

                // Перенесення до початку координат
                double translatedX = x - rotateCenter.X;
                double translatedY = y - rotateCenter.Y;

                // Обертання навколо початку координат
                double rotatedX = translatedX * cosAngle - translatedY * sinAngle;
                double rotatedY = translatedX * sinAngle + translatedY * cosAngle;

                // Повернення до вихідної системи координат
                double finalX = rotatedX + rotateCenter.X;
                double finalY = rotatedY + rotateCenter.Y;

                // Аналогічно для попередньої точки
                double prevTranslatedX = prevX - rotateCenter.X;
                double prevTranslatedY = prevY - rotateCenter.Y;

                double prevRotatedX = prevTranslatedX * cosAngle - prevTranslatedY * sinAngle;
                double prevRotatedY = prevTranslatedX * sinAngle + prevTranslatedY * cosAngle;

                double prevFinalX = prevRotatedX + rotateCenter.X;
                double prevFinalY = prevRotatedY + rotateCenter.Y;

                // Малювання лінії між обчисленими точками
                DrawLine(MainWindow.CmToPx(prevFinalX), MainWindow.CmToPx(prevFinalY), MainWindow.CmToPx(finalX), MainWindow.CmToPx(finalY), shape.Color, shape.Thickness);

                // Оновлення попередньої точки
                prevX = x;
                prevY = y;
            }

            // Малювання центральної точки астроїди
            DrawDot(shape.CenterX, shape.CenterY, 4, Brushes.Black, 1);
        }


        public void DrawDot(double x, double y, double radius, Brush color, double thickness)
        {
            Circle circle = new Circle(new Dot(x, y), radius);
            
            for (int i = 0; i < 360; ++i)
            {
                double rad1 = degToRad(i);
                double rad2 = degToRad(i + 1);
                Dot Pbeg = new Dot(
                    circle.Center.X + radius * Math.Cos(rad1),
                    circle.Center.Y + radius * Math.Sin(rad1)
                );
                Dot Pend = new Dot(
                    circle.Center.X + radius * Math.Cos(rad2),
                    circle.Center.Y - radius * Math.Sin(rad2)
                );
                DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
            }
        }
        
        private double degToRad(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
        
        public void DrawAnimatedFigure(Astroid shape, CoordinateSystem coordinateSystem, Dot rotationCenter)
        {
            // Clear the canvas for each frame to prevent overlapping
            ClearCanvas();

            // Draw the coordinate system background
            coordinateSystem.DrawCoordinateSystem();

            // Draw the updated Astroid shape
            DrawRotatedAstroid(shape, rotationCenter);
        }
        


        public void ClearCanvas()
        {
            _canvas.Children.Clear();
        }
    }
}