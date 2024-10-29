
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
    
    private double xXw = 150;
    private double xYw = 0;
    private double wX = 1;
    
    private double yXw = 0;
    private double yYw = 150;
    private double wY = 1;
    
    private double x0w = 0;
    private double y0w = 0; 
    private double w0 = 350;
    
    
    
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
    
    private void ApplyProjectiveTransformation_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        double.TryParse(xXwInput.Text, out xXw);
        double.TryParse(yXwInput.Text, out yXw);
        double.TryParse(xYwInput.Text, out xYw);
        double.TryParse(yYwInput.Text, out yYw);
        double.TryParse(x0wInput.Text, out x0w);
        double.TryParse(y0wInput.Text, out y0w);
        
        
        double.TryParse(wYInput.Text, out wY);
        double.TryParse(wXInput.Text, out wX);
        double.TryParse(w0Input.Text, out w0);
        
        
        DrawCoordinateSystem();
        DrawFigures();
        
        
    }
 
    
    private void ApplyDefault_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        _pxPerCm = 2;
        rotationX = 150;
        rotationY = 100;
        locationX = 150;
        locationY = 100;
        _largeCircleRadius = 35;
        _leftCircleRadius = 10;
        _rightCircleRadius = 10;
        _centerLineLength = 135;
        bcRadius = 50;
        deRadius = 20;
        fgRadius = 50;
        haRadius = 20;
       
        DrawCoordinateSystem();
        DrawFigures();
    }
    
    private void ApplyAffineDefault_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        xX = 1;
        yX = 0;
        xY = 0;
        yY = 1;
        x0 = 0;
        y0 = 0;
       
        DrawCoordinateSystem();
        DrawFigures();
    }
    
    private void ApplyProjectiveDefault_Click(object sender, RoutedEventArgs e)
    {
        // Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи
        xXw = 350;
        yXw = 0;
        wX = 1;
        
        xYw = 0;
        yYw = 350;
        wY = 1;
        
        
        x0w = 0;
        y0w = 0;
        w0 = 350;
       
        DrawCoordinateSystem();
        DrawFigures();
    }

    #endregion
    
    private void Window_Loaded(object sender, RoutedEventArgs e)
    { 
        ApplyCoordinateSystemTransformation();
        DrawCoordinateSystem();
        DrawFigures();
    }
    
    
    private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        Point mousePosition = e.GetPosition(DrawingCanvas);

        double xCoord = mousePosition.X - _margin;
       double yCoord = mousePosition.Y - _margin;

        double xCoordCm = xCoord / _pxPerCm;
        double yCoordCm = yCoord / _pxPerCm;
        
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
    private void ApplyCoordinateSystemTransformation()
    {
        // Реверс Y-координати
        TransformGroup transformGroup = new TransformGroup();
        transformGroup.Children.Add(new ScaleTransform(1, -1));

        // Зсунути Canvas вниз, щоб вісь X була внизу
        transformGroup.Children.Add(new TranslateTransform(0, DrawingCanvas.ActualHeight));

        DrawingCanvas.RenderTransform = transformGroup;
    }

    
     private void DrawCoordinateSystem()
    {
        DrawingCanvas.Children.Clear();
    /*    
        double[][] matrixProjective =
        [
            [xXw * wX, yXw * wX, wX],
            [xYw * wY, yYw * wY, wY],
            [x0w * w0, y0w * w0, w0]
        ];
    */    
        double width = DrawingCanvas.ActualWidth;
        double height = DrawingCanvas.ActualHeight;
        
        /*
        double yCount = _margin+CmToPx(y0);
        double yCounter = 0;

        for (double x = _margin+CmToPx(x0); x <= width - _margin && yCounter <= xXw*wX; x += _pxPerCm*xX)
        {
            DrawLine(x, yCount, x + CmToPx(xX), yCount + CmToPx(yX), Brushes.LimeGreen, AxisThickness);
            yCount += CmToPx(yX);
            yCounter++;
        }

        double initalYcount = yCounter;
        
        double xCount = _margin+CmToPx(x0);
        double xCounter = 0;

        for (double y = _margin+CmToPx(y0); y <= height-_margin && xCounter <= yYw*wY; y += _pxPerCm * yY)
        {
            DrawLine(xCount, y, xCount + CmToPx(xY), y + CmToPx(yY), Brushes.Red, AxisThickness);
            xCount += CmToPx(xY);
            xCounter++;
        }
        double initalXcount = xCounter;

        yCounter = 0;
        
        for (double y = _margin+CmToPx(y0); y <= height - _margin && yCounter <= yYw*wY; y += _pxPerCm * yY)
        {
            DrawLine(_margin+CmToPx(x0), y, initalYcount*_pxPerCm, y + yCounter*CmToPx(yX), Brushes.LightGray, LineThickness);
            yCounter++;//Горизонтальні лінії
        }
        
        
        xCounter = 0;
        
        for (double x = _margin+CmToPx(x0); x <= width && xCounter <= xXw*wX; x += _pxPerCm * xX)
        {
            DrawLine(x, _margin+CmToPx(y0), x + xCounter*CmToPx(xY), initalXcount*_pxPerCm, Brushes.LightGray, LineThickness);
            xCounter++; // Вертикальні лінії
        }
       */
        
        double yCount = _margin + CmToPx(y0);
        double yCounter = 0;

        for (double x = _margin + CmToPx(x0); x <= width - _margin && yCounter <= xXw * wX; x += _pxPerCm * xX)
        {
            DrawLine(x, yCount, x + CmToPx(xX * wX), yCount + CmToPx(yX * wY), Brushes.LimeGreen, AxisThickness);
            yCount += CmToPx(yX * wY);
            yCounter++;
        }

        double initialYCount = yCounter;

        double xCount = _margin + CmToPx(x0);
        double xCounter = 0;

        for (double y = _margin + CmToPx(y0); y <= height - _margin && xCounter <= yYw * wY; y += _pxPerCm * yY)
        {
            DrawLine(xCount, y, xCount + CmToPx(xY * wX), y + CmToPx(yY * wY), Brushes.Red, AxisThickness);
            xCount += CmToPx(xY * wX);
            xCounter++;
        }

        double initialXCount = xCounter;

        yCounter = 0;

        for (double y = _margin + CmToPx(y0); y <= height - _margin && yCounter <= yYw * wY; y += _pxPerCm * yY)
        {
            DrawLine(_margin + CmToPx(x0), y,  xXw*350+x0w, y0w, Brushes.LightGray, LineThickness); //initialYCount * _pxPerCm, y + yCounter * CmToPx(yX * wY), Brushes.LightGray, LineThickness);
            yCounter++; // Горизонтальні лінії
        }

        xCounter = 0;

        for (double x = _margin + CmToPx(x0); x <= width - _margin && xCounter <= xXw * wX; x += _pxPerCm * xX)
        {
            DrawLine(x, _margin + CmToPx(y0), x0w, yYw*350+y0w, Brushes.LightGray, LineThickness);//x + xCounter * CmToPx(xY * wX), initialXCount * _pxPerCm, Brushes.LightGray, LineThickness);
            xCounter++; // Вертикальні лінії
        }
       
        // Додаємо точки на осях
        DrawDot(ShapeCmToPx(x0), ShapeCmToPx(y0), CmToPx(2)/_pxPerCm,  Brushes.Black, AxisThickness);
        
        DrawDot(ShapeCmToPx(xX+x0), ShapeCmToPx(yX+y0), CmToPx(2/_pxPerCm), Brushes.LimeGreen, AxisThickness);

        DrawDot(ShapeCmToPx(xY+x0), ShapeCmToPx(yY+y0), CmToPx(2/_pxPerCm), Brushes.Red, AxisThickness);
        
        DrawDot(ShapeCmToPx(xXw*4+x0w), ShapeCmToPx(yXw*4+y0w), CmToPx(2/_pxPerCm), Brushes.LimeGreen, AxisThickness);

        DrawDot(ShapeCmToPx(xYw*4+x0w), ShapeCmToPx(yYw*4+y0w), CmToPx(2/_pxPerCm), Brushes.Red, AxisThickness);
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
            
            Pbeg = AffineTransformation(Pbeg, matrixAffine);
            Pend = AffineTransformation(Pend, matrixAffine);
            
            DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
        }
    }

    private void DrawCircle(double x, double y, double radius, Brush color, double thickness, double[][] matrixAffine)
    {
        Circle circle = new Circle(new Dot(x, y), radius);
        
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

            Pbeg = AffineTransformation(Pbeg, matrixAffine);
            Pend = AffineTransformation(Pend, matrixAffine);
            
            DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
        }
    }
    
    private void DrawDot(double x, double y, double radius, Brush color, double thickness)
    {
        Circle circle = new Circle(new Dot(x, y), radius);
        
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
    
    private double degToRad(double degrees)
    {
        return degrees * (Math.PI / 180);
    }

    private Dot AffineTransformation(Dot point, double[][] transformationMatrix)
    {
        double newX = transformationMatrix[0][0] * point.X + transformationMatrix[1][0] * point.Y + transformationMatrix[2][0]*CmToPx(1);
        double newY = transformationMatrix[0][1] * point.X + transformationMatrix[1][1] * point.Y + transformationMatrix[2][1]*CmToPx(1);
        
        return new Dot(newX, newY);
    }
    
    private Dot ProjectiveTransformation(Dot point, double[][] transformationMatrix)
    {
        double newX = transformationMatrix[0][0] * point.X + transformationMatrix[1][0] * point.Y + transformationMatrix[2][0]*CmToPx(1);
        double newY = transformationMatrix[0][1] * point.X + transformationMatrix[1][1] * point.Y + transformationMatrix[2][1]*CmToPx(1);
        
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
        
        double[][] matrixProjective =
        [
            [xXw * wX, yXw * wX, wX],
            [xYw * wY, yYw * wY, wY],
            [x0w * w0, y0w * w0, w0]
        ];
        
        Dot p = new Dot(rotationX, rotationY);
        Dot Oc = new Dot(locationX, locationY);
        Dot Ol = new Dot(Oc.X - _centerLineLength/2, Oc.Y);
        Ol = AffineTransformation(Ol, matrixAffine);
       // Ol = ProjectiveTransformation(Ol, matrixProjective);
        Dot Or = new Dot(Oc.X + _centerLineLength/2, Oc.Y);
        Or = AffineTransformation(Or, matrixAffine);
        //Or = ProjectiveTransformation(Or, matrixProjective);

        
        Circle centerCircle = new Circle(Oc, _largeCircleRadius);
        Circle leftCircle = new Circle(Ol, _leftCircleRadius);
        Circle rightCircle = new Circle(Or, _rightCircleRadius);
        Circle rotateDot = new Circle(p, 1);
        
        DrawCircle(ShapeCmToPx(rotateDot.Center.X), ShapeCmToPx(rotateDot.Center.Y), CmToPx(rotateDot.Radius/_pxPerCm), Brushes.BlueViolet, LineThickness, matrixAffine);
   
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
        
        DrawCircle(ShapeCmToPx(Oc.X), ShapeCmToPx(Oc.Y), CmToPx(centerCircle.Radius), Brushes.Black, LineThickness, matrixAffine);
        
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
            
            DrawRotatedArc(bc, rotationAngle, centerCircle.Radius, matrixAffine);
            DrawRotatedArc(fg, rotationAngle, centerCircle.Radius, matrixAffine);
        }
        else
        {
            bcDots = GetArcEndPoints(Oc, bc.Radius, adjustedStartAngle3, adjustedEndAngle3);
            fgDots = GetArcEndPoints(Oc, fg.Radius, adjustedStartAngle4, adjustedEndAngle4);
            
            C = bcDots.startPoint;
            B = bcDots.endPoint;
            G = fgDots.startPoint;
            F = fgDots.endPoint;
            
            DrawRotatedArc(bc, rotationAngle, bc.Radius, matrixAffine);
            DrawRotatedArc(fg, rotationAngle, fg.Radius, matrixAffine);
        }
        
        DrawCircle(ShapeCmToPx(Ol.X), ShapeCmToPx(Ol.Y), CmToPx(leftCircle.Radius), Brushes.Green, LineThickness, matrixAffine);
        DrawCircle(ShapeCmToPx(Or.X), ShapeCmToPx(Or.Y), CmToPx(rightCircle.Radius), Brushes.Red, LineThickness, matrixAffine);
        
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

        H = AffineTransformation(H, matrixAffine);
        E = AffineTransformation(E, matrixAffine);
        D = AffineTransformation(D, matrixAffine);
        A = AffineTransformation(A, matrixAffine);
        C = AffineTransformation(C, matrixAffine);
        B = AffineTransformation(B, matrixAffine);
        G = AffineTransformation(G, matrixAffine);
        F = AffineTransformation(F, matrixAffine);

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

        xXwInput.Text = xXw.ToString();
        xYwInput.Text = xYw.ToString();
        wXInput.Text = wX.ToString();
        
        yXwInput.Text = yXw.ToString();
        yYwInput.Text = yYw.ToString();
        wYInput.Text = wY.ToString();

        x0wInput.Text = wX.ToString();
        y0wInput.Text = wY.ToString();
        w0Input.Text = w0.ToString();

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
            DrawArc(ShapeCmToPx(arc.Center.X), ShapeCmToPx(arc.Center.Y), CmToPx(radius), adjustedStartAngle, 360, Brushes.Black, LineThickness, matrixAffine);
            DrawArc(ShapeCmToPx(arc.Center.X), ShapeCmToPx(arc.Center.Y), CmToPx(radius), 0, adjustedEndAngle, Brushes.Black, LineThickness, matrixAffine);
        }
        else
        {
            // Малюємо дугу в межах стартового та кінцевого кута
            DrawArc(ShapeCmToPx(arc.Center.X), ShapeCmToPx(arc.Center.Y), CmToPx(radius), adjustedStartAngle, adjustedEndAngle, Brushes.Black, LineThickness, matrixAffine);
        }
    }

    
    private void UpdateLineCoordinates(Dot startPoint, Dot endPoint, Brush color)
    {
        if (!startPoint.Equals(endPoint))
            DrawLine(startPoint.X, startPoint.Y, endPoint.X, endPoint.Y, color, LineThickness);
    }
    
    private Dot RotatePoint(Dot point, Dot center, double angle)
    {
        double angleInRadians = -angle * Math.PI / 180;
        
        double cosA = Math.Cos(angleInRadians);
        double sinA = Math.Sin(angleInRadians);

        double newX = center.X + (point.X - center.X) * cosA + (point.Y - center.Y) * sinA;
        double newY = center.Y + (point.X - center.X) * sinA - (point.Y - center.Y) * cosA;

        return new Dot(newX, newY);
    }

    private (Dot startPoint, Dot endPoint) GetArcEndPoints(Dot center, double radius, double startAngle, double endAngle)
    {
        double x1 = ShapeCmToPx(center.X) + CmToPx(radius) * Math.Cos(startAngle * Math.PI / 180);
        double y1 = ShapeCmToPx(center.Y) + CmToPx(radius) * Math.Sin(startAngle * Math.PI / 180);
        double x2 = ShapeCmToPx(center.X) + CmToPx(radius) * Math.Cos(endAngle * Math.PI / 180);
        double y2 = ShapeCmToPx(center.Y) + CmToPx(radius) * Math.Sin(endAngle * Math.PI / 180);
        return (new Dot(x1, y1), new Dot(x2, y2));
    }
    
    #endregion

    #region Convartations


    private static double CmToPx(double coord)
    {
        return coord * _pxPerCm;
    }
    
    private static double ShapeCmToPx(double coord)
    {
        return coord * _pxPerCm;
    }
    
    #endregion
}