
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Lab1Test.Core.Models;
using Line = Lab1Test.Core.Models.Line;
using Point = System.Windows.Point;

namespace Lab1Test;

public partial class MainWindow : Window
{
    private static double _pxPerCm = 2;
    private static double _centerLineLength = 13.5;
    private const double LineThickness = 0.5;
    private double AxisThickness = 2*_pxPerCm;
    private static double _margin = _pxPerCm*25;
    
    private double rotationAngle;
    private double rotationX = 15.0;
    private double rotationY = 10.0;
    
    private double locationX = 15.0;
    private double locationY = 10.0;

    private double xX = 1;
    private double yX = 0;
    private double xY = 0;
    private double yY = 1;
    private double x0 = 0;
    private double y0 = 0;
    
    private static double _largeCircleRadius = 3.5;
    private static double _leftCircleRadius = 1.0;
    private static double _rightCircleRadius = 1.0;
    
    private static double bcRadius = 5.0;
    private static double deRadius = 2.0;
    private static double fgRadius = 5.0;
    private static double haRadius = 2.0;

    
    public MainWindow()
    {
        InitializeComponent();
        DrawCoordinateSystem();
    }

    #region ApplySettings
    
    private void ApplySettings_Click(object sender, RoutedEventArgs e)
    { 
        double.TryParse(LargeCircleDiametrInput.Text, out _largeCircleRadius);
        double.TryParse(SmallCircle1DiametrInput.Text, out _leftCircleRadius);
        double.TryParse(SmallCircle2DiametrInput.Text, out _rightCircleRadius);
        double.TryParse(LineLengthInput.Text, out _centerLineLength);

        double.TryParse(Bc.Text, out bcRadius);
        double.TryParse(De.Text, out deRadius);
        double.TryParse(Fg.Text, out fgRadius);
        double.TryParse(Ha.Text, out haRadius);

        DrawCoordinateSystem();
        DrawFigures();
    }
    
