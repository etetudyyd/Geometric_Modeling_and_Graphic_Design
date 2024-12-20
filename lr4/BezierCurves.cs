using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using static System.Math;

namespace lr4
{
    //Кривими Безьє п’ятого порядку
    public class BezierCurves
    {
        //Кількісіть ліній в 1 кривій
        public static readonly int LINES_COUNT = 10;

        public List<Point> CurvePoints = new List<Point>();
        //Власне, лінії самої кривої Безьє п’ятого порядку
        public List<Line> CurveLines = new List<Line>();
        //Лінії характеристичного багатокутника кривої Безьє п’ятого порядку
        public List<Line> СharacteristicPolygonLines = new List<Line>();


        //Точки х-ного багатокутника Безьє п’ятого порядку
        public Point P0
        {
            set
            {
                p0 = value;
                ReCalcLines();
            }
            get => p0;
        }
        private Point p0;
        public Point P1
        {
            set
            {
                p1 = value;
                ReCalcLines();
            }
            get => p1;
        }
        private Point p1;
        public Point P2
        {
            set
            {
                p2 = value;
                ReCalcLines();
            }
            get => p2;
        }
        private Point p2;
        public Point P3
        {
            set
            {
                p3 = value;
                ReCalcLines();
            }
            get => p3;
        }
        private Point p3;
        public Point P4
        {
            set
            {
                p4 = value;
                ReCalcLines();
            }
            get => p4;
        }
        private Point p4;
        public Point P5
        {
            set
            {
                p5 = value;
                ReCalcLines();
            }
            get => p5;
        }
        private Point p5;

        //Конструктор - передаємо просто точки
        public BezierCurves(Point _P0, Point _P1, Point _P2, Point _P3, Point _P4, Point _P5)
        {
            p0 = _P0;
            p1 = _P1;
            p2 = _P2;
            p3 = _P3;
            p4 = _P4;
            p5 = _P5;
            ReCalcLines();
        }

        //Обчислення ліній кривої Безьє
        public void CalculateLines()
        {
            double step = 1.0 / LINES_COUNT;
            CurveLines.Clear();
            for (double t = 0; t < 1 - step; t += step)
            {
                CurveLines.Add(new Line()
                {
                    X1 = CalculateBezierPoint(t).X,
                    Y1 = CalculateBezierPoint(t).Y,
                    X2 = CalculateBezierPoint(t + step).X,
                    Y2 = CalculateBezierPoint(t + step).Y
                });

            }
        }
        //Формула кривої Безьє п’ятого порядку
        private Point CalculateBezierPoint(double t)
        {
            double X = Pow(1 - t, 5) * P0.X + 5 * t * Pow(1 - t, 4) * P1.X + 10 * Pow(t, 2) * Pow(1 - t, 3) * P2.X +
                    10 * Pow(t, 3) * Pow(1 - t, 2) * P3.X + 5 * Pow(t, 4) * (1 - t) * P4.X + Pow(t, 5) * P5.X;
            double Y = Pow(1 - t, 5) * P0.Y + 5 * t * Pow(1 - t, 4) * P1.Y + 10 * Pow(t, 2) * Pow(1 - t, 3) * P2.Y +
                    10 * Pow(t, 3) * Pow(1 - t, 2) * P3.Y + 5 * Pow(t, 4) * (1 - t) * P4.Y + Pow(t, 5) * P5.Y; ;
            return new Point(X, Y);
        }

        //Обчислення додаткових ліній
        public void SetСharacteristicPolygonLines()
        {
            СharacteristicPolygonLines.Clear();
            СharacteristicPolygonLines.Add(new Line()
            {
                X1 = P0.X,
                X2 = P1.X,
                Y1 = P0.Y,
                Y2 = P1.Y,
            });
            СharacteristicPolygonLines.Add(new Line()
            {
                X1 = P1.X,
                X2 = P2.X,
                Y1 = P1.Y,
                Y2 = P2.Y,
            });
            СharacteristicPolygonLines.Add(new Line()
            {
                X1 = P3.X,
                X2 = P2.X,
                Y1 = P3.Y,
                Y2 = P2.Y,
            });
            СharacteristicPolygonLines.Add(new Line()
            {
                X1 = P3.X,
                X2 = P4.X,
                Y1 = P3.Y,
                Y2 = P4.Y,
            });
            СharacteristicPolygonLines.Add(new Line()
            {
                X1 = P5.X,
                X2 = P4.X,
                Y1 = P5.Y,
                Y2 = P4.Y,
            });
        }



        //Перерахунок всіх ліній кривої і характеристичного багатокутника
        private void ReCalcLines()
        {
            CalculateLines();
            SetСharacteristicPolygonLines();
        }

        public List<Point> Points()
        {
            List<Point> Points = new List<Point>();
            foreach (Point point in CurvePoints)
            {
                Points.Add(new Point
                {
                    X = point.X,
                    Y = point.Y
                    
                });
            }
            return Points;
        }

        //Лінії кривої Безьє
        public List<Line> Lines()
        {
            List<Line> Lines = new List<Line>();
            foreach (Line line in CurveLines)
            {
                Lines.Add(new Line()
                {
                    X1 = line.X1,
                    X2 = line.X2,
                    Y1 = line.Y1,
                    Y2 = line.Y2,
                    Stroke = Brushes.Black,
                    StrokeThickness = 3
                });
            }
            return Lines;
        }

        
        //Лінії характеристичного багатокутника кривої Безьє
        public List<Line> AdditionalLines()
        {
            List<Line> Lines = new List<Line>();
            foreach (Line line in СharacteristicPolygonLines)
            {
                Lines.Add(new Line()
                {
                    X1 = line.X1,
                    X2 = line.X2,
                    Y1 = line.Y1,
                    Y2 = line.Y2,
                    Stroke = Brushes.CornflowerBlue,
                    StrokeThickness = 2
                });
            }
            return Lines;
        }

    }
}