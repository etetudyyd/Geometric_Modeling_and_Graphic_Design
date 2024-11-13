// Animation.cs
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

        public Animation(Astroid astroid, ShapeDrawer shapeDrawer, CoordinateSystem coordinateSystem)
        {
            _astroid = astroid;
            _radius = astroid.Radius;
            _shapeDrawer = shapeDrawer;
            _coordinateSystem = coordinateSystem;
        }

        public void StartAnimation(double minRadius, double maxRadius)
        {
            _minRadius = minRadius;
            _maxRadius = maxRadius;
            _animationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(20)  // Shorter interval for smoother animation
            };
            _animationTimer.Tick += AnimationStep;
            _animationTimer.Start();
        }
        
        public void StopAnimation()
        {
            if (_animationTimer != null && _animationTimer.IsEnabled)
            {
                _animationTimer.Stop();
            }
        }

        private void AnimationStep(object sender, EventArgs e)
        {
            _radius += _animationRadiusIncrement;
            if (_radius >= _maxRadius || _radius <= _minRadius)
            {
                _animationRadiusIncrement = -_animationRadiusIncrement;
            }

            // Clear canvas and redraw for updated radius
            _shapeDrawer.ClearCanvas();
            _shapeDrawer.DrawFigure(new Astroid(_astroid.CenterX, _astroid.CenterY, _radius, _astroid.Segments, _astroid.Color, _astroid.Thickness), _coordinateSystem);
        }
    }
}