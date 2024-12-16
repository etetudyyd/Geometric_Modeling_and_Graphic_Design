using System.IO;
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
             
            //MainCanvas.LayoutTransform = new ScaleTransform(1, -1);
            InitializeControlPoints();
            RedrawCanvas();
        }
        
        static List<Point> ReadPointsFromFile(string filePath)
        {
            List<Point> points = new List<Point>();

            try
            {
                // Перевірка чи існує файл
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Файл не знайдено.");
                    return points;
                }

                // Читання файлу
                foreach (var line in File.ReadLines(filePath))
                {
                    // Розділяємо рядок на X і Y координати
                    var coordinates = line.Split(';');

                    if (coordinates.Length == 2)
                    {
                        try
                        {
                            // Перетворюємо координати у тип Point
                            double x = Convert.ToDouble(coordinates[0]);
                            double y = Convert.ToDouble(coordinates[1]);
                            points.Add(new Point(x, y));
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Невірний формат даних: {line}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Невірний формат рядка: {line}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сталася помилка при зчитуванні файлу: {ex.Message}");
            }

            return points;
        }
    

        private void InitializeControlPoints()
        {

            Points = ReadPointsFromFile("C:\\Users\\dimar\\RiderProjects\\Geometric_Modeling_and_Graphic_Design\\Lab3Test\\points.txt");
            
            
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

          for(int i = 0; i < Points.Count ; i++)
          {
              if (i % 5 == 0 &&  i != 0)
              {
                  // Отримання точок для побудови дуги
                  CreateCurve(
                      Points[i],
                      Points[i - 1], // Точка 1
                      Points[i - 2], // Точка 2
                      Points[i - 3], // Точка 3
                      Points[i - 4], // Точка 4
                      Points[i - 5]  ,
                      Brushes.Blue// Точка 5
                  );
                  
              }
          }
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
        
        private void Point_MouseUp(object sender, MouseButtonEventArgs e)
        {
            DraggingPoint = null;
        }

        private void Point_MouseMove(object sender, MouseEventArgs e)
        {
            if (DraggingPoint != null && e.LeftButton == MouseButtonState.Pressed)
            {
                int index = (int)DraggingPoint.Tag;
                Point position = e.GetPosition(MainCanvas);
                Title = $"X/px: {position.X:0.00}, Y/px: {position.Y:0.00}";
                // Оновлюємо положення точки
                Points[index] = position;

                // Забезпечуємо гладкість
                EnsureSmoothness(index);

                // Оновлюємо полотно
                RedrawCanvas();
            }
        }
        

        private void EnsureSmoothness(int updatedIndex)
        {

            int index = updatedIndex;
            
            while (updatedIndex>5)
            {
                updatedIndex -= 5;
            }

            for (int i = 1; i < Curves.Count - 1; i++)
            {
                var previusCurve = Curves[i - 1];
                var thisCurve = Curves[i];
                var nextCurve = Curves[i + 1];
                
                Vector tangent;
            
                if (updatedIndex == 4)
                {
                    // Друга умова гладкості: напрямок та довжина дотичних
                    tangent = previusCurve.P5 - previusCurve.P4;
                    // Дотична до першої кривої
                    Points[index + 2] = thisCurve.P0 + tangent; // Коригуємо r4^(2)
                }
                
                 if (updatedIndex == 1)
                {
                    /*
                     * 
                    double PLength = Math.Sqrt(Math.Pow(previusCurve.P5.X - previusCurve.P4.X, 2) + Math.Pow(previusCurve.P5.Y - previusCurve.P4.Y, 2));
                    
                    double deltax = thisCurve.P0.X - thisCurve.P1.X;
                    double deltay = thisCurve.P0.Y - thisCurve.P1.Y;
                    double distance = Math.Sqrt(deltax * deltax + deltay * deltay);
                    deltax /= distance;
                    deltay /= distance;

//Нова точка
                    Points[index - 2] = new Point(thisCurve.P0.X + PLength * deltax, thisCurve.P0.Y + PLength * deltay);

                     */                    
                    // Друга умова гладкості: напрямок та довжина дотичних
                    tangent = thisCurve.P0 - thisCurve.P1;

                    Console.WriteLine($"id-4 {Points[index - 2].X} ; {Points[index - 2].Y}");
                    Console.WriteLine($"id-2 {Points[index + 2].X} ; {Points[index + 2].Y}");
                    // Дотична до першої кривої

                    Points[index - 2] = thisCurve.P0 - tangent; // Коригуємо r4^(2)

                    Console.WriteLine($"id-4 final {Points[index - 2].X} ; {Points[index - 2].Y}"); // Дотична до першої кривої
                    Console.WriteLine($"id-2 final {Points[index + 2].X} ; {Points[index + 2].Y}"); // Дотична до першої кривої
                    
                }
               
            }
            
        }
    }
}
