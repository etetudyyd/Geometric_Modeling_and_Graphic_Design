using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab3;
    public class PointControl
    {
        public Ellipse Visual { get; }
        public double X { get; set; }
        public double Y { get; set; }

        public PointControl(Point point, Canvas canvas)
        {
            X = point.X;
            Y = point.Y;

            Visual = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = Brushes.Red
            };

            Canvas.SetLeft(Visual, X - Visual.Width / 2);
            Canvas.SetTop(Visual, Y - Visual.Height / 2);
            canvas.Children.Add(Visual);
        }
    }