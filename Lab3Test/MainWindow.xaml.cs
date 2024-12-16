using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lab3Test;

public partial class MainWindow : Window
{
    private readonly List<PointControl> Points = new();
    
    private readonly List<BezierCurve> Curves = new();
    private PointControl selectedPoint = null;
    private bool isDragging;
    private Point lastPosition;

    private double RotationX = 715;
    private double RotationY = 400;
    private double RotationAngle = 0;

    private const int Frames = 256;
    
    
    public MainWindow()
    {
        
        InitializeComponent();
        
        InitializePoints();
        
        foreach (var point in Points)
        {
            point.Visual.MouseDown += Point_MouseDown;
            point.Visual.MouseMove += Point_MouseMove;
            point.Visual.MouseUp += Point_MouseUp;
        }
    }
    
    
    
    private void InitializePoints()
    {
        
        DrawingCanvas.Children.Clear();
        Points.Clear();
        Curves.Clear();

        Point rotationCenter = new Point(RotationX, RotationY);
        
        PointControl point1 = new PointControl(530, 210, true, DrawingCanvas);
        PointControl point2 = new PointControl(874, 220, true, DrawingCanvas);
        PointControl point3 = new PointControl(870, 470, true, DrawingCanvas);
        PointControl point4 = new PointControl(585, 477, true, DrawingCanvas);
        PointControl point5 = new PointControl(470, 168, true, DrawingCanvas);
        PointControl point6 = new PointControl(930, 182, true, DrawingCanvas);
        PointControl point7 = new PointControl(914, 510, true, DrawingCanvas);
        PointControl point8 = new PointControl(538, 516, true, DrawingCanvas);
        PointControl point9 = new PointControl(1000, 154, true, DrawingCanvas);
        PointControl point10 = new PointControl(984, 470, true, DrawingCanvas);
        PointControl point11 = new PointControl(1077, 246, true, DrawingCanvas);
        PointControl point12 = new PointControl(1077, 342, true, DrawingCanvas);
        PointControl point13 = new PointControl(1004, 405, true, DrawingCanvas);
        PointControl point14 = new PointControl(662, 526, true, DrawingCanvas);
        PointControl point15 = new PointControl(793, 526, true, DrawingCanvas);
        PointControl point16 = new PointControl(587, 523, true, DrawingCanvas);
        PointControl point17 = new PointControl(979, 523, true, DrawingCanvas);
        PointControl point18 = new PointControl(918, 634, true, DrawingCanvas);
        PointControl point19 = new PointControl(462, 633, true, DrawingCanvas);
        PointControl point20 = new PointControl(462, 744, true, DrawingCanvas);
        PointControl point21 = new PointControl(921, 746, true, DrawingCanvas);
        PointControl point22 = new PointControl(986, 626, true, DrawingCanvas);
        PointControl point23 = new PointControl(782, 674, true, DrawingCanvas);
        PointControl point24 = new PointControl(841, 676, true, DrawingCanvas);
        PointControl point25 = new PointControl(876, 677, true, DrawingCanvas);
        PointControl point26 = new PointControl(1098, 650, true, DrawingCanvas);
        PointControl point27 = new PointControl(1065, 685, true, DrawingCanvas);
        PointControl point28 = new PointControl(1102, 748, true, DrawingCanvas);
        PointControl point29 = new PointControl(1138, 684, true, DrawingCanvas);
        PointControl point30 = new PointControl(886, 676, true, DrawingCanvas);
        
        point1 = EuclidRotation(point1, rotationCenter, RotationAngle);
        point2 = EuclidRotation(point2, rotationCenter, RotationAngle);
        point3 = EuclidRotation(point3, rotationCenter, RotationAngle);
        point4 = EuclidRotation(point4, rotationCenter, RotationAngle);
        point5 = EuclidRotation(point5, rotationCenter, RotationAngle);
        point6 = EuclidRotation(point6, rotationCenter, RotationAngle);
        point7 = EuclidRotation(point7, rotationCenter, RotationAngle);
        point8 = EuclidRotation(point8, rotationCenter, RotationAngle);
        point9 = EuclidRotation(point9, rotationCenter, RotationAngle);
        point10 = EuclidRotation(point10, rotationCenter, RotationAngle);
        point11 = EuclidRotation(point11, rotationCenter, RotationAngle);
        point12 = EuclidRotation(point12, rotationCenter, RotationAngle);
        point13 = EuclidRotation(point13, rotationCenter, RotationAngle);
        point14 = EuclidRotation(point14, rotationCenter, RotationAngle);
        point15 = EuclidRotation(point15, rotationCenter, RotationAngle);
        point16 = EuclidRotation(point16, rotationCenter, RotationAngle);
        point17 = EuclidRotation(point17, rotationCenter, RotationAngle);
        point18 = EuclidRotation(point18, rotationCenter, RotationAngle);
        point19 = EuclidRotation(point19, rotationCenter, RotationAngle);
        point20 = EuclidRotation(point20, rotationCenter, RotationAngle);
        point21 = EuclidRotation(point21, rotationCenter, RotationAngle);
        point22 = EuclidRotation(point22, rotationCenter, RotationAngle);
        point23 = EuclidRotation(point23, rotationCenter, RotationAngle);
        point24 = EuclidRotation(point24, rotationCenter, RotationAngle);
        point25 = EuclidRotation(point25, rotationCenter, RotationAngle);
        point26 = EuclidRotation(point26, rotationCenter, RotationAngle);
        point27 = EuclidRotation(point27, rotationCenter, RotationAngle);
        point28 = EuclidRotation(point28, rotationCenter, RotationAngle);
        point29 = EuclidRotation(point29, rotationCenter, RotationAngle);
        point30 = EuclidRotation(point30, rotationCenter, RotationAngle);
        
        // Додаємо вузлові точки
        
        Points.Add(point1);
        GenerateCurvePoints(point1, point2);
        Points.Add(point2);
        GenerateCurvePoints(point2, point3);
        Points.Add(point3);
        GenerateCurvePoints(point3, point4);
        Points.Add(point4);
        GenerateCurvePoints(point4, point1);
        Points.Add(point5);
        GenerateCurvePoints(point5, point6);
        Points.Add(point6);
        GenerateCurvePoints(point6, point7);
        Points.Add(point7);
        GenerateCurvePoints(point7, point8);
        Points.Add(point8);
        GenerateCurvePoints(point8, point5);
        GenerateCurvePoints(point5, point9);
        GenerateCurvePoints(point6, point9);
        GenerateCurvePoints(point7, point10);
        Points.Add(point9);
        GenerateCurvePoints(point9, point10);
        Points.Add(point10);
        GenerateCurvePoints(point9, point11);
        Points.Add(point11);
        GenerateCurvePoints(point11, point12);
        Points.Add(point12);
        GenerateCurvePoints(point12, point13);
        Points.Add(point13);
        Points.Add(point14);
        GenerateCurvePoints(point14, point15);
        Points.Add(point15);
        Points.Add(point16);
        GenerateCurvePoints(point16, point19);
        Points.Add(point17);
        GenerateCurvePoints(point17, point18);
        Points.Add(point18);
        GenerateCurvePoints(point18, point19);
        Points.Add(point19);
        Points.Add(point20);
        GenerateCurvePoints(point20, point21);
        Points.Add(point21);
        GenerateCurvePoints(point18, point21);
        GenerateCurvePoints(point19, point20);
        GenerateCurvePoints(point21, point22);
        Points.Add(point22);
        GenerateCurvePoints(point17, point22);
        Points.Add(point23);
        GenerateCurvePoints(point23, point24);
        Points.Add(point24);
        Points.Add(point25);
        GenerateCurvePoints(point25, point30);
        GenerateCurvePoints(point17, point26);
        Points.Add(point26);
        GenerateCurvePoints(point26, point27);
        Points.Add(point27);
        GenerateCurvePoints(point27, point28);
        Points.Add(point28);
        GenerateCurvePoints(point28, point29);
        Points.Add(point29);
        GenerateCurvePoints(point26, point29);
        GenerateCurvePoints(point27, point29);
        Points.Add(point30);
        
        WritePointsToFile(Points, "C:\\Users\\dimar\\RiderProjects\\Geometric_Modeling_and_Graphic_Design\\Lab3Test\\points.txt");

        foreach (var point in Points)
        {
            point.Visual.MouseDown += Point_MouseDown;
            point.Visual.MouseMove += Point_MouseMove;
            point.Visual.MouseUp += Point_MouseUp;
        }
    }


