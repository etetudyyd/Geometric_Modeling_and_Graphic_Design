using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Lab3Test;

namespace Lab4
{
    public partial class MainWindow : Window
    {
        private List<Point> Points = new List<Point>();
        private Ellipse DraggingPoint = null;
        private readonly List<BezierSegment> Curves = new List<BezierSegment>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeControlPoints();
            RedrawCanvas();
        }

        private void InitializeControlPoints()
        {
            // Ініціалізація контрольних точок
            Points.Add(new Point(100, 300)); // r0^(1)
            Points.Add(new Point(150, 200)); // r1^(1)
            Points.Add(new Point(250, 100));
            Points.Add(new Point(300, 200));
            Points.Add(new Point(350, 300));// r2^(1)
            
            Points.Add(new Point(400, 200)); // r3^(1) = r0^(2)
            
            Points.Add(new Point(450, 100)); // r1^(2)
            Points.Add(new Point(500, 200)); // r2^(2)
            Points.Add(new Point(550, 300)); // r3^(2)
            Points.Add(new Point(600, 200));
            Points.Add(new Point(650, 100));
        }

        private void RedrawCanvas()
        {
            MainCanvas.Children.Clear();

            CreateBezierGeometry();

            // Малюємо контрольні точки
            for (int i = 0; i < Points.Count; i++)
            {
                Ellipse point = new Ellipse
                {
                    Width = 10,
                    Height = 10,
                    Fill = Brushes.Red,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1,
                    Tag = i // Індекс точки
                };

                Canvas.SetLeft(point, Points[i].X - 5);
                Canvas.SetTop(point, Points[i].Y - 5);

                point.MouseDown += Point_MouseDown;
                point.MouseMove += Point_MouseMove;
                point.MouseUp += Point_MouseUp;

                MainCanvas.Children.Add(point);
            }
        }

        private void CreateBezierGeometry()
        {

            // Перша частина кривої (1-й сегмент)
          /*  List<BezierSegment> segment1 = new List<BezierSegment>(ControlPoints[0], ControlPoints[1], ControlPoints[2], ControlPoints[3], ControlPoints[4], ControlPoints[5], true, MainCanvas);

            // Друга частина кривої (2-й сегмент)
            List<BezierSegment> segment2 = new List<BezierSegment>(ControlPoints[5], ControlPoints[6], ControlPoints[7], ControlPoints[8], ControlPoints[9], ControlPoints[10]);

            Curves.Add(segment1);
            Curves.Add(segment2);*/
            
            CreateCurve(Points[0], Points[1], Points[2], Points[3], Points[4], Points[5], Brushes.Blue);
            CreateCurve(Points[5], Points[6], Points[7], Points[8], Points[9], Points[10], Brushes.Green);
            
            
        }
        
        private void CreateCurve(Point p0, Point p1, Point p2, Point p3, Point p4, Point p5, Brush color)
        {
            Curves.Add(new BezierSegment(p0, p1, p2,
                p3, p4, p5, true, MainCanvas, color));
        }

        private void Point_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Ellipse ellipse)
            {
                DraggingPoint = ellipse;
            }
        }

        private void Point_MouseMove(object sender, MouseEventArgs e)
        {
            if (DraggingPoint != null && e.LeftButton == MouseButtonState.Pressed)
            {
                int index = (int)DraggingPoint.Tag;
                Point position = e.GetPosition(MainCanvas);

                // Оновлюємо положення точки
                Points[index] = position;

                // Забезпечуємо гладкість
                EnsureSmoothness(index);

                // Оновлюємо полотно
                RedrawCanvas();
            }
        }

        private void Point_MouseUp(object sender, MouseButtonEventArgs e)
        {
            DraggingPoint = null;
        }

        private void EnsureSmoothness(int updatedIndex)
        {

            for (int i = 1; i < Curves.Count; i++)
            {
                var thisCurve = Curves[i - 1];
                var nextCurve = Curves[i];

                //updatedIndex = updatedIndex / i * 5 + 1;
            
                if (updatedIndex % 4 == 0)
                {
                    // Друга умова гладкості: напрямок та довжина дотичних
                    Vector tangent1 = thisCurve.P5 - thisCurve.P4; // Дотична до першої кривої
                    Points[6] = nextCurve.P0 + tangent1; // Коригуємо r4^(2)
                }
                /*
                else if (updatedIndex == 2) // Оновлюється r2^(1)
                {
                    Vector tangent1 = Points[3] - Points[2];
                    Points[4] = Points[3] + tangent1;
                }
                else if (updatedIndex == 4) // Оновлюється r4^(2)
                {
                    Vector tangent2 = Points[4] - Points[3];
                    Points[2] = Points[3] - tangent2;
                }
            
                else if (updatedIndex == 4) // Оновлюється r4^(2)
                {
                    Vector tangent2 = Points[4] - Points[3];
                    Points[2] = Points[3] - tangent2;
                }
                */
            }
            
        }
    }
}
