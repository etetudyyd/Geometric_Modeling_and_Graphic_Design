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
using lr4;

namespace lr7;

public partial class MainWindow : Window
{
        private List<Line> Lines = new List<Line>();
        private double _angle = 60; // Кут повороту
        private double _currentAngle = 0; // Початковий напрямок
        private Point _currentPosition; // Початкова позиція для малювання
        private double CenterX;
        private double CenterY;
        private double MouseDX = 0;
        private double MouseDY = 0;
        
        

        public double GRIDNUM
        {
            get => gridnum;

            set
            {
                if (value > 0)
                    gridnum = value;
            }
        }
        private double gridnum = 50;
        
        public MainWindow()
        {
            InitializeComponent();
            DrawSierpinskiArrowhead();
        }

        private void DrawSierpinskiArrowhead()
        {
            // Початкові значення
            string axiom = "F"; 
            int iterations = 5; // Глибина фракталу
            double stepLength = 5; // Довжина лінії
            CenterX = FractalCanvas.ActualWidth / 2;
            CenterY = FractalCanvas.ActualHeight / 2;

            string result = GenerateLSystem(axiom, iterations);

            // Початкова позиція та кут
            _currentPosition = new Point(0, 0);
            _currentAngle = -60; // Початковий нахил

            // Проходження по L-системі
            foreach (char c in result)
            {
                if (c == 'F') // Намалювати лінію вперед
                {
                    Point newPosition = new Point(
                        _currentPosition.X + stepLength * Math.Cos(_currentAngle * Math.PI / 180),
                        _currentPosition.Y - stepLength * Math.Sin(_currentAngle * Math.PI / 180));

                    var line = DrawLine(_currentPosition, newPosition);
                    Lines.Add(line);
                    _currentPosition = newPosition;
                }
                else if (c == '+') // Поворот ліворуч
                {
                    _currentAngle += _angle;
                }
                else if (c == '-') // Поворот праворуч
                {
                    _currentAngle -= _angle;
                }
            }
            
            Transformations.ScaleLines(Lines, GRIDNUM);
            Transformations.ShiftLines(Lines, MouseDX + CenterX, MouseDY + CenterY);
        }

        // Генерує рядок для L-системи за вказаними правилами
        private string GenerateLSystem(string axiom, int iterations)
        {
            string result = axiom;

            for (int i = 0; i < iterations; i++)
            {
                string temp = "";

                foreach (char c in result)
                {
                    if (c == 'F') temp += "F-F+F"; // Правило для Наконечника Серпінського
                    else temp += c;
                }

                result = temp;
            }

            return result;
        }

        // Малює лінію на Canvas
        private Line DrawLine(Point start, Point end)
        {
            Line line = new Line
            {
                X1 = start.X,
                Y1 = start.Y,
                X2 = end.X,
                Y2 = end.Y,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

            FractalCanvas.Children.Add(line);
            return line;
        }
        
        private void MWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta < 0)
                GRIDNUM -= GRIDNUM * 0.2;
            else if (e.Delta > 0)
                GRIDNUM *= 1.2;
        }

        private Point ClickedPosition;
        
        private void MMove(object sender, MouseEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {
                MouseDX = e.GetPosition(FractalCanvas).X - ClickedPosition.X;
                MouseDY = e.GetPosition(FractalCanvas).Y - ClickedPosition.Y;
            }
        }
        
        private void RightMBDown(object sender, MouseButtonEventArgs e)
        {
            ClickedPosition = e.GetPosition(FractalCanvas);
            ClickedPosition.X -= MouseDX;
            ClickedPosition.Y -= MouseDY;
        }
}