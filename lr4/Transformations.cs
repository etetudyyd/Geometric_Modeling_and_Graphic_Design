
using System.Collections.Generic;
using System.Windows;
using System.Windows.Shapes;
using static System.Math;



namespace lr4;

public class Transformations
{
        public static void ShiftLines(List<Line> lines, double deltaX, double deltaY)
        {
            if (deltaX == 0 && deltaY == 0)
                return;

            foreach(Line line in lines)
            {
                line.X1 += deltaX;
                line.X2 += deltaX;
                line.Y1 += deltaY;
                line.Y2 += deltaY;
            }
        }

        public static Point ShiftPoint(Point point, double deltaX, double deltaY)
        {
            return new Point(point.X + deltaX, point.Y + deltaY);
        }

        public static void ScaleLines(List<Line> lines, double scale)
        {
            if (scale == 1)
                return;

            foreach (Line line in lines)
            {
                line.X1 *= scale;
                line.X2 *= scale;
                line.Y1 *= scale;
                line.Y2 *= scale;
            }
        }

        public static void RotateLines(List<Line> lines, double angle, double X, double Y)
        {
            foreach (Line line in lines)
            {
                if (angle == 0)
                    return;

                double originalX1 = line.X1 - X;
                double originalY1 = line.Y1 - Y;
                double originalX2 = line.X2 - X;
                double originalY2 = line.Y2 - Y;
                line.X1 = originalX1 * Cos(angle / 180 * PI) - originalY1 * Sin(angle / 180 * PI) + X;
                line.Y1 = originalX1 * Sin(angle / 180 * PI) + originalY1 * Cos(angle / 180 * PI) + Y;
                line.X2 = originalX2 * Cos(angle / 180 * PI) - originalY2 * Sin(angle / 180 * PI) + X;
                line.Y2 = originalX2 * Sin(angle / 180 * PI) + originalY2 * Cos(angle / 180 * PI) + Y;
            }
        }

        public static Point RotatePoint(Point point, double angle, double X, double Y)
        {
            double originalX = point.X - X;
            double originalY = point.Y - Y;

            return new Point(originalX * Cos(angle / 180 * PI) - originalY * Sin(angle / 180 * PI) + X,
                             originalX * Sin(angle / 180 * PI) + originalY * Cos(angle / 180 * PI) + Y);
        }




    }