    private void ApplyRotation_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо кут обертання з поля вводу
        double.TryParse(RotationAngleInput.Text, out rotationAngle);
        double.TryParse(RotationXInput.Text, out rotationX);
        double.TryParse(RotationYInput.Text, out rotationY);
        // Оновлюємо фігури після зміни кута обертання
        DrawCoordinateSystem();
        DrawFigures();
    }
    
    private void ApplyLocation_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо кут обертання з поля вводу
        double.TryParse(LocationXInput.Text, out locationX);
        double.TryParse(LocationYInput.Text, out locationY);
        // Оновлюємо фігури після зміни кута обертання
        DrawCoordinateSystem();
        DrawFigures();
    }


    
    private void ApplySettingsPxPerCm_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        double.TryParse(PxPerCmInput.Text, out _pxPerCm);
        
        DrawCoordinateSystem();
        DrawFigures();
        
       
    }
    
    
    private void ApplyAffineTransformation_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        double.TryParse(xXInput.Text, out xX);
        double.TryParse(yXInput.Text, out yX);
        double.TryParse(xYInput.Text, out xY);
        double.TryParse(yYInput.Text, out yY);
        double.TryParse(x0Input.Text, out x0);
        double.TryParse(y0Input.Text, out y0);
        
        DrawCoordinateSystem();
        DrawFigures();
        
        
    }
 
    
    private void ApplyDefault_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        _pxPerCm = 3;
        rotationX = 150;
        rotationY = 150;
        locationX = 100;
        locationY = 60;
        _largeCircleRadius = 35;
        _leftCircleRadius = 10;
        _rightCircleRadius = 10;
        bcRadius = 50;
        deRadius = 20;
        fgRadius = 50;
        haRadius = 20;
       
        DrawCoordinateSystem();
        DrawFigures();
    }

    #endregion
    
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        DrawFigures(); // Малюємо фігури
        DrawCoordinateSystem(); // Малюємо координатну систему після завантаження
         
    }
    
    
    private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        Point mousePosition = e.GetPosition(DrawingCanvas);
        double height = DrawingCanvas.ActualHeight;

        // Перетворюємо координати миші для відображення відносно лівого нижнього кута
        double xCoord = mousePosition.X - _margin;
        double yCoord = height - mousePosition.Y - _margin;

        // Враховуємо змінні xX, xY, yX, yY при перетворенні координат
        //double transformedXCoord = (xCoord - xY) / xX; // Віднімаємо xY та ділимо на xX
        //double transformedYCoord = (yCoord - yY) / yX; // Віднімаємо yY та ділимо на yX

        // Перетворюємо у сантиметри, враховуючи значення _pxPerCm
        double xCoordCm = xCoord / _pxPerCm;
        double yCoordCm = yCoord / _pxPerCm;

        // Відображаємо координати в заголовку вікна
        // X:{transformedXCoord:0.00}, Y: {transformedYCoord:0.00}
        Title = $"X/px: {xCoord:0.00}, Y/px: {yCoord:0.00}       X/cm: {xCoordCm:0.00}, Y/cm: {yCoordCm:0.00}    ";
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
        // Очищаємо Canvas перед малюванням
        DrawingCanvas.Children.Clear();
        
        double width = DrawingCanvas.ActualWidth;
        double height = DrawingCanvas.ActualHeight;
        
        double yCount = height - _margin;
        double yCounter = -1;

        for (double x = _margin; x <= width; x += _pxPerCm*xX)
        {
            DrawLine(x, yCount, x + CmToPx(xX), yCount - CmToPx(yX), Brushes.LimeGreen, AxisThickness);
            yCount -= CmToPx(yX);
            yCounter++;
        }
        
        for (double y = height - _margin; y >= _margin; y -= _pxPerCm * yY)
        {
            DrawLine(_margin, y, width - _margin, y - yCounter*CmToPx(yX), Brushes.LightGray, LineThickness);
        }
        
        double xCount = _margin;
        double xCounter = -1;

        for (double y = height-_margin; y >= _margin; y -= _pxPerCm * yY)
        {
            DrawLine(xCount, y, xCount + CmToPx(xY), y - CmToPx(yY), Brushes.Red, AxisThickness);
            xCount += CmToPx(xY);
            xCounter++;
        }

        for (double x = _margin; x <= width; x += _pxPerCm * xX)
        {
            DrawLine(x - xCounter*CmToPx(xY), height - _margin, x, _margin, Brushes.LightGray, LineThickness); // Вертикальні лінії
        }
       
       
        // Додаємо точки на осях
        DrawDot(ShapeCmToPx(x0), GetY(ShapeCmToPx(y0)), CmToPx(2)/_pxPerCm,  Brushes.Black, AxisThickness);
        
        DrawDot(ShapeCmToPx(xX), GetY(ShapeCmToPx(yX)), CmToPx(2/_pxPerCm), Brushes.LimeGreen, AxisThickness);

        DrawDot(ShapeCmToPx(xY), GetY(ShapeCmToPx(yY)), CmToPx(2/_pxPerCm), Brushes.Red, AxisThickness);
    }
    
    
  
 
    private void DrawArc(double x, double y, double radius, double startAngle, double endAngle, Brush color, double thickness,double[][] matrixAffine)
    {
        Arc arc = new Arc(startAngle, endAngle, new Dot(x, y), radius);

        for (int i = (int)startAngle; i < endAngle; ++i)
        {
            double rad1 = degToRad(i);
            double rad2 = degToRad(i + 1);

            Dot Pbeg = new Dot(
                arc.Center.X + arc.Radius * Math.Cos(rad1),
                arc.Center.Y - arc.Radius * Math.Sin(rad1)
            );

            Dot Pend = new Dot(
                arc.Center.X + arc.Radius * Math.Cos(rad2),
                arc.Center.Y - arc.Radius * Math.Sin(rad2)
            );
            
            Pbeg = AffineTransformationCircle(Pbeg, matrixAffine);
            Pend = AffineTransformationCircle(Pend, matrixAffine);
            
            DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
        }
    }

    private void DrawCircle(double x, double y, double radius, Brush color, double thickness, double[][] matrixAffine)
    {
        // Створюємо об'єкт Circle з центром у (x, y) та заданим радіусом
        Circle circle = new Circle(new Dot(x, y), radius);

        // Пройдемо по колу, малюючи кожен сегмент як лінію
        for (int i = 360; i > 0; --i)
        {
            double rad1 = degToRad(i);
            double rad2 = degToRad(i + 1);

            Dot Pbeg = new Dot(
                circle.Center.X + radius * Math.Cos(rad1),
                circle.Center.Y - radius * Math.Sin(rad1)
            );

            Dot Pend = new Dot(
                circle.Center.X + radius * Math.Cos(rad2),
                circle.Center.Y - radius * Math.Sin(rad2)
            );

            Pbeg = AffineTransformationCircle(Pbeg, matrixAffine);
            Pend = AffineTransformationCircle(Pend, matrixAffine);

            if (i%90 == 0)
            {
                Console.WriteLine($"Angle: {i}");
                Console.WriteLine($"({Pbeg.X}, {GetY(Pbeg.Y)})");
                Console.WriteLine($"({Pend.X}, {GetY(Pend.Y)})");

            }
            DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
        }
    }
    
    private void DrawDot(double x, double y, double radius, Brush color, double thickness)
    {
        // Створюємо об'єкт Circle з центром у (x, y) та заданим радіусом
        Circle circle = new Circle(new Dot(x, y), radius);

        // Пройдемо по колу, малюючи кожен сегмент як лінію
        for (int i = 0; i < 360; ++i)
        {
            double rad1 = degToRad(i);
            double rad2 = degToRad(i + 1);

            Dot Pbeg = new Dot(
                circle.Center.X + radius * Math.Cos(rad1),
                circle.Center.Y + radius * Math.Sin(rad1)
            );

            Dot Pend = new Dot(
                circle.Center.X + radius * Math.Cos(rad2),
                circle.Center.Y - radius * Math.Sin(rad2)
            );

            DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
        }
    }

