using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Line = System.Windows.Shapes.Line;
using Point = System.Windows.Point;
using System.Collections.Generic;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        // Змінні для зберігання параметрів
        private double pixelsPerCm = 35; // Пікселі на сантиметр
        private double largeCircleRadius = 70;
        private double smallCircle1Radius = 20;
        private double smallCircle2Radius = 20;
        private double centerLineLength = 135;

        private double ab = 71.55;
        private double cd = 71.55;
        private double ef = 71.55;
        private double gh = 71.55;

        private double bcRadius = 50;
        private double deRadius = 20;
        private double fgRadius = 50;
        private double haRadius = 20;

        // Константи для сітки та осей
        private double gridSpacing = 35; // Відстань між лініями сітки (пікселі на сантиметр)
        private const double lineThickness = 0.5;
        private const double axisThickness = 2;

        // Список для збереження створених ліній
        private List<Line> lines = new List<Line>();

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

            double.TryParse(AB.Text, out ab);
            double.TryParse(CD.Text, out cd);
            double.TryParse(EF.Text, out ef);
            double.TryParse(GH.Text, out gh);

            double.TryParse(Bc.Text, out bcRadius);
            double.TryParse(De.Text, out deRadius);
            double.TryParse(Fg.Text, out fgRadius);
            double.TryParse(Ha.Text, out haRadius);

            // Оновлюємо сітку та фігури після зміни параметрів
            gridSpacing = pixelsPerCm;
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
            // Центр великого кола
            Point circleLargeCenter = new Point(DrawingCanvas.Width / 2, DrawingCanvas.Height / 2);
            Point circleSmall1Center = new Point((DrawingCanvas.Width + centerLineLength) / 2, DrawingCanvas.Height / 2);
            Point circleSmall2Center = new Point((DrawingCanvas.Width - centerLineLength) / 2, DrawingCanvas.Height / 2);

            // Малюємо великі і малі кола
            DrawCircle(circleLargeCenter, largeCircleRadius);
            DrawCircle(circleSmall1Center, smallCircle1Radius);
            DrawCircle(circleSmall2Center, smallCircle2Radius);

            // Малюємо дуги та обчислюємо їх крайні координати
            var arcPoints1 = GetArcEndPoints(circleSmall1Center, deRadius, 310, 360);
            var arcPoints11 = GetArcEndPoints(circleSmall1Center, deRadius, 0, 50);
            var arcPoints2 = GetArcEndPoints(circleSmall2Center, haRadius, 130, 230);
            var arcPoints3 = GetArcEndPoints(circleLargeCenter, bcRadius, 70, 110);
            var arcPoints4 = GetArcEndPoints(circleLargeCenter, fgRadius, 250, 290);

            DrawArc(circleSmall1Center, deRadius, 310, 360);
            DrawArc(circleSmall1Center, deRadius, 0, 50);
            DrawArc(circleSmall2Center, haRadius, 130, 230);
            DrawArc(circleLargeCenter, bcRadius, 70, 110);
            DrawArc(circleLargeCenter, fgRadius, 250, 290);

            // Оновлюємо лінії між дугами
            UpdateLineCoordinates(arcPoints11.endPoint, arcPoints3.startPoint);
            UpdateLineCoordinates(arcPoints3.endPoint, arcPoints2.startPoint);
            UpdateLineCoordinates(arcPoints2.endPoint, arcPoints4.startPoint);
            UpdateLineCoordinates(arcPoints4.endPoint, arcPoints1.startPoint);
        }

        // Метод для оновлення координат ліній між дугами
        private void UpdateLineCoordinates(Point startPoint, Point endPoint)
        {
            DrawLine(startPoint.X, startPoint.Y, endPoint.X, endPoint.Y, Brushes.Black, 2);
        }

        // Метод для обчислення координат точки дуги
        private Point GetArcPoint(Point center, double radius, double angle)
        {
            double radians = angle * Math.PI / 180;
            double x = center.X + radius * Math.Cos(radians);
            double y = center.Y + radius * Math.Sin(radians);

            return new Point(x, y);
        }

        // Метод для обчислення крайніх координат дуги
        public (Point startPoint, Point endPoint) GetArcEndPoints(Point center, double radius, double startAngle, double endAngle)
        {
            Point startPoint = GetArcPoint(center, radius, startAngle);
            Point endPoint = GetArcPoint(center, radius, endAngle);
            return (startPoint, endPoint);
        }

        // Метод для малювання ліній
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

        // Метод для малювання кіл
        private void DrawCircle(Point center, double diameter)
        {
            Ellipse circle = new Ellipse
            {
                Width = diameter,
                Height = diameter,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };

            Canvas.SetLeft(circle, center.X - diameter / 2);
            Canvas.SetTop(circle, center.Y - diameter / 2);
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

        // Метод для малювання дуг
        private void DrawArc(Point center, double radius, double startAngle, double endAngle)
        {
            PathFigure figure = new PathFigure();
            figure.StartPoint = GetArcPoint(center, radius, startAngle);

            ArcSegment arc = new ArcSegment
            {
                Point = GetArcPoint(center, radius, endAngle),
                Size = new Size(radius, radius),
                SweepDirection = SweepDirection.Clockwise,
                IsLargeArc = (endAngle - startAngle) > 180
            };

            PathSegmentCollection segments = new PathSegmentCollection();
            segments.Add(arc);

            figure.Segments = segments;

            PathFigureCollection figures = new PathFigureCollection();
            figures.Add(figure);

            PathGeometry geometry = new PathGeometry();
            geometry.Figures = figures;

            Path path = new Path
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Data = geometry
            };

            DrawingCanvas.Children.Add(path);
        }
        private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition(DrawingCanvas);
            double height = DrawingCanvas.ActualHeight;

            // Перетворюємо координати миші для відображення відносно лівого нижнього кута
            double xCoord = position.X;
            double yCoord = height - position.Y;
            
            double xCoordCm = position.X/gridSpacing;
            double yCoordCm = height - position.Y/gridSpacing;

            this.Title = $"X/px: {xCoord:0.00}, Y/px: {yCoord:0.00}    X/cm:{xCoordCm:0.00},Y/cm:{yCoordCm:0.00}";   // Відображаємо координати
        }
    }
}
