using System;
using System.Windows.Media;
using System.Windows.Threading;

namespace Lab2.Core
{
    public class Animation
    {
        private double _radius;
        private double _minRadius;
        private double _maxRadius;
        private DispatcherTimer _animationTimer;
        private double _animationRadiusIncrement = 1.0;  // Smaller increment for smoother animation
        private ShapeDrawer _shapeDrawer;
        private CoordinateSystem _coordinateSystem;
        private Astroid _astroid;
        private Dot _rotationCenter;
        private double _currentT;

        public Animation(Astroid astroid, ShapeDrawer shapeDrawer, CoordinateSystem coordinateSystem, Dot rotationCenter)
        {
            _astroid = astroid;
            _radius = astroid.Radius;
            _shapeDrawer = shapeDrawer;
            _coordinateSystem = coordinateSystem;
            _rotationCenter = rotationCenter;
        }

        public void StartPointAnimation(Astroid astroid, ShapeDrawer shapeDrawer)
        {
            _astroid = astroid;
            _currentT = 0;
            _animationTimer = null;

            _animationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50) // Швидкість оновлення
            };
            _animationTimer.Tick += (sender, args) =>
            {
                // Очистити полотно
                _coordinateSystem.DrawCoordinateSystem();
                shapeDrawer.DrawRotatedAstroid(astroid, new Dot(0, 0)); // Малюємо фігуру

                // Обчислення поточної точки
                double x = astroid.CenterX + astroid.Radius * Math.Pow(Math.Cos(_currentT), 3);
                double y = astroid.CenterY + astroid.Radius * Math.Pow(Math.Sin(_currentT), 3);

                // Малюємо точку
                shapeDrawer.DrawDot(MainWindow.CmToPx(x), MainWindow.CmToPx(y), 3, Brushes.Green, 1);

                // Обчислення дотичної та нормалі
                double tangentX = -3 * astroid.Radius * Math.Pow(Math.Cos(_currentT), 2) * Math.Sin(_currentT);
                double tangentY = 3 * astroid.Radius * Math.Pow(Math.Sin(_currentT), 2) * Math.Cos(_currentT);

                double normalX = -tangentY; // Нормаль перпендикулярна до дотичної
                double normalY = tangentX;

                double tangentLength = 1;

                // Малюємо дотичну
                shapeDrawer.DrawLine(
                    MainWindow.CmToPx(x),
                    MainWindow.CmToPx(y),
                    MainWindow.CmToPx(x + tangentX * tangentLength),
                    MainWindow.CmToPx(y + tangentY * tangentLength),
                    Brushes.Red,
                    1);

                shapeDrawer.DrawLine(
                    MainWindow.CmToPx(x),
                    MainWindow.CmToPx(y),
                    MainWindow.CmToPx(x - tangentX * tangentLength),
                    MainWindow.CmToPx(y - tangentY * tangentLength),
                    Brushes.Red,
                    1);

                // Малюємо нормаль
                shapeDrawer.DrawLine(
                    MainWindow.CmToPx(x),
                    MainWindow.CmToPx(y),
                    MainWindow.CmToPx(x + normalX * tangentLength),
                    MainWindow.CmToPx(y + normalY * tangentLength),
                    Brushes.Blue,
                    1);

                shapeDrawer.DrawLine(
                    MainWindow.CmToPx(x),
                    MainWindow.CmToPx(y),
                    MainWindow.CmToPx(x - normalX * tangentLength),
                    MainWindow.CmToPx(y - normalY * tangentLength),
                    Brushes.Blue,
                    1);

                // Оновлюємо t
                _currentT += 0.05; // Крок збільшення параметра t
                if (_currentT > 2 * Math.PI)
                    _currentT = 0; // Повторна анімація
            };

            _animationTimer.Start();
        }


        public void StartAnimation(double minRadius, double maxRadius)
        {
            _minRadius = minRadius;
            _maxRadius = maxRadius;
            _animationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(10)  // Shorter interval for smoother animation
            };
            _animationTimer.Tick += AnimationStep;
            _animationTimer.Start();
        }
        
        public void StopAnimation()
        {
            if (_animationTimer.IsEnabled)
            {
                _animationTimer.Stop();
            }
        }

        private void AnimationStep(object? sender, EventArgs e)
        {
            // Оновлюємо радіус
            _radius += _animationRadiusIncrement;

            // Перевіряємо межі радіуса
            if (_radius >= _maxRadius)
            {
                _radius = _maxRadius; // Забезпечуємо, що не перевищує межу
                _animationRadiusIncrement = -Math.Abs(_animationRadiusIncrement); // Зміна напрямку на спадання
            }
            else if (_radius <= _minRadius)
            {
                _radius = _minRadius; // Забезпечуємо, що не виходить за межу
                _animationRadiusIncrement = Math.Abs(_animationRadiusIncrement); // Зміна напрямку на зростання
            }
            
            _shapeDrawer.DrawAnimatedFigure(new Astroid(
                _astroid.CenterX,
                _astroid.CenterY,
                _radius,
                _astroid.RotationAngle
            ), _coordinateSystem, _rotationCenter);
            
        }

    }
}