    private PointControl EuclidRotation(PointControl point, Point center, double angle)
    {
        double radians = angle * Math.PI / 180; // Convert degrees to radians
        double cosTheta = Math.Cos(radians);
        double sinTheta = Math.Sin(radians);

        // Apply the rotation formula
        double x = cosTheta * (point.X - center.X) - sinTheta * (point.Y - center.Y) + center.X;
        double y = sinTheta * (point.X - center.X) + cosTheta * (point.Y - center.Y) + center.Y;

        // Update the point's position
        point.X = x;
        point.Y = y;

        return point;
    }


private void Animation()
{
    var trianglePoints = GenerateTrianglePoints(); // Цільові точки
    var startPoints = Points.ToList(); // Початкові точки

    List<PointControl> curvePointList = new List<PointControl>();
    Dictionary<int, PointControl> finalPointList = new Dictionary<int, PointControl>();
    DispatcherTimer timer = new DispatcherTimer();
    int currentFrame = 0;

    timer.Interval = TimeSpan.FromMilliseconds(10); // Інтервал між кадрами
    timer.Tick += (sender, e) =>
    {
        if (currentFrame == Frames - 1)
        {
            // Зупинка анімації
            timer.Stop();

            DrawingCanvas.Children.Clear();

            Curves.Clear();
            Points.Clear();
            curvePointList.Clear();

            for (int i = 0; i <= startPoints.Count - 4; i++)
            {
                if (i == startPoints.Count - 4)
                {
                    double stepX11 = (trianglePoints[0].X - startPoints[0].X) / Frames;
                    double stepY11 = (trianglePoints[0].Y - startPoints[0].Y) / Frames;

                    double xi11 = startPoints[0].X + currentFrame * stepX11;
                    double yi11 = startPoints[0].Y + currentFrame * stepY11;

                    PointControl firstPoint1 = new PointControl(xi11, yi11, true, DrawingCanvas);
                    Points.Add(firstPoint1);
                    finalPointList[i] = firstPoint1;
                    
                        var arcPoints = new List<PointControl>
                        {
                            finalPointList[i],
                            finalPointList[i - 1], // Точка 1
                            finalPointList[i - 2], // Точка 2
                            finalPointList[i - 3], // Точка 3
                            finalPointList[i - 4], // Точка 4
                            finalPointList[i - 5]      // Точка 5
                        };
            
                    CreateCurve(arcPoints); 
                }
                else
                {
                // Розрахунок проміжних координат
                double stepX = (trianglePoints[i].X - startPoints[i].X) / Frames;
                double stepY = (trianglePoints[i].Y - startPoints[i].Y) / Frames;

                double xi = startPoints[i].X + currentFrame * stepX;
                double yi = startPoints[i].Y + currentFrame * stepY;

                
                
                // Додавання проміжної точки
                PointControl intermediatePoint = new PointControl(xi, yi, (i % 5 == 0 || i == 0), DrawingCanvas);
                Points.Add(intermediatePoint);
                finalPointList[i] = intermediatePoint;

                // Якщо індекс кратний 5, створюємо дугу
                if (i % 5 == 0 &&  i != 0)
                {
                    // Отримання точок для побудови дуги
                    var arcPoints = new List<PointControl>
                    {
                        finalPointList[i - 5],
                        finalPointList[i - 4], // Точка 1
                        finalPointList[i - 3], // Точка 2
                        finalPointList[i - 2], // Точка 3
                        finalPointList[i - 1], // Точка 4
                        finalPointList[i]      // Точка 5
                    };

                    // Створення дуги
                    CreateCurve(arcPoints);
                }
                    
                }
            }
            
            // Додавання точок у статичний шар
            foreach (var point in Points)
            {
                point.Visual.MouseDown += Point_MouseDown;
                point.Visual.MouseMove += Point_MouseMove;
                point.Visual.MouseUp += Point_MouseUp;
            }

            return;
        }

        // Очищення динамічного шару
        DrawingCanvas.Children.Clear();

        // Оновлення точок і кривих
        Points.Clear();
        curvePointList.Clear();

        for (int i = 0; i < startPoints.Count - 4; i++)
        {
            double stepX = (trianglePoints[i].X - startPoints[i].X) / Frames;
            double stepY = (trianglePoints[i].Y - startPoints[i].Y) / Frames;

            double xi = startPoints[i].X + currentFrame * stepX;
            double yi = startPoints[i].Y + currentFrame * stepY;

            PointControl intermediatePoint = new PointControl(xi, yi, (i % 5 == 0 || i == 0), DrawingCanvas);

            Points.Add(intermediatePoint);
            curvePointList.Add(intermediatePoint);

            if (i % 5 == 0)
            {
                CreateCurve(curvePointList);
                curvePointList.Clear();
                curvePointList.Add(intermediatePoint);
            }
        }

        // Замикання фігури
        double stepX1 = (trianglePoints[0].X - startPoints[0].X) / Frames;
        double stepY1 = (trianglePoints[0].Y - startPoints[0].Y) / Frames;

        double xi1 = startPoints[0].X + currentFrame * stepX1;
        double yi1 = startPoints[0].Y + currentFrame * stepY1;

        PointControl firstPoint = new PointControl(xi1, yi1, true, DrawingCanvas);

        curvePointList.Add(firstPoint);
        CreateCurve(curvePointList);

        currentFrame++;
    };

    timer.Start();
}
    
    
    private void GenerateCurvePoints(PointControl startPoint, PointControl endPoint)
    {
        List<PointControl> curvePoints = new List<PointControl> { startPoint };

        // Генеруємо 4 проміжні точки між startPoint та endPoint
        double stepX = (endPoint.X - startPoint.X) / 5;
        double stepY = (endPoint.Y - startPoint.Y) / 5;

        for (int i = 1; i < 5; i++) // Пропускаємо першу та останню точки
        {
            double xi = startPoint.X + i * stepX;
            double yi = startPoint.Y + i * stepY;

            PointControl intermediatePoint = new PointControl(xi, yi, false, DrawingCanvas);
            Points.Add(intermediatePoint);
            curvePoints.Add(intermediatePoint);
        }

        curvePoints.Add(endPoint);

        // Створюємо криву
        CreateCurve(curvePoints);
    }



