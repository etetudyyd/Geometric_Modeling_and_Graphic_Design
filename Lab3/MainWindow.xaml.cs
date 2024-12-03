using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lab3
{
        public partial class MainWindow : Window
    {
        private Canvas _canvas;
        private List<PointControl> _points;
        private Path _bezierPath;

        public MainWindow()
        {
            InitializeComponent();
            _canvas = MainCanvas;
            _points = new List<PointControl>();

            InitializeBezierFigure();
        }

        private void InitializeBezierFigure()
        {
            _bezierPath = new Path
            {
                Stroke = Brushes.Blue,
                StrokeThickness = 2
            };

            var bezierGeometry = new PathGeometry();
            var bezierFigure = new PathFigure { StartPoint = new Point(100, 300) };

            // Генерація початкових точок кривої Безьє
            for (int i = 1; i <= 5; i++)
            {
                var controlPoint = new Point(100 + i * 100, 300 + (i % 2 == 0 ? -50 : 50));
                _points.Add(new PointControl(controlPoint, _canvas));
                bezierFigure.Segments.Add(new BezierSegment(
                    new Point(controlPoint.X - 30, controlPoint.Y - 30),
                    new Point(controlPoint.X + 30, controlPoint.Y + 30),
                    controlPoint,
                    true
                ));
            }

            bezierGeometry.Figures.Add(bezierFigure);
            _bezierPath.Data = bezierGeometry;

            _canvas.Children.Add(_bezierPath);
        }

        private void OnTransformButtonClick(object sender, RoutedEventArgs e)
        {
            TransformToTriangle();
        }

        private void TransformToTriangle()
        {
            // Отримання координат для трикутника
            var trianglePoints = GenerateTrianglePoints();

            for (int i = 0; i < _points.Count; i++)
            {
                if (i < trianglePoints.Count)
                    AnimatePointTo(_points[i], trianglePoints[i]);
            }
        }

        private List<Point> GenerateTrianglePoints()
        {
            var trianglePoints = new List<Point>();

            Point A = new Point(400, 100);
            Point B = new Point(200, 500);
            Point C = new Point(600, 500);

            int pointsPerSide = 2 * (_points.Count / 3);

            trianglePoints.AddRange(GeneratePointsOnLine(A, B, pointsPerSide));
            trianglePoints.AddRange(GeneratePointsOnLine(B, C, pointsPerSide));
            trianglePoints.AddRange(GeneratePointsOnLine(C, A, pointsPerSide));

            return trianglePoints;
        }

        private List<Point> GeneratePointsOnLine(Point start, Point end, int count)
        {
            var points = new List<Point>();
            for (int i = 0; i <= count; i++)
            {
                double t = (double)i / count;
                double x = start.X + (end.X - start.X) * t;
                double y = start.Y + (end.Y - start.Y) * t;
                points.Add(new Point(x, y));
            }
            return points;
        }

        private void AnimatePointTo(PointControl point, Point target)
        {
            var animationX = new DoubleAnimation
            {
                To = target.X,
                Duration = TimeSpan.FromSeconds(2),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            var animationY = new DoubleAnimation
            {
                To = target.Y,
                Duration = TimeSpan.FromSeconds(2),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            point.Visual.BeginAnimation(Canvas.LeftProperty, animationX);
            point.Visual.BeginAnimation(Canvas.TopProperty, animationY);

            animationX.Completed += (s, e) =>
            {
                point.X = target.X;
                point.Y = target.Y;
            };
        }
    }
}
