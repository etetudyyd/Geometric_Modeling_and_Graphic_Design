using System.Globalization; 
using System.Windows; 
using System.Windows.Input; 
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Lab1Test.Core.Models; 
using Line = Lab1Test.Core.Models.Line; 
using Point = System.Windows.Point; 
namespace Lab1Test;

public partial class MainWindow : Window
{
    private static double _pxPerCm = 2;
    private static double _centerLineLength = 13.5;
    private const double LineThickness = 0.5;
    private double AxisThickness = 2 * _pxPerCm;
    private static double _margin = 0;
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

    private double Sx = 1;
    private double Sy = 1;
    private double RefX = 15;
    private double RefY = 10;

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
    
    private void ApplyReflection_Click(object sender, RoutedEventArgs e)
    {
        double.TryParse(ReflectionXInput.Text, out RefX);
        double.TryParse(ReflectionYInput.Text, out RefY);
        
        DrawCoordinateSystem();
        DrawFigures();
    }
    
    private void ApplyScaling_Click(object sender, RoutedEventArgs e)
    {
// Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи 
        
        double.TryParse(SxInput.Text, out Sx);
        double.TryParse(SyInput.Text, out Sy);
        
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
        xX = 2;
        yX = 2;
        xY = 0;
        yY = 3;
        x0 = 0;
        y0 = 0;
        DrawCoordinateSystem();
        DrawFigures();
    }

    private void ApplyProjectiveDefault_Click(object sender, RoutedEventArgs e)
    {
// Отримуємо значення з полів вводу і перетворюємо їх у відповідні типи 
        xXw = 1000;
        yXw = 0;
        wX = 10;
        xYw = 0;
        yYw = 2000;
        wY = 10;
        x0w = 0;
        y0w = 0;
        w0 = 1000;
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
        Title = $"X/px: {xCoord:0.00}, Y/px: {yCoord:0.00} X/cm: {xCoordCm:0.00}, Y/cm: {yCoordCm:0.00} ";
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
        TransformGroup transformGroup = new TransformGroup();
        transformGroup.Children.Add(new ScaleTransform(1, -1));
        transformGroup.Children.Add(new TranslateTransform(0, DrawingCanvas.ActualHeight));
        DrawingCanvas.RenderTransform = transformGroup;
    }