    private void CreateBezier_Click(object sender, RoutedEventArgs e)
    {
        // Створюємо дві точки
        CreatePoint(100, 100, true);
        
        // Створюємо контрольну точку (для кривої Безьє 2-го порядку)
        CreatePoint(150, 125, false);
        CreatePoint(200, 150, false);
        CreatePoint(240, 175, false);
        CreatePoint(280, 125, false);
        
        CreatePoint(300, 100, true);
        
        // Малюємо криву Безьє
        CreateCurve(new List<PointControl> { Points[^6], Points[^5], Points[^4] ,Points[^3] ,Points[^2], Points[^1]});

        foreach (var point in Points)
        {
            point.Visual.MouseDown += Point_MouseDown;
            point.Visual.MouseMove += Point_MouseMove;
            point.Visual.MouseUp += Point_MouseUp;
        }
       
    }
    
    private void TogglePointsVisibility()
    {
        foreach (var point in Points)
        {
            if (point.Visual.Visibility == Visibility.Visible)
            {
                point.Visual.Visibility = Visibility.Hidden;
            }
            else
            {
                point.Visual.Visibility = Visibility.Visible;
            }
        }
    }

    private void TogglePointsVisibility_Click(object sender, RoutedEventArgs e)
    {
        TogglePointsVisibility();
    }

