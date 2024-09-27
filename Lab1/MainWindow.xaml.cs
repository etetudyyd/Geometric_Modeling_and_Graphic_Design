/*using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Line = System.Windows.Shapes.Line;
using Point = System.Windows.Point;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        // Змінні для зберігання параметрів
        private double pixelsPerCm = 35; // Пікселі на сантиметр
        private double largeArcDiametr = 100;
        private double smallArcDiametr = 40;
        private double largeCircleDiametr = 70;// Радіус великого кола
        private double smallCircleDiametr = 20;
        private double centerLineLength = 135;
        private double lineLength = 71.55; // Довжина ліній

        // Константи для сітки та осей
        private double gridSpacing = 35; // Відстань між лініями сітки (пікселі на сантиметр)
        private const double lineThickness = 0.5;
        private const double axisThickness = 2;
        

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
            double.TryParse(LargeArcDiametrInput.Text, out largeArcDiametr);
            double.TryParse(SmallArcDiametrInput.Text, out smallArcDiametr);
            double.TryParse(LineLengthInput.Text, out lineLength);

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
            CircleSegment circleLarge = new CircleSegment(circleLargeCenter, largeCircleDiametr);
            circleLarge.Draw(DrawingCanvas);

            CircleSegment circleSmall1 = new CircleSegment(circleSmall1Center, smallCircleDiametr);
            circleSmall1.Draw(DrawingCanvas);

            CircleSegment circleSmall2 = new CircleSegment(circleSmall2Center, smallCircleDiametr);
            circleSmall2.Draw(DrawingCanvas);

            // Малюємо дуги
            ArcSegment arc1 = new ArcSegment(circleSmall1Center, smallArcDiametr, 310, 360);
            ArcSegment arc11 = new ArcSegment(circleSmall1Center, smallArcDiametr, 0, 50);
            ArcSegment arc2 = new ArcSegment(circleSmall2Center, smallArcDiametr, 130, 230);
            ArcSegment arc3 = new ArcSegment(circleLargeCenter, largeArcDiametr, 70, 110);
            ArcSegment arc33 = new ArcSegment(circleLargeCenter, largeArcDiametr, 250, 290);

            arc1.Draw(DrawingCanvas);
            arc11.Draw(DrawingCanvas);
            arc2.Draw(DrawingCanvas);
            arc3.Draw(DrawingCanvas);
            arc33.Draw(DrawingCanvas);

            

            Point a = new Point(269, DrawingCanvas.Height - 335);
            Point b = new Point(333, 397);
            Point c = new Point(367, 397);
            Point d = new Point(DrawingCanvas.Width - 269, DrawingCanvas.Height - 335);
            Point e = new Point(DrawingCanvas.Width - 269, 335);
            Point f = new Point(367, DrawingCanvas.Height - 397);
            Point g = new Point(333, DrawingCanvas.Height - 397);
            Point h = new Point(269, 335);

            Point abCenter = GetMidPoint(a, b);
            Point cdCenter = GetMidPoint(c, d);
            Point efCenter = GetMidPoint(e, f);
            Point ghCenter = GetMidPoint(g, h);

            double shortLine = CalculateLineLength(abCenter.X, abCenter.Y, a.X, a.Y);
            
            
            
            // Малюємо лінії між дугами
            LineSegment line1 = new LineSegment(a, b);
            LineSegment line3 = new LineSegment(c, d);
            LineSegment line4 = new LineSegment(e, f);
            LineSegment line2 = new LineSegment(g, h);
    
            line1.Draw(DrawingCanvas);
            line2.Draw(DrawingCanvas);
            line3.Draw(DrawingCanvas);
            line4.Draw(DrawingCanvas);
     /*
            // Точки для ліній
            Point lineStart1 = new Point(333, 397);
            Point lineEnd1 = new Point(269, DrawingCanvas.Height - 335);

            Point lineStart2 = new Point(333, DrawingCanvas.Height - 397);
            Point lineEnd2 = new Point(269, 335);

            // Малюємо лінії
            DrawLine(lineStart1.X, lineStart1.Y, lineEnd1.X, lineEnd1.Y, Brushes.Black, 2);
            DrawLine(lineStart2.X, lineStart2.Y, lineEnd2.X, lineEnd2.Y, Brushes.Black, 2);

            // Обчислюємо і виводимо довжини ліній
            double line1Length = CalculateLineLength(lineStart1.X, lineStart1.Y, lineEnd1.X, lineEnd1.Y);
            double line2Length = CalculateLineLength(lineStart2.X, lineStart2.Y, lineEnd2.X, lineEnd2.Y);
            
             LineLenght.Text = $"Довжина ліній: {line1Length:F2}px, {line2Length:F2}px";

        ABLineLenght.Text = $"Кординати центру АВ: {abCenter.X:F2}px, {abCenter.Y:F2}px";
        CDLineLenght.Text = $"Кординати центру CD: {cdCenter.X:F2}px, {cdCenter.Y:F2}px";
        EFLineLenght.Text = $"Кординати центру EF: {efCenter.X:F2}px, {efCenter.Y:F2}px";
        GHLineLenght.Text = $"Кординати центру GH: {ghCenter.X:F2}px, {ghCenter.Y:F2}px";
        ShortLine.Text = $"{shortLine}";
        }

        public Point GetMidPoint(Point p1, Point p2)
        {
            return new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
        }
        
        // Метод для обчислення довжини лінії між двома точками
        public double CalculateLineLength(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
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
            Canvas.SetTop(circle, (DrawingCanvas.ActualHeight - (y * gridSpacing)) - circle.Height / 2);
            DrawingCanvas.Children.Add(circle);
        }

        // Відображення координат миші
        private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition(DrawingCanvas);
            double height = DrawingCanvas.ActualHeight;

            // Перетворюємо координати миші для відображення відносно лівого нижнього кута
            double xCoord = position.X;
            double yCoord = height - position.Y;

            this.Title = $"X: {xCoord:0.00}, Y: {yCoord:0.00}"; // Відображаємо координати
        }
    }
}
*/

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Line = System.Windows.Shapes.Line;
using Point = System.Windows.Point;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        // Змінні для зберігання параметрів
        private double pixelsPerCm = 35; // Пікселі на сантиметр
        private double largeArcRadius = 50;
        private double smallArcRadius = 20;
        private double largeCircleRadius = 70;
        private double smallCircleRadius = 20;
        private double centerLineLength = 135;
        private double lineLength = 71.55;

        private double ab = 71.55;
        private double cd = 71.55;
        private double ef = 71.55;
        private double gh = 71.55;

        private double bc;
        private double de;
        private double fg;
        private double ha;

        // Константи для сітки та осей
        private double gridSpacing = 35; // Відстань між лініями сітки (пікселі на сантиметр)
        private const double lineThickness = 0.5;
        private const double axisThickness = 2;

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

        private void ApplySettings_Click(object sender, RoutedEventArgs e)
        {
            // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
            double.TryParse(PxPerCmInput.Text, out pixelsPerCm);
            double.TryParse(LargeArcDiametrInput.Text, out largeArcRadius);
            double.TryParse(SmallArcDiametrInput.Text, out smallArcRadius);
            double.TryParse(LargeCircleDiametrInput.Text, out largeCircleRadius);
            double.TryParse(SmallCircleDiametrInput.Text, out smallCircleRadius);
            
            double.TryParse(AB.Text, out ab);
            double.TryParse(CD.Text, out cd);
            double.TryParse(EF.Text, out ef);
            double.TryParse(GH.Text, out gh);
            
            double.TryParse(BC.Text, out bc);
            double.TryParse(DE.Text, out de);
            double.TryParse(FG.Text, out fg);
            double.TryParse(HA.Text, out ha);
            
            double.TryParse(LineLengthInput.Text, out lineLength);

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
            DrawCircle(circleSmall1Center, smallCircleRadius);
            DrawCircle(circleSmall2Center, smallCircleRadius);

            // Малюємо дуги
            DrawArc(circleSmall1Center, smallArcRadius, 310, 360);
            DrawArc(circleSmall1Center, smallArcRadius, 0, 50);
            DrawArc(circleSmall2Center, smallArcRadius, 130, 230);
            DrawArc(circleLargeCenter, largeArcRadius, 70, 110);
            DrawArc(circleLargeCenter, largeArcRadius, 250, 290);

            // Лінії між дугами
            Point a = new Point(269, DrawingCanvas.Height - 335);
            Point b = new Point(333, 397);
            Point c = new Point(367, 397);
            Point d = new Point(DrawingCanvas.Width - 269, DrawingCanvas.Height - 335);
            Point e = new Point(DrawingCanvas.Width - 269, 335);
            Point f = new Point(367, DrawingCanvas.Height - 397);
            Point g = new Point(333, DrawingCanvas.Height - 397);
            Point h = new Point(269, 335);

            // Малюємо лінії між дугами
            DrawLine(a.X, a.Y, b.X, b.Y, Brushes.Black, 2);
            DrawLine(c.X, c.Y, d.X, d.Y, Brushes.Black, 2);
            DrawLine(e.X, e.Y, f.X, f.Y, Brushes.Black, 2);
            DrawLine(g.X, g.Y, h.X, h.Y, Brushes.Black, 2);

            // Центри відрізків
            Point abCenter = GetMidPoint(a, b);
            Point cdCenter = GetMidPoint(c, d);
            Point efCenter = GetMidPoint(e, f);
            Point ghCenter = GetMidPoint(g, h);

            // Оновлюємо координати центрів у текстових полях
            ABLineLenght.Text = $"Координати центру АВ: {abCenter.X:F2}px, {abCenter.Y:F2}px";
            CDLineLenght.Text = $"Координати центру CD: {cdCenter.X:F2}px, {cdCenter.Y:F2}px";
            EFLineLenght.Text = $"Координати центру EF: {efCenter.X:F2}px, {efCenter.Y:F2}px";
            GHLineLenght.Text = $"Координати центру GH: {ghCenter.X:F2}px, {ghCenter.Y:F2}px";
        }

        // Метод для обчислення середньої точки між двома точками
        public Point GetMidPoint(Point p1, Point p2)
        {
            return new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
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

        // Метод для малювання дуг
        private void DrawArc(Point center, double radius, double startAngle, double endAngle)
        {
            PathFigure arcFigure = new PathFigure
            {
                StartPoint = GetArcPoint(center, radius, startAngle)
            };

            ArcSegment arcSegment = new ArcSegment
            {
                Point = GetArcPoint(center, radius, endAngle),
                Size = new Size(radius, radius),
                SweepDirection = SweepDirection.Clockwise
            };

            arcFigure.Segments.Add(arcSegment);

            PathGeometry pathGeometry = new PathGeometry();
            pathGeometry.Figures.Add(arcFigure);

            Path arcPath = new Path
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Data = pathGeometry
            };

            DrawingCanvas.Children.Add(arcPath);
        }

        // Метод для обчислення координат точки дуги
        private Point GetArcPoint(Point center, double radius, double angle)
        {
            double radians = angle * Math.PI / 180;
            double x = center.X + radius * Math.Cos(radians);
            double y = center.Y + radius * Math.Sin(radians);

            return new Point(x, y);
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
            Canvas.SetTop(circle, (DrawingCanvas.ActualHeight - (y * gridSpacing)) - circle.Height / 2);
            DrawingCanvas.Children.Add(circle);
        }
    }
}