    private void DrawCoordinateSystem()
    {
        DrawingCanvas.Children.Clear();
        double[][] matrixProjective =
        [
            [xXw * wX, yXw * wX, wX],
            [xYw * wY, yYw * wY, wY],
            [x0w * w0, y0w * w0, w0]
        ];
        
        double width = DrawingCanvas.ActualWidth;
        double height = DrawingCanvas.ActualHeight;
        
        if (AffineCheckBox.IsChecked == true ||
            (AffineCheckBox.IsChecked == false && ProjectiveCheckBox.IsChecked == false))
        {
            double yCount = _margin + CmToPx(y0);
            double yCounter = 0;
            for (double x = _margin + CmToPx(x0); x <= width - _margin; x += _pxPerCm * xX)
            {
                DrawLine(x, yCount, x + CmToPx(xX), yCount + CmToPx(yX), Brushes.LimeGreen, AxisThickness);
                yCount += CmToPx(yX);
                yCounter++;
            }

            for (double y = _margin + CmToPx(y0); y <= height - _margin; y += _pxPerCm * yY)
            {
                DrawLine(_margin, y, width - _margin, y + yCounter * CmToPx(yX), Brushes.LightGray, LineThickness);
            }

            double xCount = _margin + CmToPx(x0);
            double xCounter = 0;
            for (double y = _margin + CmToPx(y0); y <= height - _margin; y += _pxPerCm * yY)
            {
                DrawLine(xCount, y, xCount + CmToPx(xY), y + CmToPx(yY), Brushes.Red, AxisThickness);
                xCount += CmToPx(xY);
                xCounter++;
            }

            for (double x = _margin + CmToPx(x0); x <= width - _margin; x += _pxPerCm * xX)
            {
                DrawLine(x, _margin, x + xCounter * CmToPx(xY), height - _margin, Brushes.LightGray,
                    LineThickness); // Вертикальні лінії 
            }
        }
        else if (ProjectiveCheckBox.IsChecked == true)
        {
            double gridSize = _pxPerCm;
            double cellCountX = xXw;
            double cellCountY = yYw;
            for (int i = 0; i <= cellCountX; i++)
            {
                if (i == 0)
                {
                    DrawProjectiveLine(matrixProjective, 0, i * gridSize, cellCountX * gridSize, i * gridSize,
                        Brushes.LimeGreen, AxisThickness);
                    DrawProjectiveLine(matrixProjective, i * gridSize, 0, i * gridSize, cellCountY * gridSize,
                        Brushes.Red, AxisThickness);
                }
                else
                {
                    DrawProjectiveLine(matrixProjective, 0, i * gridSize, cellCountX * gridSize, i * gridSize,
                        Brushes.LightGray, LineThickness);
                    DrawProjectiveLine(matrixProjective, i * gridSize, 0, i * gridSize, cellCountY * gridSize,
                        Brushes.LightGray, LineThickness);
                }
            }
        }

        DrawDot(ShapeCmToPx(x0), ShapeCmToPx(y0), CmToPx(2) / _pxPerCm, Brushes.Black, AxisThickness);
        DrawDot(ShapeCmToPx(xX + x0), ShapeCmToPx(yX + y0), CmToPx(2 / _pxPerCm), Brushes.LimeGreen, AxisThickness);
        DrawDot(ShapeCmToPx(xY + x0), ShapeCmToPx(yY + y0), CmToPx(2 / _pxPerCm), Brushes.Red, AxisThickness);
    }

