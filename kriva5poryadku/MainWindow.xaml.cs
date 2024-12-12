using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace kriva5poryadku;

 public partial class MainWindow : Window
    {
        // Контрольні точки
        private Point[] controlPoints = new Point[6];

        public MainWindow()
        {
            InitializeComponent();

            // Визначаємо контрольні точки
            /*controlPoints[0] = new Point(50, 350);
            controlPoints[1] = new Point(150, 50);
            controlPoints[2] = new Point(250, 150);
            controlPoints[3] = new Point(350, 300);
            controlPoints[4] = new Point(450, 100);
            controlPoints[5] = new Point(550, 350);*/

            controlPoints[0] = new Point(50, 100);
            controlPoints[1] = new Point(150, 50);
            controlPoints[2] = new Point(250, 50);
            controlPoints[3] = new Point(350, 50);
            controlPoints[4] = new Point(450, 50);
            controlPoints[5] = new Point(550, 100);
            // Малюємо контрольні точки та лінії
            DrawControlPoints();
            DrawBezierCurve();
        }

        // Малюємо контрольні точки та лінії, що їх з'єднують
        private void DrawControlPoints()
        {
            foreach (var point in controlPoints)
            {
                Ellipse ellipse = new Ellipse
                {
                    Fill = Brushes.Black,
                    Width = 10,
                    Height = 10
                };
                Canvas.SetLeft(ellipse, point.X - 5);
                Canvas.SetTop(ellipse, point.Y - 5);
                DrawingCanvas.Children.Add(ellipse);
            }

            for (int i = 0; i < controlPoints.Length - 1; i++)
            {
                Line line = new Line
                {
                    X1 = controlPoints[i].X,
                    Y1 = controlPoints[i].Y,
                    X2 = controlPoints[i + 1].X,
                    Y2 = controlPoints[i + 1].Y,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 1
                };
                DrawingCanvas.Children.Add(line);
            }
        }

        // Малюємо криву Безьє п'ятого порядку
        private void DrawBezierCurve()
        {
            Polyline bezierLine = new Polyline
            {
                Stroke = Brushes.Blue,
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };

            for (double t = 0; t <= 1; t += 0.01)
            {
                Point p = BezierCurve(t);
                bezierLine.Points.Add(p);
            }

            DrawingCanvas.Children.Add(bezierLine);
        }

        // Функція для обчислення точки кривої Безьє п'ятого порядку
        private Point BezierCurve(double t)
        {
            double x = Math.Pow(1 - t, 5) * controlPoints[0].X +
                       5 * t * Math.Pow(1 - t, 4) * controlPoints[1].X +
                       10 * Math.Pow(t, 2) * Math.Pow(1 - t, 3) * controlPoints[2].X +
                       10 * Math.Pow(t, 3) * Math.Pow(1 - t, 2) * controlPoints[3].X +
                       5 * Math.Pow(t, 4) * (1 - t) * controlPoints[4].X +
                       Math.Pow(t, 5) * controlPoints[5].X;

            double y = Math.Pow(1 - t, 5) * controlPoints[0].Y +
                       5 * t * Math.Pow(1 - t, 4) * controlPoints[1].Y +
                       10 * Math.Pow(t, 2) * Math.Pow(1 - t, 3) * controlPoints[2].Y +
                       10 * Math.Pow(t, 3) * Math.Pow(1 - t, 2) * controlPoints[3].Y +
                       5 * Math.Pow(t, 4) * (1 - t) * controlPoints[4].Y +
                       Math.Pow(t, 5) * controlPoints[5].Y;

            return new Point(x, y);
        }
    }