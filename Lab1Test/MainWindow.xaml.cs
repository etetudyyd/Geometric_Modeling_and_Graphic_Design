
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Lab1Test.Core.Models;
using Line = Lab1Test.Core.Models.Line;
using Point = System.Windows.Point;

namespace Lab1Test;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    private static double pxPerCm = 35;
    private double centerLineLength = 135;
    private const double lineThickness = 0.5;
    private const double axisThickness = 2;
    
    private double largeCircleRadius = 35;
    private double smallCircle1Radius = 10;
    private double smallCircle2Radius = 10;
    
    private double bcRadius = 50;
    private double deRadius = 20;
    private double fgRadius = 50;
    private double haRadius = 20;
    
    
    private Dot Ol = new Dot();
    private Dot Oc = new Dot();
    private Dot Or = new Dot();
    
    
    private static Dot A = new Dot(1, 2);
    private static Dot B = new Dot(2, 2);
    private static Dot C = new Dot();
    private static Dot D = new Dot();
    private static Dot E = new Dot();
    private static Dot F = new Dot();
    private static Dot G = new Dot();
    private static Dot H = new Dot();
    

    private Circle centerCircle = new Circle();
    private Circle leftCircle = new Circle();
    private Circle rightCircle = new Circle();
    
    private Line ab = new Line(A, B, Brushes.Black, lineThickness);
    private Arc bc = new Arc();
    private Line cd = new Line(C, D, Brushes.Black, lineThickness);
    private Arc de = new Arc();
    private Line ef = new Line(E, F, Brushes.Black, lineThickness);
    private Arc fg = new Arc();
    private Line gh = new Line(G, H, Brushes.Black, lineThickness);
    private Arc ha = new Arc();
    
    
    public MainWindow()
    {
        InitializeComponent();
        DrawCoordinateSystem();
    }

    private void ApplySettings_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        double.TryParse(PxPerCmInput.Text, out pxPerCm);
        double.TryParse(LargeCircleDiametrInput.Text, out largeCircleRadius);
        double.TryParse(SmallCircle1DiametrInput.Text, out smallCircle1Radius);
        double.TryParse(SmallCircle2DiametrInput.Text, out smallCircle2Radius);
        double.TryParse(LineLengthInput.Text, out centerLineLength);

        double.TryParse(Bc.Text, out bcRadius);
        double.TryParse(De.Text, out deRadius);
        double.TryParse(Fg.Text, out fgRadius);
        double.TryParse(Ha.Text, out haRadius);

        DrawCoordinateSystem();
        DrawFigures();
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
        Point mousePosition = e.GetPosition(DrawingCanvas);
        double height = DrawingCanvas.ActualHeight;

        // Перетворюємо координати миші для відображення відносно лівого нижнього кута
        double xCoord = mousePosition.X;
        double yCoord = height - mousePosition.Y;
            
        double xCoordCm = mousePosition.X/pxPerCm;
        double yCoordCm = (height - mousePosition.Y)/pxPerCm;

        this.Title = $"X/px: {xCoord:0.00}, Y/px: {yCoord:0.00}    X/cm:{xCoordCm:0.00}, Y/cm:{yCoordCm:0.00}";   // Відображаємо координати
    }
    
    // Метод для малювання лінії на Canvas
    private void DrawLine(double x1, double y1, double x2, double y2, Brush color, double thickness)
    {
        // Використовуємо новий конструктор для створення лінії
        var customLine = new Line(x1, y1, x2, y2, color);

        // Створюємо WPF-лінію
        var wpfLine = new System.Windows.Shapes.Line()
        {
            X1 = customLine.StartDot.X,
            Y1 = customLine.StartDot.Y,
            X2 = customLine.EndDot.X,
            Y2 = customLine.EndDot.Y,
            Stroke = color,
            StrokeThickness = thickness
        };

        // Додаємо лінію до Canvas
        DrawingCanvas.Children.Add(wpfLine);
    }

    
    
    private void DrawCoordinateSystem()
    {
        DrawingCanvas.Children.Clear(); // Очищаємо Canvas перед малюванням

        double width = DrawingCanvas.ActualWidth;
        double height = DrawingCanvas.ActualHeight;

        // Малюємо сітку
        for (double x = 0; x <= width; x += pxPerCm)
        {
            DrawLine(x, 0, x, height, Brushes.LightGray, lineThickness); // Вертикальні лінії
        }

        for (double y = 0; y <= height; y += pxPerCm)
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

    private void DrawFigures()
    {
        DrawLine(PxToCm(A.X), GetY(PxToCm(A.Y)), PxToCm(B.X),GetY(PxToCm(B.Y)), Brushes.Blue, 1 );
    }

    private double GetY(double Y)
    {
        return DrawingCanvas.Height - Y;
    }

    private double PxToCm(double coord)
    {
        return coord * pxPerCm;
    }
}