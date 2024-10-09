using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Line = System.Windows.Shapes.Line;
using Point = System.Windows.Point;
using System.Collections.Generic;
using System.Windows.Media.Animation;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        // Змінні для зберігання параметрів
        private double pixelsPerCm = 35; // Пікселі на сантиметр
        private double largeCircleRadius = 35;
        private double smallCircle1Radius = 10;
        private double smallCircle2Radius = 10;
        private double centerLineLength = 135;
        
        private double bcRadius = 50;
        private double deRadius = 20;
        private double fgRadius = 50;
        private double haRadius = 20;

        private double rotationAngle = 0; // Кут обертання у градусах

        // Константи для сітки та осей
        private double gridSpacing = 35; // Відстань між лініями сітки (пікселі на сантиметр)
        private const double lineThickness = 0.5;
        private const double axisThickness = 1;

        public MainWindow()
        {
            InitializeComponent();
            DrawCoordinateSystem(); // Малюємо координатну систему одразу після ініціалізації
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DrawCoordinateSystem(); // Малюємо координатну систему після завантаження
            DrawFigures(); // Малюємо фігури
        }

        private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawCoordinateSystem(); // Перемальовуємо сітку при зміні розміру
            DrawFigures(); // Перемальовуємо фігури при зміні розміру
        }

        private void ApplySettings_Click(object sender, RoutedEventArgs e)
        {
            // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
            double.TryParse(PxPerCmInput.Text, out pixelsPerCm);
            double.TryParse(LargeCircleDiametrInput.Text, out largeCircleRadius);
            double.TryParse(SmallCircle1DiametrInput.Text, out smallCircle1Radius);
            double.TryParse(SmallCircle2DiametrInput.Text, out smallCircle2Radius);
            double.TryParse(LineLengthInput.Text, out centerLineLength);

            double.TryParse(Bc.Text, out bcRadius);
            double.TryParse(De.Text, out deRadius);
            double.TryParse(Fg.Text, out fgRadius);
            double.TryParse(Ha.Text, out haRadius);

            // Оновлюємо сітку та фігури після зміни параметрів
            gridSpacing = pixelsPerCm;
            DrawCoordinateSystem();
            DrawFigures();
        }

        private void ApplyRotation_Click(object sender, RoutedEventArgs e)
        {
            // Отримуємо кут обертання з поля вводу
            double.TryParse(RotationAngleInput.Text, out rotationAngle);

            // Оновлюємо фігури після зміни кута обертання
            DrawCoordinateSystem();
            DrawFigures();
        }

        // Метод для малювання координатної системи
        private void DrawCoordinateSystem()
        {
            DrawingCanvas.Children.Clear(); // Очищаємо Canvas перед малюванням

            double width = DrawingCanvas.ActualWidth;
            double height = DrawingCanvas.ActualHeight;

            // Малюємо сітку
            for (double x = 0; x <= width; x += gridSpacing)
            {
                DrawLine(x, 0, x, height, Brushes.LightGray, lineThickness); // Вертикальні лінії
            }

            for (double y = 0; y <= height; y += gridSpacing)
            {
                DrawLine(0, y, width, y, Brushes.LightGray, lineThickness); // Горизонтальні лінії
            }

            // Малюємо осі координат
            DrawLine(0, 0, 0, height, Brushes.Red, axisThickness); // Вертикальна вісь (Y)
            DrawLine(0, height, width, height, Brushes.LimeGreen, axisThickness); // Горизонтальна вісь (X)

            // Додаємо точки на осях
            DrawDot(0, 0, 8, Brushes.Black);
            DrawDot(1, 0, 8, Brushes.LimeGreen); // Приклад точки в координатах (0, 0)
            DrawDot(0, 1, 8, Brushes.Red);
        }

        // Метод для малювання фігур (кола, дуги, лінії)
        private void DrawFigures()
        {
            // Створюємо об'єкт фігури, наприклад, еліпс або прямокутник
            Ellipse myShape = new Ellipse
            {
                Width = 100,
                Height = 100,
                Fill = Brushes.Blue
            };

// Встановлюємо початкові координати (наприклад, Canvas.SetLeft/SetTop для Canvas-панелі)
            Canvas.SetLeft(myShape, 100);
            Canvas.SetTop(myShape, 100);

// Вказуємо кут обертання і координати точки, навколо якої виконується обертання
            double angleInDegrees = 45; // Кут обертання
            double px = 150;            // Координата точки X
            double py = 150;            // Координата точки Y

// Створюємо об'єкт RotateTransform
            RotateTransform rotate = new RotateTransform(angleInDegrees, px, py);

// Застосовуємо обертання до фігури
            myShape.RenderTransform = rotate;

            // Створюємо анімацію для кута обертання
            DoubleAnimation rotationAnimation = new DoubleAnimation
            {
                From = 0,
                To = 360,
                Duration = new Duration(TimeSpan.FromSeconds(5)),
                RepeatBehavior = RepeatBehavior.Forever // Повторювати анімацію нескінченно
            };

// Анімуємо кут обертання фігури
            rotate.BeginAnimation(RotateTransform.AngleProperty, rotationAnimation);

// Додаємо фігуру на канву або будь-яку іншу панель
            DrawingCanvas.Children.Add(myShape);

             /*
            // Центр великого кола
            Point circleLargeCenter = new Point(DrawingCanvas.Width / 2, DrawingCanvas.Height / 2);
            
            (Point startPoint, Point endPoint) arcPoints3 = GetArcEndPoints(circleLargeCenter, bcRadius, 70, 110);
            (Point startPoint, Point endPoint) arcPoints4= GetArcEndPoints(circleLargeCenter, fgRadius, 250, 290);
           
            
            arcPoints3.startPoint = RotatePoint(arcPoints3.startPoint, circleLargeCenter, rotationAngle);
            arcPoints3.endPoint = RotatePoint(arcPoints3.endPoint, circleLargeCenter, rotationAngle);
            arcPoints4.startPoint = RotatePoint(arcPoints4.startPoint, circleLargeCenter, rotationAngle);
            arcPoints4.endPoint = RotatePoint(arcPoints4.endPoint, circleLargeCenter, rotationAngle);
            
            
            if (bcRadius < largeCircleRadius || fgRadius < largeCircleRadius)
            {
                double adjustedStartAngle3 = (70 + rotationAngle) % 360;
                double adjustedEndAngle3 = (110 + rotationAngle) % 360;
                arcPoints3 = GetArcEndPoints(circleLargeCenter, largeCircleRadius, adjustedStartAngle3, adjustedEndAngle3);
                
                double adjustedStartAngle4 = (250 + rotationAngle) % 360;
                double adjustedEndAngle4 = (290 + rotationAngle) % 360;
                arcPoints4 = GetArcEndPoints(circleLargeCenter, largeCircleRadius, adjustedStartAngle4, adjustedEndAngle4);
                
                DrawArc(arcPoints3.startPoint, arcPoints3.endPoint, circleLargeCenter, largeCircleRadius, false, SweepDirection.Clockwise, Brushes.Black, axisThickness);
                DrawArc(arcPoints4.startPoint, arcPoints4.endPoint, circleLargeCenter, largeCircleRadius, false, SweepDirection.Clockwise, Brushes.Black, axisThickness);
            }
            else
            {
                DrawArc(arcPoints3.startPoint, arcPoints3.endPoint, circleLargeCenter, bcRadius, false,
                    SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints4.startPoint, arcPoints4.endPoint, circleLargeCenter, fgRadius, false,
                    SweepDirection.Clockwise, Brushes.Black, 1);
            }

            if (centerLineLength/2 < largeCircleRadius + smallCircle1Radius)
            {
                centerLineLength = (largeCircleRadius + smallCircle1Radius)*2;
            }
            else if (centerLineLength/2 < largeCircleRadius + smallCircle2Radius)
            {
                centerLineLength = (largeCircleRadius + smallCircle2Radius)*2;
            }
        
            

            DrawCircle(circleLargeCenter, largeCircleRadius);

            Point circleSmall1Center = RotatePoint(new Point((DrawingCanvas.Width + centerLineLength) / 2, DrawingCanvas.Height / 2), circleLargeCenter, rotationAngle);
            Point circleSmall2Center = RotatePoint(new Point((DrawingCanvas.Width - centerLineLength) / 2, DrawingCanvas.Height / 2), circleLargeCenter, rotationAngle);

            
            
            
            DrawCircle(circleSmall1Center, smallCircle1Radius);
            DrawCircle(circleSmall2Center, smallCircle2Radius);
            
            (Point startPoint, Point endPoint) arcPoints1 = GetArcEndPoints(circleSmall1Center, deRadius, 310, 360);
            (Point startPoint, Point endPoint) arcPoints11 = GetArcEndPoints(circleSmall1Center, deRadius, 0, 50);
            (Point startPoint, Point endPoint) arcPoints2= GetArcEndPoints(circleSmall2Center, haRadius, 130, 230);
            
            if (deRadius < smallCircle1Radius && haRadius > smallCircle2Radius)
            {
                double adjustedStartAngle1 = (310 + rotationAngle) % 360;
                double adjustedEndAngle1 = (360 + rotationAngle) % 360;
                arcPoints1 = GetArcEndPoints(circleSmall1Center, smallCircle1Radius, adjustedStartAngle1, adjustedEndAngle1);

                double adjustedStartAngle11 = (0 + rotationAngle) % 360;
                double adjustedEndAngle11 = (50 + rotationAngle) % 360;
                arcPoints11 = GetArcEndPoints(circleSmall1Center, smallCircle1Radius, adjustedStartAngle11, adjustedEndAngle11);

                double adjustedStartAngle2 = (130 + rotationAngle) % 360;
                double adjustedEndAngle2 = (230 + rotationAngle) % 360;
                arcPoints2 = GetArcEndPoints(circleSmall2Center, haRadius, adjustedStartAngle2, adjustedEndAngle2);
                
                DrawArc(arcPoints1.startPoint, arcPoints1.endPoint, circleSmall1Center, smallCircle1Radius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints11.startPoint, arcPoints11.endPoint, circleSmall1Center, smallCircle1Radius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints2.startPoint, arcPoints2.endPoint, circleSmall2Center, haRadius, false, SweepDirection.Clockwise, Brushes.Black, 1);
            }
            else if (haRadius < smallCircle2Radius && deRadius > smallCircle1Radius)
            {
                double adjustedStartAngle1 = (310 + rotationAngle) % 360;
                double adjustedEndAngle1 = (360 + rotationAngle) % 360;
                arcPoints1 = GetArcEndPoints(circleSmall1Center, deRadius, adjustedStartAngle1, adjustedEndAngle1);

                double adjustedStartAngle11 = (0 + rotationAngle) % 360;
                double adjustedEndAngle11 = (50 + rotationAngle) % 360;
                arcPoints11 = GetArcEndPoints(circleSmall1Center, deRadius, adjustedStartAngle11, adjustedEndAngle11);

                double adjustedStartAngle2 = (130 + rotationAngle) % 360;
                double adjustedEndAngle2 = (230 + rotationAngle) % 360;
                arcPoints2 = GetArcEndPoints(circleSmall2Center, smallCircle2Radius, adjustedStartAngle2, adjustedEndAngle2);
                
                DrawArc(arcPoints1.startPoint, arcPoints1.endPoint, circleSmall1Center, deRadius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints11.startPoint, arcPoints11.endPoint, circleSmall1Center, deRadius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints2.startPoint, arcPoints2.endPoint, circleSmall2Center, smallCircle2Radius, false, SweepDirection.Clockwise, Brushes.Black, 1); 
            }
            else if (haRadius < smallCircle2Radius && deRadius < smallCircle1Radius)
            {
                double adjustedStartAngle1 = (310 + rotationAngle) % 360;
                double adjustedEndAngle1 = (360 + rotationAngle) % 360;
                arcPoints1 = GetArcEndPoints(circleSmall1Center, smallCircle1Radius, adjustedStartAngle1, adjustedEndAngle1);

                double adjustedStartAngle11 = (0 + rotationAngle) % 360;
                double adjustedEndAngle11 = (50 + rotationAngle) % 360;
                arcPoints11 = GetArcEndPoints(circleSmall1Center, smallCircle1Radius, adjustedStartAngle11, adjustedEndAngle11);

                double adjustedStartAngle2 = (130 + rotationAngle) % 360;
                double adjustedEndAngle2 = (230 + rotationAngle) % 360;
                arcPoints2 = GetArcEndPoints(circleSmall2Center, smallCircle2Radius, adjustedStartAngle2, adjustedEndAngle2);
                
                DrawArc(arcPoints1.startPoint, arcPoints1.endPoint, circleSmall1Center, smallCircle1Radius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints11.startPoint, arcPoints11.endPoint, circleSmall1Center, smallCircle1Radius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints2.startPoint, arcPoints2.endPoint, circleSmall2Center, smallCircle2Radius, false, SweepDirection.Clockwise, Brushes.Black, 1); 
            }
            else
            {
                double adjustedStartAngle1 = (310 + rotationAngle) % 360;
                double adjustedEndAngle1 = (360 + rotationAngle) % 360;
                arcPoints1 = GetArcEndPoints(circleSmall1Center, deRadius, adjustedStartAngle1, adjustedEndAngle1);

                double adjustedStartAngle11 = (0 + rotationAngle) % 360;
                double adjustedEndAngle11 = (50 + rotationAngle) % 360;
                arcPoints11 = GetArcEndPoints(circleSmall1Center, deRadius, adjustedStartAngle11, adjustedEndAngle11);

                double adjustedStartAngle2 = (130 + rotationAngle) % 360;
                double adjustedEndAngle2 = (230 + rotationAngle) % 360;
                arcPoints2 = GetArcEndPoints(circleSmall2Center, haRadius, adjustedStartAngle2, adjustedEndAngle2);

                
                DrawArc(arcPoints1.startPoint, arcPoints1.endPoint, circleSmall1Center, deRadius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints11.startPoint, arcPoints11.endPoint, circleSmall1Center, deRadius, false, SweepDirection.Clockwise, Brushes.Black, 1);
                DrawArc(arcPoints2.startPoint, arcPoints2.endPoint, circleSmall2Center, haRadius, false, SweepDirection.Clockwise, Brushes.Black, 1);
            }
            
            
            
            
            // Оновлюємо лінії між дугами
            UpdateLineCoordinates(arcPoints11.endPoint, arcPoints3.startPoint);
            UpdateLineCoordinates(arcPoints3.endPoint, arcPoints2.startPoint);
            UpdateLineCoordinates(arcPoints2.endPoint, arcPoints4.startPoint);
            UpdateLineCoordinates(arcPoints4.endPoint, arcPoints1.startPoint);
            */
        }

        private void UpdateLineCoordinates(Point startPoint, Point endPoint)
        {
            if (!startPoint.Equals(endPoint))
                DrawLine(startPoint.X, startPoint.Y, endPoint.X, endPoint.Y, Brushes.Black, 2);
        }

        // Метод для малювання дуги
        private (Point startPoint, Point endPoint) GetArcEndPoints(Point center, double radius, double startAngle, double endAngle)
        {
            double x1 = center.X + radius * Math.Cos(startAngle * Math.PI / 180);
            double y1 = center.Y + radius * Math.Sin(startAngle * Math.PI / 180);
            double x2 = center.X + radius * Math.Cos(endAngle * Math.PI / 180);
            double y2 = center.Y + radius * Math.Sin(endAngle * Math.PI / 180);
            return (new Point(x1, y1), new Point(x2, y2));
        }

        // Метод для обертання точки на заданий кут
        private Point RotatePoint(Point point, Point center, double angle)
        {
            double radians = angle * Math.PI / 180; // Перетворюємо градуси в радіани
            double cosTheta = Math.Cos(radians);
            double sinTheta = Math.Sin(radians);

            // Зміщуємо точку відносно центру
            double dx = point.X - center.X;
            double dy = point.Y - center.Y;

            // Застосовуємо матрицю обертання
            double xNew = cosTheta * dx - sinTheta * dy + center.X;
            double yNew = sinTheta * dx + cosTheta * dy + center.X;

            return new Point(xNew, yNew);
        }

        // Метод для малювання лінії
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

        // Метод для малювання кола
        private void DrawCircle(Point center, double radius)
        {
            Ellipse circle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };

            Canvas.SetLeft(circle, center.X - radius);
            Canvas.SetTop(circle, center.Y - radius);
            DrawingCanvas.Children.Add(circle);
        }

        // Метод для малювання точок
        private void DrawDot(double x, double y, double size, Brush color)
        {
            Ellipse circle = new Ellipse()
            {
                Width = size,
                Height = size,
                Fill = color // Задаємо колір точки
            };

            // Перетворюємо координати для правильного розташування
            Canvas.SetLeft(circle, x * gridSpacing - circle.Width / 2);
            Canvas.SetTop(circle, DrawingCanvas.ActualHeight - y * gridSpacing - circle.Height / 2);

            DrawingCanvas.Children.Add(circle);
        }

        // Метод для малювання дуги
        private void DrawArc(Point startPoint, Point endPoint, Point center, double radius, bool isLargeArc, SweepDirection sweepDirection, Brush color, double thickness)
        {
            // Створюємо Path для малювання дуги
            PathFigure arcFigure = new PathFigure { StartPoint = startPoint };
    
            // Дуга малюється з допомогою ArcSegment
            ArcSegment arcSegment = new ArcSegment
            {
                Point = endPoint,
                Size = new Size(radius, radius),
                SweepDirection = sweepDirection,
                IsLargeArc = isLargeArc
            };

            // Додаємо ArcSegment в PathFigure
            arcFigure.Segments.Add(arcSegment);

            // Створюємо PathGeometry для відображення Path
            PathGeometry arcGeometry = new PathGeometry();
            arcGeometry.Figures.Add(arcFigure);

            // Створюємо Path для малювання на Canvas
            Path arcPath = new Path
            {
                Data = arcGeometry,
                Stroke = color,
                StrokeThickness = thickness
            };

            // Додаємо Path на Canvas
            DrawingCanvas.Children.Add(arcPath);
        }

        
        // Обробник події для відстеження координат миші
        private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePosition = e.GetPosition(DrawingCanvas);
            double height = DrawingCanvas.ActualHeight;

            // Перетворюємо координати миші для відображення відносно лівого нижнього кута
            double xCoord = mousePosition.X;
            double yCoord = height - mousePosition.Y;
            
            double xCoordCm = mousePosition.X/gridSpacing;
            double yCoordCm = (height - mousePosition.Y)/gridSpacing;

            this.Title = $"X/px: {xCoord:0.00}, Y/px: {yCoord:0.00}    X/cm:{xCoordCm:0.00}, Y/cm:{yCoordCm:0.00}";   // Відображаємо координати
        }
    }
}
