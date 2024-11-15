using System;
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

        public Animation(Astroid astroid, ShapeDrawer shapeDrawer, CoordinateSystem coordinateSystem, Dot rotationCenter)
        {
            _astroid = astroid;
            _radius = astroid.Radius;
            _shapeDrawer = shapeDrawer;
            _coordinateSystem = coordinateSystem;
            _rotationCenter = rotationCenter;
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