    private void DrawProjectiveLine(double[][] matrixProjective, double x1, double y1, double x2,
        double y2, Brush color, double thickness)
    {
// Перетворюємо точки лінії за допомогою проективної матриці 
        var p1 = ProjectiveTransformation(new Dot(x1, y1), matrixProjective);
        var p2 = ProjectiveTransformation(new Dot(x2, y2), matrixProjective);
        var customLine = new Line(p1.X, p1.Y, p2.X, p2.Y, color);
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

    private void DrawArc(double x, double y, double radius, double startAngle, double endAngle, Brush color,
        double thickness, double[][] matrixAffine, double[][] matrixProjective, double[][] matrixScale)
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

            Pbeg = ScalePoint(Pbeg, matrixScale);
            Pend = ScalePoint(Pend, matrixScale);
            
            if (AffineCheckBox.IsChecked == true)
            {
                Pbeg = AffineTransformation(Pbeg, matrixAffine);
                Pend = AffineTransformation(Pend, matrixAffine);
            }
            else if (ProjectiveCheckBox.IsChecked == true)
            {
                Pbeg = ProjectiveTransformation(Pbeg, matrixProjective);
                Pend = ProjectiveTransformation(Pend, matrixProjective);
            }

            DrawLine(Pbeg.X, Pbeg.Y, Pend.X, Pend.Y, color, thickness);
        }
    }

    private void DrawCircle(double x, double y, double radius, Brush color, double thickness, double[][] matrixAffine,
        double[][] matrixProjective, double[][] matrixScale)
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
            
            Pbeg = ScalePoint(Pbeg, matrixScale);
            Pend = ScalePoint(Pend, matrixScale);
            
            if (AffineCheckBox.IsChecked == true)
            {
                Pbeg = AffineTransformation(Pbeg, matrixAffine);
                Pend = AffineTransformation(Pend, matrixAffine);
            }
            else if (ProjectiveCheckBox.IsChecked == true)
            {
                Pbeg = ProjectiveTransformation(Pbeg, matrixProjective);
                Pend = ProjectiveTransformation(Pend, matrixProjective);
            }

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
        double newX = transformationMatrix[0][0] * point.X + transformationMatrix[1][0] * point.Y +
                      transformationMatrix[2][0] * CmToPx(1);
        double newY = transformationMatrix[0][1] * point.X + transformationMatrix[1][1] * point.Y +
                      transformationMatrix[2][1] * CmToPx(1);
        return new Dot(newX, newY);
    }

    public Dot ProjectiveTransformation(Dot point, double[][] matrixProjective)
    {
// Розрахунок значень X', Y', W' 
        double XPrime = matrixProjective[0][0] * point.X + matrixProjective[1][0] * point.Y + matrixProjective[2][0];
        double YPrime = matrixProjective[0][1] * point.X + matrixProjective[1][1] * point.Y + matrixProjective[2][1];
        double WPrime = matrixProjective[0][2] * point.X + matrixProjective[1][2] * point.Y + matrixProjective[2][2];
// Отримуємо нові координати Xresult та Yresult 
        double XResult = XPrime / WPrime;
        double YResult = YPrime / WPrime;
        return new Dot(XResult, YResult);
    }

    private void DrawFigures()
    {
        double[][] scaleMatrix =
        [
            [Sx,  0, 0],
            [ 0, Sy, 0],
            [ 0,  0, 1]
        ];
     
        double[][] reflectMatrix =
        [
            [-1, 0, 0],
            [0, -1, 0],
            [2*RefX, 2*RefY, 1]
        ];
        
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
        Dot Ol = new Dot(Oc.X - _centerLineLength / 2, Oc.Y);
        if (AffineCheckBox.IsChecked == true)
        {
            Ol = AffineTransformation(Ol, matrixAffine);
        }
        else
        {
            Ol = ProjectiveTransformation(Ol, matrixProjective);
        }

        Dot Or = new Dot(Oc.X + _centerLineLength / 2, Oc.Y);
        if (AffineCheckBox.IsChecked == true)
        {
            Or = AffineTransformation(Or, matrixAffine);
        }
        else
        {
            Or = ProjectiveTransformation(Or, matrixProjective);
        }

        Circle centerCircle = new Circle(Oc, _largeCircleRadius);
        Circle leftCircle = new Circle(Ol, _leftCircleRadius);
        Circle rightCircle = new Circle(Or, _rightCircleRadius);
        Circle rotateDot = new Circle(p, 1);
        
        DrawCircle(ShapeCmToPx(rotateDot.Center.X), ShapeCmToPx(rotateDot.Center.Y),
            CmToPx(rotateDot.Radius / _pxPerCm), Brushes.BlueViolet, LineThickness, matrixAffine, matrixProjective, scaleMatrix);
        
        DrawCircle(ShapeCmToPx(RefX), ShapeCmToPx(RefY),
            
            CmToPx(rotateDot.Radius / _pxPerCm), Brushes.Blue, LineThickness, matrixAffine, matrixProjective, scaleMatrix);
        if (_centerLineLength / 2 < _largeCircleRadius + leftCircle.Radius)
        {
            _centerLineLength = (_largeCircleRadius + leftCircle.Radius) * 2;
        }
        else if (_centerLineLength / 2 < _largeCircleRadius + rightCircle.Radius)
        {
            _centerLineLength = (_largeCircleRadius + rightCircle.Radius) * 2;
        }

        Ol = RotatePoint(new Dot(Oc.X - _centerLineLength / 2, Oc.Y), p, rotationAngle);
        Or = RotatePoint(new Dot(Oc.X + _centerLineLength / 2, Oc.Y), p, rotationAngle);
        Oc = RotatePoint(new Dot(Oc.X, Oc.Y), p, rotationAngle);
        
        if (ReflectionCheckBox.IsChecked == true)
        {
            Ol = ReflectPoint(new Dot(Oc.X + _centerLineLength / 2, Ol.Y), reflectMatrix);
            Or = ReflectPoint(new Dot(Oc.X - _centerLineLength / 2, Or.Y), reflectMatrix);
            Oc = ReflectPoint(new Dot(Oc.X, Oc.Y), reflectMatrix);
        }

        leftCircle = new Circle(Ol, _leftCircleRadius);
        rightCircle = new Circle(Or, _rightCircleRadius);
        centerCircle = new Circle(Oc, _largeCircleRadius);
        
        Arc bc = new Arc(70, 110, Oc, bcRadius);
        Arc de1 = new Arc(310, 360, Or, deRadius);
        Arc de2 = new Arc(0, 50, Or, deRadius);
        Arc fg = new Arc(250, 290, Oc, fgRadius);
        Arc ha = new Arc(130, 230, Ol, haRadius);
        
        DrawCircle(ShapeCmToPx(Oc.X), ShapeCmToPx(Oc.Y), CmToPx(centerCircle.Radius), Brushes.Black, LineThickness,
            matrixAffine, matrixProjective, scaleMatrix);
        
        var bcDots = GetArcEndPoints(bc.Center, bc.Radius, bc.StartAngle, bc.EndAngle);
        var fgDots = GetArcEndPoints(fg.Center, fg.Radius, fg.StartAngle, fg.EndAngle);
        
        Dot C = RotatePoint(bcDots.startPoint, p, rotationAngle);
        Dot B = RotatePoint(bcDots.endPoint, p, rotationAngle);
        Dot G = RotatePoint(fgDots.startPoint, p, rotationAngle);
        Dot F = RotatePoint(fgDots.endPoint, p, rotationAngle);
        if (ReflectionCheckBox.IsChecked == true)
        {
            C = ReflectPoint(bcDots.startPoint, reflectMatrix);
            B = ReflectPoint(bcDots.endPoint, reflectMatrix);
            G = ReflectPoint(fgDots.startPoint, reflectMatrix);
            F = ReflectPoint(fgDots.endPoint, reflectMatrix);
        }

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
            DrawRotatedArc(bc, rotationAngle, centerCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(fg, rotationAngle, centerCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
        }
        else
        {
            bcDots = GetArcEndPoints(Oc, fg.Radius, adjustedStartAngle3, adjustedEndAngle3);
            fgDots = GetArcEndPoints(Oc, bc.Radius, adjustedStartAngle4, adjustedEndAngle4);
            C = bcDots.startPoint;
            B = bcDots.endPoint;
            G = fgDots.startPoint;
            F = fgDots.endPoint;
            DrawRotatedArc(bc, rotationAngle, bc.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(fg, rotationAngle, fg.Radius, matrixAffine, matrixProjective, scaleMatrix);
        }

        DrawCircle(ShapeCmToPx(Ol.X), ShapeCmToPx(Ol.Y), CmToPx(leftCircle.Radius), Brushes.Black, LineThickness,
            matrixAffine, matrixProjective, scaleMatrix);
        DrawCircle(ShapeCmToPx(Or.X), ShapeCmToPx(Or.Y), CmToPx(rightCircle.Radius), Brushes.Black, LineThickness,
            matrixAffine, matrixProjective, scaleMatrix);
        
        var deDots1 = GetArcEndPoints(de1.Center, de1.Radius, de1.StartAngle, de1.EndAngle);
        var deDots11 = GetArcEndPoints(de2.Center, de2.Radius, de2.StartAngle, de2.EndAngle);
        var haDots2 = GetArcEndPoints(ha.Center, ha.Radius, ha.StartAngle, ha.EndAngle);
        
        double adjustedStartAngle1 = (310 - rotationAngle) % 360;
        double adjustedEndAngle1 = (360 - rotationAngle) % 360;
        double adjustedStartAngle11 = (0 - rotationAngle) % 360;
        double adjustedEndAngle11 = (50 - rotationAngle) % 360;
        double adjustedStartAngle2 = (130 - rotationAngle) % 360;
        double adjustedEndAngle2 = (230 - rotationAngle) % 360;
        
        Dot H = RotatePoint(haDots2.endPoint, p, rotationAngle);
        Dot E = RotatePoint(deDots1.startPoint, p, rotationAngle);
        Dot D = RotatePoint(deDots11.endPoint, p, rotationAngle);
        Dot A = RotatePoint(haDots2.startPoint, p, rotationAngle);

        if (ReflectionCheckBox.IsChecked == true)
        {
            H = ReflectPoint(haDots2.endPoint, reflectMatrix);
            E = ReflectPoint(deDots1.startPoint, reflectMatrix);
            D = ReflectPoint(deDots11.endPoint, reflectMatrix);
            A = ReflectPoint(haDots2.startPoint, reflectMatrix);
        }
       
     
        if (de1.Radius < rightCircle.Radius && ha.Radius > leftCircle.Radius)
        {
            deDots1 = GetArcEndPoints(de1.Center, rightCircle.Radius, adjustedStartAngle1, adjustedEndAngle1);
            deDots11 = GetArcEndPoints(de2.Center, rightCircle.Radius, adjustedStartAngle11, adjustedEndAngle11);
            haDots2 = GetArcEndPoints(ha.Center, ha.Radius, adjustedStartAngle2, adjustedEndAngle2);
            
            H = haDots2.endPoint;
            E = deDots1.startPoint;
            D = deDots11.endPoint;
            A = haDots2.startPoint;
            
            DrawRotatedArc(de1, rotationAngle, rightCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(de2, rotationAngle, rightCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(ha, rotationAngle, ha.Radius, matrixAffine, matrixProjective, scaleMatrix);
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
            DrawRotatedArc(de1, rotationAngle, de1.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(de2, rotationAngle, de2.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(ha, rotationAngle, leftCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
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
            DrawRotatedArc(de1, rotationAngle, rightCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(de2, rotationAngle, rightCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(ha, rotationAngle, leftCircle.Radius, matrixAffine, matrixProjective, scaleMatrix);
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
            DrawRotatedArc(de1, rotationAngle, de1.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(de2, rotationAngle, de2.Radius, matrixAffine, matrixProjective, scaleMatrix);
            DrawRotatedArc(ha, rotationAngle, ha.Radius, matrixAffine, matrixProjective, scaleMatrix);
        }

        if (AffineCheckBox.IsChecked == true)
        {
            H = AffineTransformation(H, matrixAffine);
            E = AffineTransformation(E, matrixAffine);
            D = AffineTransformation(D, matrixAffine);
            A = AffineTransformation(A, matrixAffine);
            C = AffineTransformation(C, matrixAffine);
            B = AffineTransformation(B, matrixAffine);
            G = AffineTransformation(G, matrixAffine);
            F = AffineTransformation(F, matrixAffine);
        }
        else
        {
            H = ProjectiveTransformation(H, matrixProjective);
            E = ProjectiveTransformation(E, matrixProjective);
            D = ProjectiveTransformation(D, matrixProjective);
            A = ProjectiveTransformation(A, matrixProjective);
            C = ProjectiveTransformation(C, matrixProjective);
            B = ProjectiveTransformation(B, matrixProjective);
            G = ProjectiveTransformation(G, matrixProjective);
            F = ProjectiveTransformation(F, matrixProjective);
        }
        
        H = ScalePoint(H, scaleMatrix);
        E = ScalePoint(E, scaleMatrix);
        D = ScalePoint(D, scaleMatrix);
        A = ScalePoint(A, scaleMatrix);
        C = ScalePoint(C, scaleMatrix);
        B = ScalePoint(B, scaleMatrix);
        G = ScalePoint(G, scaleMatrix);
        F = ScalePoint(F, scaleMatrix);

        Line ab = new Line(A, B, Brushes.Black, LineThickness);
        Line cd = new Line(C, D, Brushes.Black, LineThickness);
        Line ef = new Line(E, F, Brushes.Black, LineThickness);
        Line gh = new Line(G, H, Brushes.Black, LineThickness);
        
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
        x0wInput.Text = x0w.ToString();
        y0wInput.Text = y0w.ToString();
        w0Input.Text = w0.ToString();
        SxInput.Text = Sx.ToString();
        SyInput.Text = Sy.ToString();
        ReflectionXInput.Text = RefX.ToString();
        ReflectionYInput.Text = RefY.ToString();
    }

    #region Line and Coords operations

    private void DrawRotatedArc(Arc arc, double rotationAngle, double radius, double[][] matrixAffine,
        double[][] matrixProjective, double [][] scaleMatrix)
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
            DrawArc(ShapeCmToPx(arc.Center.X), ShapeCmToPx(arc.Center.Y), CmToPx(radius), adjustedStartAngle, 360,
                Brushes.Black, LineThickness, matrixAffine, matrixProjective, scaleMatrix);
            DrawArc(ShapeCmToPx(arc.Center.X), ShapeCmToPx(arc.Center.Y), CmToPx(radius), 0, adjustedEndAngle,
                Brushes.Black, LineThickness, matrixAffine, matrixProjective, scaleMatrix);
        }
        else
        {
// Малюємо дугу в межах стартового та кінцевого кута 
            DrawArc(ShapeCmToPx(arc.Center.X), ShapeCmToPx(arc.Center.Y), CmToPx(radius), adjustedStartAngle,
                adjustedEndAngle, Brushes.Black, LineThickness, matrixAffine, matrixProjective, scaleMatrix);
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
        double newX = center.X + (point.X - center.X) * cosA - (point.Y - center.Y) * sinA;
        double newY = center.Y + (point.X - center.X) * sinA + (point.Y - center.Y) * cosA;
        return new Dot(newX, newY);
    }

    private Dot ReflectPoint(Dot point, double[][] reflectMatrix)
    {
        
        double  newX = 2*RefX - point.X;
        double  newY = 2*RefY - point.Y;
        /*
        double newX = reflectMatrix[0][0] * point.X + reflectMatrix[1][0] * point.Y +
                      reflectMatrix[2][0];
        double newY = reflectMatrix[0][1] * point.X + reflectMatrix[1][1] * point.Y +
                      reflectMatrix[2][1];
        */
        return new Dot(newX, newY);
    }

    private Dot ScalePoint(Dot point, double[][] scaleMatrix)
    {
        double newX = scaleMatrix[0][0] * point.X + scaleMatrix[1][0] * point.Y +
                      scaleMatrix[2][0];
        double newY = scaleMatrix[0][1] * point.X + scaleMatrix[1][1] * point.Y +
                      scaleMatrix[2][1];
        
        return new Dot(newX, newY);
    }

    private (Dot startPoint, Dot endPoint) GetArcEndPoints(Dot center, double radius, double startAngle,
        double endAngle)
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

    private static double PxToCm(double coord)
    {
        return coord / _pxPerCm;
    }

    private static double ShapeCmToPx(double coord)
    {
        return coord * _pxPerCm;
    }

    #endregion

    private void AffineCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        ProjectiveCheckBox.IsChecked = false; // Выключить проективный чекбокс 
    }

    private void AffineCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        if (ProjectiveCheckBox.IsChecked == false)
        {
            AffineCheckBox.IsChecked = true; // Не позволять оба чекбокса быть выключенными 
        }
    }

    private void ProjectiveCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        AffineCheckBox.IsChecked = false; // Выключить аффинный чекбокс 
    }

    private void ProjectiveCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        if (AffineCheckBox.IsChecked == false)
        {
            ProjectiveCheckBox.IsChecked = true; // Не позволять оба чекбокса быть выключенными 
        }
    }
}