// Допоміжний метод для перетворення градусів у радіани
    private double degToRad(double degrees)
    {
        return degrees * (Math.PI / 180);
    }

    private Dot AffineTransformation(Dot point, double[][] transformationMatrix)
    {
        double newX = transformationMatrix[0][0] * point.X + transformationMatrix[1][0] * point.Y + transformationMatrix[2][0]*1;
        double newY = transformationMatrix[0][1] * point.X + transformationMatrix[1][1] * point.Y + transformationMatrix[2][1]*1;
        
        return new Dot(newX, newY);
    }
    
    private Dot AffineTransformationCircle(Dot point, double[][] transformationMatrix)
    {
        double newX = transformationMatrix[0][0] * point.X + transformationMatrix[1][0] * point.Y + transformationMatrix[2][0]*1;
        double newY = -transformationMatrix[0][1] * point.X + transformationMatrix[1][1] * point.Y + transformationMatrix[2][1]*1;
        
        return new Dot(newX, newY);
    }


    private void DrawFigures()
    {
        
        
        double[][] matrixAffine =
        [
            [xX, yX, 0],
            [xY, yY, 0],
            [x0, y0, 1]
        ];
        

/*
        Dot dotArc1 = new Dot(CmToPx(2.5), CmToPx(4));
        Dot dotArc2 = new Dot(CmToPx(2.5), CmToPx(1));
        
        DrawArc(ShapeCmToPx(dotArc1.X/_pxPerCm), GetY(ShapeCmToPx(dotArc1.Y/_pxPerCm)),CmToPx(1.5), 0, 180, Brushes.Black, LineThickness, matrixAffine);
        DrawArc(ShapeCmToPx(dotArc2.X/_pxPerCm), GetY(ShapeCmToPx(dotArc2.Y/_pxPerCm)),CmToPx(1.5), 180, 360, Brushes.Black, LineThickness, matrixAffine);
        (Dot startPoint, Dot endPoint) arcpoints1 = GetArcEndPoints(dotArc1, 1.5, 0, 180);
        (Dot startPoint, Dot endPoint)arcpoints2 = GetArcEndPoints(dotArc2, 1.5, 180, 360);
        
        DrawLine(ShapeCmToPx(arcpoints1.startPoint.X/_pxPerCm), GetY(ShapeCmToPx(arcpoints1.startPoint.Y/_pxPerCm)),
            ShapeCmToPx(arcpoints2.endPoint.X/_pxPerCm), GetY(ShapeCmToPx(arcpoints2.endPoint.Y/_pxPerCm)), Brushes.Blue, LineThickness);
        
        DrawLine(ShapeCmToPx(arcpoints1.endPoint.X/_pxPerCm), GetY(ShapeCmToPx(arcpoints1.endPoint.Y/_pxPerCm)),
            ShapeCmToPx(arcpoints2.startPoint.X/_pxPerCm), GetY(ShapeCmToPx(arcpoints2.startPoint.Y/_pxPerCm)), Brushes.Blue, LineThickness);
        Dot dot1 = new Dot(CmToPx(1), CmToPx(1));
        Dot dot2 = new Dot(CmToPx(1), CmToPx(4));
        dot1 = AffineTransformation(dot1, matrixAffine);
        dot2 = AffineTransformation(dot2, matrixAffine);
        Console.WriteLine($"dot1 = {dot1.X}:{dot1.Y}");
        Console.WriteLine($"dot2 = {dot2.X}:{dot2.Y}");
        
        DrawLine(ShapeCmToPx(dot1.X/_pxPerCm), GetY(ShapeCmToPx(dot1.Y/_pxPerCm)), ShapeCmToPx(dot2.X/_pxPerCm), GetY(ShapeCmToPx(dot2.Y/_pxPerCm)), Brushes.Blue, LineThickness);
        
        Dot dot3 = new Dot(CmToPx(4), CmToPx(4));
        Dot dot4 = new Dot(CmToPx(1), CmToPx(4));
        dot3 = AffineTransformation(dot3, matrixAffine);
        dot4 = AffineTransformation(dot4, matrixAffine);
        Console.WriteLine($"dot1 = {dot1.X}:{dot1.Y}");
        Console.WriteLine($"dot2 = {dot2.X}:{dot2.Y}");
        
        DrawLine(ShapeCmToPx(dot3.X/_pxPerCm), GetY(ShapeCmToPx(dot3.Y/_pxPerCm)), ShapeCmToPx(dot4.X/_pxPerCm), GetY(ShapeCmToPx(dot4.Y/_pxPerCm)), Brushes.Blue, LineThickness);
        
        Dot dot5 = new Dot(CmToPx(4), CmToPx(1));
        Dot dot6 = new Dot(CmToPx(1), CmToPx(1));
        dot5 = AffineTransformation(dot5, matrixAffine);
        dot6 = AffineTransformation(dot6, matrixAffine);
        Console.WriteLine($"dot1 = {dot1.X}:{dot1.Y}");
        Console.WriteLine($"dot2 = {dot2.X}:{dot2.Y}");
        
        DrawLine(ShapeCmToPx(dot5.X/_pxPerCm), GetY(ShapeCmToPx(dot5.Y/_pxPerCm)), ShapeCmToPx(dot6.X/_pxPerCm), GetY(ShapeCmToPx(dot6.Y/_pxPerCm)), Brushes.Blue, LineThickness);
        
        Dot dot7 = new Dot(CmToPx(4), CmToPx(4));
        Dot dot8 = new Dot(CmToPx(4), CmToPx(1));
        dot7 = AffineTransformation(dot7, matrixAffine);
        dot8 = AffineTransformation(dot8, matrixAffine);
        Console.WriteLine($"dot1 = {dot7.X}:{dot1.Y}");
        Console.WriteLine($"dot2 = {dot8.X}:{dot2.Y}");
        
        DrawLine(ShapeCmToPx(dot7.X/_pxPerCm), GetY(ShapeCmToPx(dot7.Y/_pxPerCm)), ShapeCmToPx(dot8.X/_pxPerCm), GetY(ShapeCmToPx(dot8.Y/_pxPerCm)), Brushes.Blue, LineThickness);
        
        
        DrawCircle(ShapeCmToPx(2.5), GetY(ShapeCmToPx(2.5)), CmToPx(1.5), Brushes.Brown, LineThickness, matrixAffine);
       */
        
        Dot p = new Dot(rotationX, rotationY);
        p = AffineTransformation(p, matrixAffine);

        Dot transformOc = AffineTransformation(new Dot(locationX, locationY), matrixAffine);
        
        Dot Oc = new Dot(transformOc.X, transformOc.Y);
        Oc = AffineTransformation(Oc, matrixAffine);
        Dot Ol = new Dot(Oc.X - _centerLineLength/2, Oc.Y);
        Ol = AffineTransformation(Ol, matrixAffine);
        Dot Or = new Dot(Oc.X + _centerLineLength/2, Oc.Y);
        Or = AffineTransformation(Or, matrixAffine);

        
        Circle centerCircle = new Circle(Oc, _largeCircleRadius);
        Circle leftCircle = new Circle(Ol, _leftCircleRadius);
        Circle rightCircle = new Circle(Or, _rightCircleRadius);
        Circle rotateDot = new Circle(p, 1);
        
        DrawCircle(ShapeCmToPx(rotateDot.Center.X), GetY(ShapeCmToPx(rotateDot.Center.Y)), CmToPx(rotateDot.Radius/_pxPerCm), Brushes.BlueViolet, LineThickness, matrixAffine);
   
        if (_centerLineLength/2 < _largeCircleRadius + leftCircle.Radius)
        {
            _centerLineLength = (_largeCircleRadius + leftCircle.Radius)*2;
        }
        else if (_centerLineLength/2 < _largeCircleRadius + rightCircle.Radius)
        {
            _centerLineLength = (_largeCircleRadius + rightCircle.Radius)*2;
        }
        
        Ol = RotatePoint(new Dot(Oc.X - _centerLineLength/2, Oc.Y), p, rotationAngle);
        Or = RotatePoint(new Dot(Oc.X + _centerLineLength/2, Oc.Y), p, rotationAngle);
        Oc = RotatePoint(new Dot(locationX, locationY), p, rotationAngle);
        
        leftCircle = new Circle(Ol, _leftCircleRadius);
        rightCircle = new Circle(Or, _rightCircleRadius);
        
        Arc bc = new Arc(70, 110, Oc, bcRadius);
        Arc de1 = new Arc(310, 360, Or, deRadius);
        Arc de2 = new Arc(0, 50, Or, deRadius);
        Arc fg = new Arc(250, 290, Oc,fgRadius);
        Arc ha = new Arc(130, 230, Ol,haRadius);
        
        DrawCircle(ShapeCmToPx(Oc.X), GetY(ShapeCmToPx(Oc.Y)), CmToPx(centerCircle.Radius), Brushes.Black, LineThickness, matrixAffine);
        
        var bcDots = GetArcEndPoints(bc.Center, bc.Radius, bc.StartAngle, bc.EndAngle);
        var fgDots= GetArcEndPoints(fg.Center, fg.Radius, fg.StartAngle, fg.EndAngle);
        
        Dot C = RotatePoint(bcDots.startPoint, p, rotationAngle);
        Dot B = RotatePoint(bcDots.endPoint,  p, rotationAngle);
        Dot G = RotatePoint(fgDots.startPoint, p, rotationAngle);
        Dot F = RotatePoint(fgDots.endPoint, p, rotationAngle);
        
        double adjustedStartAngle3 = (bc.StartAngle - rotationAngle) % 360;
        double adjustedEndAngle3 = (bc.EndAngle - rotationAngle) % 360;
        double adjustedStartAngle4 = (fg.StartAngle - rotationAngle) % 360;
        double adjustedEndAngle4 = (fg.EndAngle - rotationAngle) % 360;
        
        if (bc.Radius < _largeCircleRadius || fg.Radius < _largeCircleRadius)
        {
            
            bcDots = GetArcEndPoints(Oc, _largeCircleRadius, adjustedStartAngle3, adjustedEndAngle3);
            fgDots = GetArcEndPoints(Oc, _largeCircleRadius, adjustedStartAngle4, adjustedEndAngle4);
            
            C = bcDots.startPoint;
            B = bcDots.endPoint;
            G = fgDots.startPoint;
            F = fgDots.endPoint;
            
            DrawArc(ShapeCmToPx(bc.Center.X), GetY(ShapeCmToPx(bc.Center.Y)),CmToPx(centerCircle.Radius), adjustedStartAngle3, adjustedEndAngle3, Brushes.Black, LineThickness, matrixAffine);
            DrawArc(ShapeCmToPx(fg.Center.X), GetY(ShapeCmToPx(fg.Center.Y)),CmToPx(centerCircle.Radius), adjustedStartAngle4, adjustedEndAngle4, Brushes.Black, LineThickness, matrixAffine );
        }
        else
        {
            bcDots = GetArcEndPoints(Oc, bc.Radius, adjustedStartAngle3, adjustedEndAngle3);
            fgDots = GetArcEndPoints(Oc, fg.Radius, adjustedStartAngle4, adjustedEndAngle4);
            
            C = bcDots.startPoint;
            B = bcDots.endPoint;
            G = fgDots.startPoint;
            F = fgDots.endPoint;
            
            DrawRotatedArc(bc,rotationAngle, bc.Radius, matrixAffine);
            DrawRotatedArc(fg, rotationAngle, fg.Radius, matrixAffine);
        }
        
        DrawCircle(ShapeCmToPx(Ol.X), GetY(ShapeCmToPx(Ol.Y)), CmToPx(leftCircle.Radius), Brushes.Green, LineThickness, matrixAffine);
        DrawCircle(ShapeCmToPx(Or.X), GetY(ShapeCmToPx(Or.Y)), CmToPx(rightCircle.Radius), Brushes.Red, LineThickness, matrixAffine);
        
        var deDots1 = GetArcEndPoints(de1.Center, de1.Radius, de1.StartAngle, de1.EndAngle);
        var deDots11 = GetArcEndPoints(de2.Center, de2.Radius, de2.StartAngle, de2.EndAngle);
        var haDots2= GetArcEndPoints(ha.Center, ha.Radius, ha.StartAngle, ha.EndAngle);
        
        double adjustedStartAngle1 = (310 - rotationAngle) % 360;
        double adjustedEndAngle1 = (360 - rotationAngle) % 360;
        double adjustedStartAngle11 = (0 - rotationAngle) % 360;
        double adjustedEndAngle11 = (50 - rotationAngle) % 360;
        double adjustedStartAngle2 = (130 - rotationAngle) % 360;
        double adjustedEndAngle2 = (230 - rotationAngle) % 360;
        
        Dot H = RotatePoint(haDots2.endPoint, p, rotationAngle);
        Dot E =  RotatePoint(deDots1.startPoint, p, rotationAngle);
        Dot D =  RotatePoint(deDots11.endPoint , p, rotationAngle);
        Dot A =  RotatePoint(haDots2.startPoint , p, rotationAngle);

        if (de1.Radius < rightCircle.Radius && ha.Radius > leftCircle.Radius)
        {
            
            deDots1 = GetArcEndPoints(de1.Center, rightCircle.Radius, adjustedStartAngle1, adjustedEndAngle1);
            deDots11 = GetArcEndPoints(de2.Center, rightCircle.Radius, adjustedStartAngle11, adjustedEndAngle11);
            haDots2 = GetArcEndPoints(ha.Center, ha.Radius, adjustedStartAngle2, adjustedEndAngle2);
                
             H = haDots2.endPoint;
             E = deDots1.startPoint;
             D = deDots11.endPoint;
             A = haDots2.startPoint;
            
             DrawRotatedArc(de1, rotationAngle, rightCircle.Radius, matrixAffine);
             DrawRotatedArc(de2, rotationAngle, rightCircle.Radius, matrixAffine);
             DrawRotatedArc(ha, rotationAngle, ha.Radius, matrixAffine);
             
             
        }
        
        else if (ha.Radius < leftCircle.Radius && de1.Radius > rightCircle.Radius)
        {
           
            deDots1 = GetArcEndPoints(de1.Center, de1.Radius, adjustedStartAngle1, adjustedEndAngle1);
            deDots11 = GetArcEndPoints(de2.Center, de2.Radius, adjustedStartAngle11, adjustedEndAngle11);
            haDots2 = GetArcEndPoints(ha.Center, leftCircle.Radius, adjustedStartAngle2, adjustedEndAngle2);
                
            H = haDots2.endPoint;
            E = deDots1.startPoint;
            D = deDots11.endPoint;
            A = haDots2.startPoint;
            
            DrawRotatedArc(de1, rotationAngle, de1.Radius, matrixAffine);
            DrawRotatedArc(de2, rotationAngle, de2.Radius, matrixAffine);
            DrawRotatedArc(ha, rotationAngle, leftCircle.Radius, matrixAffine);
            
        }
        else if (ha.Radius < rightCircle.Radius && de1.Radius < leftCircle.Radius)
        {
            deDots1 = GetArcEndPoints(de1.Center, rightCircle.Radius, adjustedStartAngle1, adjustedEndAngle1);
            deDots11 = GetArcEndPoints(de2.Center, rightCircle.Radius, adjustedStartAngle11, adjustedEndAngle11);
            haDots2 = GetArcEndPoints(ha.Center, leftCircle.Radius, adjustedStartAngle2, adjustedEndAngle2);
                
            H = haDots2.endPoint;
            E = deDots1.startPoint;
            D = deDots11.endPoint;
            A = haDots2.startPoint;
            
            
            DrawRotatedArc(de1, rotationAngle, rightCircle.Radius, matrixAffine);
            DrawRotatedArc(de2, rotationAngle, rightCircle.Radius, matrixAffine);
            DrawRotatedArc(ha, rotationAngle, leftCircle.Radius, matrixAffine);
        }
        else
        {
            deDots1 = GetArcEndPoints(de1.Center, de1.Radius, adjustedStartAngle1, adjustedEndAngle1);
            deDots11 = GetArcEndPoints(de2.Center, de2.Radius, adjustedStartAngle11, adjustedEndAngle11);
            haDots2 = GetArcEndPoints(ha.Center, ha.Radius, adjustedStartAngle2, adjustedEndAngle2);


            H = haDots2.endPoint;
            E = deDots1.startPoint;
            D = deDots11.endPoint;
            A = haDots2.startPoint;

            DrawRotatedArc(de1, rotationAngle, de1.Radius, matrixAffine);
            DrawRotatedArc(de2, rotationAngle, de2.Radius, matrixAffine);
            DrawRotatedArc(ha, rotationAngle, ha.Radius, matrixAffine);
        }


        Line ab = new Line(A, B, Brushes.Blue, LineThickness);
        Line cd = new Line(C, D, Brushes.Green, LineThickness);
        Line ef = new Line(E, F, Brushes.Red, LineThickness);
        Line gh = new Line(G, H, Brushes.DeepPink, LineThickness);
        

        UpdateLineCoordinates(ab.StartDot, ab.EndDot, ab.Stroke);
        UpdateLineCoordinates(cd.StartDot, cd.EndDot, cd.Stroke);
        UpdateLineCoordinates(ef.StartDot, ef.EndDot, ef.Stroke);
        UpdateLineCoordinates(gh.StartDot, gh.EndDot, gh.Stroke);
        

    
    }

    
    #region Line and Coords operations

    
    private void DrawRotatedArc(Arc arc, double rotationAngle, double radius, double[][] matrixAffine)
    {
        // Оновлюємо кути дуги
        double adjustedStartAngle = (arc.StartAngle + rotationAngle) % 360;
        double adjustedEndAngle = (arc.EndAngle + rotationAngle) % 360;

        if (adjustedStartAngle < 0) adjustedStartAngle += 360;
        if (adjustedEndAngle < 0) adjustedEndAngle += 360;

        // Перевіряємо, чи дуга перетинає межу 360 градусів
        if (adjustedEndAngle < adjustedStartAngle)
        {
            // Малюємо дві частини дуги: від стартового кута до 360 і від 0 до кінцевого кута
            DrawArc(ShapeCmToPx(arc.Center.X), GetY(ShapeCmToPx(arc.Center.Y)), CmToPx(radius), adjustedStartAngle, 360, Brushes.Black, LineThickness, matrixAffine);
            DrawArc(ShapeCmToPx(arc.Center.X), GetY(ShapeCmToPx(arc.Center.Y)), CmToPx(radius), 0, adjustedEndAngle, Brushes.Black, LineThickness, matrixAffine);
        }
        else
        {
            // Малюємо дугу в межах стартового та кінцевого кута
            DrawArc(ShapeCmToPx(arc.Center.X), GetY(ShapeCmToPx(arc.Center.Y)), CmToPx(radius), adjustedStartAngle, adjustedEndAngle, Brushes.Black, LineThickness, matrixAffine);
        }
    }

    
    private void UpdateLineCoordinates(Dot startPoint, Dot endPoint, Brush color)
    {
        if (!startPoint.Equals(endPoint))
            DrawLine(startPoint.X, startPoint.Y, endPoint.X, endPoint.Y, color, LineThickness);
    }
    
    private Dot RotatePoint(Dot point, Dot center, double angle)
    {
        double angleInRadians = angle * Math.PI / 180;
        
        double cosA = Math.Cos(angleInRadians);
        double sinA = Math.Sin(angleInRadians);

        double newX = center.X + (point.X - center.X) * cosA - (point.Y - center.Y) * sinA;
        double newY = center.Y + (point.X - center.X) * sinA + (point.Y - center.Y) * cosA;

        return new Dot(newX, newY);
    }

    private (Dot startPoint, Dot endPoint) GetArcEndPoints(Dot center, double radius, double startAngle, double endAngle)
    {
        double x1 = ShapeCmToPx(center.X) + CmToPx(radius) * Math.Cos(startAngle * Math.PI / 180);
        double y1 = GetY(ShapeCmToPx(center.Y)) + CmToPx(radius) * Math.Sin(startAngle * Math.PI / 180);
        double x2 = ShapeCmToPx(center.X) + CmToPx(radius) * Math.Cos(endAngle * Math.PI / 180);
        double y2 = GetY(ShapeCmToPx(center.Y)) + CmToPx(radius) * Math.Sin(endAngle * Math.PI / 180);
        return (new Dot(x1, y1), new Dot(x2, y2));
    }
    
    #endregion

    #region Convartations
    
    private double GetY(double y)
    {
        return DrawingCanvas.Height - y;
    }

    private static double PxToCm(double coord)
    {
        return coord / _pxPerCm;
    }

    private static double CmToPx(double coord)
    {
        return coord * _pxPerCm;
    }
    
    private static double ShapeCmToPx(double coord)
    {
        return coord * _pxPerCm + _margin;
    }
    
    #endregion
}