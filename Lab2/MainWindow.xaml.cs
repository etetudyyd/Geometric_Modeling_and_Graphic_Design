
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Lab2.Core;

namespace Lab2
{
    public partial class MainWindow : Window
    {
        private CoordinateSystem _coordinateSystem;
        private ShapeDrawer _shapeDrawer;
        private Animation? _animation;

        public static double PxPerCm { get; set; } = 5;
        private double CenterX { get; set; }
        private double CenterY { get; set; }
        private double RotateX { get; set; }
        private double RotateY { get; set; }
        private double Radius { get; set; } = 50;
        private double RotationAngle { get; set; }
        private double MinRadius { get; set; } = 30;
        private double MaxRadius { get; set; } = 70;
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _shapeDrawer = new ShapeDrawer(DrawingCanvas);
            _coordinateSystem = new CoordinateSystem(DrawingCanvas, _shapeDrawer);

            _coordinateSystem.ApplyCoordinateSystemTransformation();
            _coordinateSystem.DrawCoordinateSystem();
            DrawFigure();
        }

        private void DrawFigure()
        {
            Dot center = new Dot(CenterX, CenterY);
            Dot rotateCenter = new Dot(RotateX, RotateY);
            _shapeDrawer.DrawDot(CmToPx(rotateCenter.X), CmToPx(rotateCenter.Y), 4, Brushes.Blue, 1);
            CenterX = center.X;
            CenterY = center.Y;
            Astroid astroid = new Astroid(CenterX, CenterY, Radius, RotationAngle);
            _shapeDrawer.DrawRotatedAstroid(astroid, rotateCenter);
            CalculationsAstroid(astroid);
            GetData();
        }

        public void CalculationsAstroid(Astroid astroid)
        {
            double arcLength = AstroidCalculations.CalculateArcLength(astroid, 0, Math.PI);
            double area = AstroidCalculations.CalculateArea(astroid);
            double curvatureRadius = AstroidCalculations.CalculateCurvatureRadius(astroid, Math.PI / 4);
            var inflectionPoints = AstroidCalculations.CalculateInflectionPoints(astroid);
            
            ArcLengthText.Text = arcLength.ToString("F4");
            AreaText.Text = area.ToString("F4");
            Console.WriteLine($"Curvature Radius at 45°: {curvatureRadius}");
            
            foreach (var point in inflectionPoints)
            {
                Console.WriteLine($"Inflection Point: ({point.X}, {point.Y})");
                _shapeDrawer.DrawDot(CmToPx(point.X), CmToPx(point.Y), 4, Brushes.Red, 1);
            }
        }
        
        private void StartAnimationButton_Click(object sender, RoutedEventArgs e)
        {
            _animation = new Animation(new Astroid(CmToPx(CenterX), CmToPx(CenterY), Radius, RotationAngle), _shapeDrawer, _coordinateSystem, new Dot(RotateX, RotateY));
            _animation?.StartPointAnimation(new Astroid(CenterX, CenterY, Radius, RotationAngle), _shapeDrawer);
        }

        
        private void ApplyRotateParameters_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            double.TryParse(RotateXInput.Text, out double rotateX);
            double.TryParse(RotateYInput.Text, out double rotateY);
            double.TryParse(RotateAngleInput.Text, out double rotationAngle);

            RotateX = rotateX;
            RotateY = rotateY;
            RotationAngle = rotationAngle;
            
            _coordinateSystem.DrawCoordinateSystem();
            DrawFigure();
            
        }
        private void ApplySettingsPxPerCm_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(PxPerCmInput.Text, out double pxPerCm))
            {
                PxPerCm = pxPerCm;
                _coordinateSystem.PxPerCm = pxPerCm;
                
                _coordinateSystem.DrawCoordinateSystem();
                DrawFigure();
            }
        }

        private void ApplyParameters_Click(object sender, RoutedEventArgs e)
        {
            double.TryParse(CenterXInput.Text, out double centerX);
            double.TryParse(CenterYInput.Text, out double centerY);
            double.TryParse(RadiusInput.Text, out double radius);

            CenterX = centerX;
            CenterY = centerY;
            Radius = radius;
            
            _coordinateSystem.DrawCoordinateSystem();
            DrawFigure();
        }

        private void GetData()
        {
            PxPerCmInput.Text = PxPerCm.ToString(CultureInfo.InvariantCulture);
            CenterXInput.Text = CenterX.ToString(CultureInfo.InvariantCulture);
            CenterYInput.Text = CenterY.ToString(CultureInfo.InvariantCulture);
            RadiusInput.Text = Radius.ToString(CultureInfo.InvariantCulture);
            
            RotateXInput.Text = RotateX.ToString(CultureInfo.InvariantCulture);
            RotateYInput.Text = RotateY.ToString(CultureInfo.InvariantCulture);
            RotateAngleInput.Text = RotationAngle.ToString(CultureInfo.InvariantCulture);
            
            MinRadiusInput.Text = MinRadius.ToString(CultureInfo.InvariantCulture);
            MaxRadiusInput.Text = MaxRadius.ToString(CultureInfo.InvariantCulture);
        }

        private void ApplyClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            _shapeDrawer.ClearCanvas();
            _coordinateSystem.DrawCoordinateSystem();
        }

        private void StopAnimationButton_Click(object sender, RoutedEventArgs e)
        {
            _animation?.StopAnimation();
        }


        private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            var mousePosition = e.GetPosition(DrawingCanvas);
            double xCoordCm = mousePosition.X / PxPerCm;
            double yCoordCm = mousePosition.Y / PxPerCm;
            Title =
                $"X/px: {mousePosition.X:0.00}, Y/px: {mousePosition.Y:0.00} X/cm: {xCoordCm:0.00}, Y/cm: {yCoordCm:0.00}";
        }

        private void ApplyAnimationRadius_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(MinRadiusInput.Text, out double minRadius) &&
                double.TryParse(MaxRadiusInput.Text, out double maxRadius))
            {
                MinRadius = minRadius;
                MaxRadius = maxRadius;
                _animation = new Animation(new Astroid(CmToPx(CenterX), CmToPx(CenterY), Radius, RotationAngle), _shapeDrawer, _coordinateSystem, new Dot(RotateX, RotateY));
                _animation.StartAnimation(minRadius, maxRadius);
            }
        }
        
        public static double CmToPx(double coord)
        {
            return coord * PxPerCm;
        }
    }
}