    private List<Point> GenerateTrianglePoints()
    {
        List<Point> trianglePoints = new List<Point>();

        // Вершини трикутника
        Point A = new Point(400, 100);
        Point B = new Point(200, 500);
        Point C = new Point(585, 500);

        int pointsPerSide = 52; // Кількість точок на кожній стороні

        // Генерація точок для сторони AB
        trianglePoints.AddRange(GeneratePointsOnLine(A, B, pointsPerSide));

        // Генерація точок для сторони BC
        trianglePoints.AddRange(GeneratePointsOnLine(B, C, pointsPerSide - 2));

        // Генерація точок для сторони CA
        trianglePoints.AddRange(GeneratePointsOnLine(C, A, pointsPerSide));


        return trianglePoints;
    }

    private List<Point> GeneratePointsOnLine(Point start, Point end, int count)
    {
        var points = new List<Point>();
        for (int i = 0; i <= count - 1; i++)
        {
            double t = (double)i / count; // Частка відстані
            double x = start.X + (end.X - start.X) * t;
            double y = start.Y + (end.Y - start.Y) * t;

            points.Add(new Point(x, y));

        }
        return points;
    }

    static void WritePointsToFile(List<PointControl> points, string filePath)
    {
        try
        {
            // Створюємо StreamWriter для запису в файл
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var point in points)
                {
                    // Записуємо координати кожної точки у файл
                    writer.WriteLine($"{point.X},{point.Y}");
                }
            }

