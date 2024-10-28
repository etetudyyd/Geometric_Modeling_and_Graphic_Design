
using System.Globalization;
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
    private static double _margin = 0;//_pxPerCm*25;
    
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
        DrawFigures();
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
        _pxPerCm = 2;
        rotationX = 15.0;
        rotationY = 15.0;
        locationX = 10.0;
        locationY = 6.0;
        _largeCircleRadius = 3.5;
        _leftCircleRadius = 1.0;
        _rightCircleRadius = 1.0;
        bcRadius = 5.0;
        deRadius = 2.0;
        fgRadius = 5.0;
        haRadius = 2.0;
       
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
       // double yCoord = height - mousePosition.Y - _margin;
       double yCoord = mousePosition.Y - _margin;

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

    private double _gridScaleX = 1.0; // Масштаб сітки по X
    private double _gridScaleY = 1.0; // Масштаб сітки по Y
    
    private void ApplyCoordinateSystemTransformation()
    {
        // Реверс Y-координати
        TransformGroup transformGroup = new TransformGroup();
        transformGroup.Children.Add(new ScaleTransform(1, -1));

        // Зсунути Canvas вниз, щоб вісь X була внизу
        transformGroup.Children.Add(new TranslateTransform(0, -DrawingCanvas.ActualHeight));

        DrawingCanvas.RenderTransform = transformGroup;
    }

    
     private void DrawCoordinateSystem()
    {
        //ApplyCoordinateSystemTransformation();
        // Очищаємо Canvas перед малюванням
        DrawingCanvas.Children.Clear();
        
        double width = DrawingCanvas.ActualWidth;
        double height = DrawingCanvas.ActualHeight;
        
        double yCount = _margin;
        double yCounter = 0;

        for (double x = _margin; x <= width; x += _pxPerCm*xX)
        {
            DrawLine(x, yCount, x + CmToPx(xX), yCount + CmToPx(yX), Brushes.LimeGreen, AxisThickness);
            yCount -= CmToPx(yX);
            yCounter++;
        }
        
        for (double y = height - _margin; y >= _margin; y -= _pxPerCm * yY)
        {
            DrawLine(_margin, y, width - _margin, y - yCounter*CmToPx(yX), Brushes.LightGray, LineThickness);
        }
        
        double xCount = _margin;
        double xCounter = 0;

        for (double y = height-_margin; y >= _margin; y -= _pxPerCm * yY)
        {
            DrawLine(xCount, y, xCount + CmToPx(xY), y - CmToPx(yY), Brushes.Red, AxisThickness);
            xCount += CmToPx(xY);
            xCounter++;
        }

        for (double x = _margin; x <= width; x += _pxPerCm * xX)
        {
            DrawLine(x - xCounter*CmToPx(xY), _margin, x, height - _margin, Brushes.LightGray, LineThickness); // Вертикальні лінії
        }
       
       
        // Додаємо точки на осях
        DrawDot(ShapeCmToPx(x0), GetY(ShapeCmToPx(y0)), CmToPx(2)/_pxPerCm,  Brushes.Black, AxisThickness);
        
        DrawDot(ShapeCmToPx(xX), GetY(ShapeCmToPx(yX)), CmToPx(2/_pxPerCm), Brushes.LimeGreen, AxisThickness);

        DrawDot(ShapeCmToPx(xY), GetY(ShapeCmToPx(yY)), CmToPx(2/_pxPerCm), Brushes.Red, AxisThickness);
    }
     
     /* private void DrawCoordinateSystem()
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
    }*/
    
    
     /*
    
    private void DrawCoordinateSystem()
    {
        // Очищаємо Canvas перед малюванням
        DrawingCanvas.Children.Clear();
    
        double width = DrawingCanvas.ActualWidth;
        double height = DrawingCanvas.ActualHeight;
    
        double gridXSpacing = _pxPerCm * _gridScaleX;
        double gridYSpacing = _pxPerCm * _gridScaleY;

        // Малюємо горизонтальні лінії сітки
        for (double y = height - _margin; y >= _margin; y -= gridYSpacing)
        {
            DrawLine(_margin, y, width - _margin, y, Brushes.LightGray, LineThickness);
        }
    
        // Малюємо вертикальні лінії сітки
        for (double x = _margin; x <= width; x += gridXSpacing)
        {
            DrawLine(x, _margin, x, height - _margin, Brushes.LightGray, LineThickness);
        }

        // Додаємо осі
        double yCount = height - _margin;
        double yCounter = 0;

        for (double x = _margin; x <= width; x += _pxPerCm * xX)
        {
            DrawLine(x, yCount, x + CmToPx(xX), yCount - CmToPx(yX), Brushes.LimeGreen, AxisThickness);
            yCount -= CmToPx(yX);
            yCounter++;
        }

        double xCount = _margin;
        double xCounter = 0;

        for (double y = height - _margin; y >= _margin; y -= _pxPerCm * yY)
        {
            DrawLine(xCount, y, xCount + CmToPx(xY), y - CmToPx(yY), Brushes.Red, AxisThickness);
            xCount += CmToPx(xY);
            xCounter++;
        }

        // Додаємо точки на осях
        DrawDot(ShapeCmToPx(x0), GetY(ShapeCmToPx(y0)), CmToPx(2) / _pxPerCm, Brushes.Black, AxisThickness);
        DrawDot(ShapeCmToPx(xX), GetY(ShapeCmToPx(yX)), CmToPx(2) / _pxPerCm, Brushes.LimeGreen, AxisThickness);
        DrawDot(ShapeCmToPx(xY), GetY(ShapeCmToPx(yY)), CmToPx(2) / _pxPerCm, Brushes.Red, AxisThickness);
    }
*/
 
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
        double newY = transformationMatrix[0][1] * point.X + transformationMatrix[1][1] * point.Y + transformationMatrix[2][1]*1;
        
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
        

        
        Dot p = new Dot(rotationX, rotationY);
        //p = AffineTransformation(p, matrixAffine);

        Dot Oc = new Dot(locationX, locationY);

       // Dot transformOc = new Dot(locationX, locationY);//transformOc.X, transformOc.Y);
        //transformOc = AffineTransformation(transformOc, matrixAffine);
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

        H = AffineTransformationCircle(H, matrixAffine);
        E = AffineTransformationCircle(E, matrixAffine);
        D = AffineTransformationCircle(D, matrixAffine);
        A = AffineTransformationCircle(A, matrixAffine);
        C = AffineTransformationCircle(C, matrixAffine);
        B = AffineTransformationCircle(B, matrixAffine);
        G = AffineTransformationCircle(G, matrixAffine);
        F = AffineTransformationCircle(F, matrixAffine);
        


        Line ab = new Line(A, B, Brushes.Blue, LineThickness);
        Line cd = new Line(C, D, Brushes.Green, LineThickness);
        Line ef = new Line(E, F, Brushes.Red, LineThickness);
        Line gh = new Line(G, H, Brushes.DeepPink, LineThickness);
        

        UpdateLineCoordinates(ab.StartDot, ab.EndDot, ab.Stroke);
        UpdateLineCoordinates(cd.StartDot, cd.EndDot, cd.Stroke);
        UpdateLineCoordinates(ef.StartDot, ef.EndDot, ef.Stroke);
        UpdateLineCoordinates(gh.StartDot, gh.EndDot, gh.Stroke);


        GetData();
        

    }

    private void GetData()
    {
        PxPerCmInput.Text = _pxPerCm.ToString(CultureInfo.InvariantCulture);
        LargeCircleDiametrInput.Text = _largeCircleRadius.ToString(CultureInfo.InvariantCulture);
        SmallCircle1DiametrInput.Text = _leftCircleRadius.ToString(CultureInfo.InvariantCulture);
        SmallCircle2DiametrInput.Text = _rightCircleRadius.ToString(CultureInfo.InvariantCulture);
        LineLengthInput.Text = _centerLineLength.ToString(CultureInfo.InvariantCulture);

        Bc.Text = bcRadius.ToString(CultureInfo.InvariantCulture);
        De.Text = deRadius.ToString(CultureInfo.InvariantCulture);
        Fg.Text = fgRadius.ToString(CultureInfo.InvariantCulture);
        Ha.Text = haRadius.ToString(CultureInfo.InvariantCulture);

        LocationXInput.Text = locationX.ToString();
        LocationYInput.Text = locationY.ToString();

        RotationXInput.Text = rotationX.ToString();
        RotationYInput.Text = rotationY.ToString();

        xXInput.Text = xX.ToString();
        xYInput.Text = xY.ToString();
        yYInput.Text = yY.ToString();
        yXInput.Text = yX.ToString();
        x0Input.Text = x0.ToString();
        y0Input.Text = y0.ToString();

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
       // return DrawingCanvas.Height - y;
       return y;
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