            Console.WriteLine("Точки успішно записані у файл.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }
    
    private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        var mousePosition = e.GetPosition(DrawingCanvas);
        Title = $"X/px: {mousePosition.X:0.00}, Y/px: {mousePosition.Y:0.00}";
    }
    private void CreatePoint(double x, double y, bool isConnection)
    {
        Points.Add(new PointControl(x, y, isConnection, DrawingCanvas));
    }

    private void CreateCurve(List<PointControl> controlPoints)
    {
        Curves.Add(new BezierCurve(controlPoints, DrawingCanvas));
    }

    private void Point_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is Ellipse ellipse)
        {
            selectedPoint = Points.First(p => p.Visual == ellipse);
            isDragging = true;
            DraggingPoint = ellipse;
            lastPosition = e.GetPosition(DrawingCanvas);
            ellipse.CaptureMouse();
        }
    }

    public Ellipse DraggingPoint { get; set; }


   
    
    private void Point_MouseMove(object sender, MouseEventArgs e)
    {
        if (isDragging && selectedPoint != null)
        {
           
            Point currentPosition = e.GetPosition(DrawingCanvas);
            double offsetX = currentPosition.X - lastPosition.X;
            double offsetY = currentPosition.Y - lastPosition.Y;

            selectedPoint.UpdatePosition(selectedPoint.X + offsetX, selectedPoint.Y + offsetY);
            lastPosition = currentPosition;
            
            
            // Оновлюємо всі криві
            foreach (var curve in Curves)
            {
                curve.Draw();
            }
        }
    }

    private void EnsureSmoothness(int updatedIndex)
    {

        int index = updatedIndex;

        while (updatedIndex > 5)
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
                tangent = new Vector(thisCurve.ControlPoints[5].X - thisCurve.ControlPoints[4].X,
                    thisCurve.ControlPoints[5].Y - thisCurve.ControlPoints[4].Y);
                // Дотична до першої кривої
                Points[index + 2] = new PointControl(nextCurve.ControlPoints[0].X + tangent.X,
                    nextCurve.ControlPoints[0].Y + tangent.Y,
                    nextCurve.ControlPoints[1].IsConnection, DrawingCanvas); // Коригуємо r4^(2)
            }

            if (updatedIndex == 1)
            {
                // Друга умова гладкості: напрямок та довжина дотичних
                tangent = new Vector(thisCurve.ControlPoints[0].X - thisCurve.ControlPoints[1].X,
                    thisCurve.ControlPoints[0].Y - thisCurve.ControlPoints[1].Y);

                Console.WriteLine($"id-4 {Points[index - 2].X} ; {Points[index - 2].Y}");
                Console.WriteLine($"id-2 {Points[index + 2].X} ; {Points[index + 2].Y}");
                // Дотична до першої кривої

                Points[index - 2] = new PointControl(previusCurve.ControlPoints[0].X - tangent.X
                    , previusCurve.ControlPoints[0].Y - tangent.Y,
                    previusCurve.ControlPoints[4].IsConnection, DrawingCanvas); // Коригуємо r4^(2)

                Console.WriteLine(
                    $"id-4 final {Points[index - 2].X} ; {Points[index - 2].Y}"); // Дотична до першої кривої
                Console.WriteLine(
                    $"id-2 final {Points[index + 2].X} ; {Points[index + 2].Y}"); // Дотична до першої кривої

            }

        }
    }

    private void Point_MouseUp(object sender, MouseButtonEventArgs e)
    {
        isDragging = false;
        selectedPoint?.Visual.ReleaseMouseCapture();
        selectedPoint = null;
    }


    private void StartAnimation_Click(object sender, RoutedEventArgs e)
    {
       Animation();
    }


    private void RotateShape_Click(object sender, RoutedEventArgs e)
    {

        DrawingCanvas.Children.Clear();
        double.TryParse(RotationXInput.Text, out RotationX);
        double.TryParse(RotationYInput.Text, out RotationY);
        double.TryParse(AngleInput.Text, out RotationAngle);


        InitializePoints();

    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        InitializePoints();
    }
}