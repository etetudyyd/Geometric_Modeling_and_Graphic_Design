using System;
using Lab1Test.Core.Models;

namespace Lab2.Core
{
    public static class AstroidCalculations
    {
        // Розрахунок довжини дуги
        public static double CalculateArcLength(Astroid astroid, double startAngle, double endAngle)
        {
            int segments = 100; // Розділяємо дугу на малі сегменти для чисельного інтегрування
            double arcLength = 0.0;
            double deltaAngle = (endAngle - startAngle) / segments;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = startAngle + i * deltaAngle;
                double angle2 = angle1 + deltaAngle;

                double x1 = astroid.CenterX + astroid.Radius * Math.Pow(Math.Cos(angle1), 3);
                double y1 = astroid.CenterY + astroid.Radius * Math.Pow(Math.Sin(angle1), 3);

                double x2 = astroid.CenterX + astroid.Radius * Math.Pow(Math.Cos(angle2), 3);
                double y2 = astroid.CenterY + astroid.Radius * Math.Pow(Math.Sin(angle2), 3);

                arcLength += Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
            }

            return arcLength;
        }

        public static double CalculateArea(Astroid astroid)
        {
            return (3.0 / 8.0) * Math.PI * Math.Pow(astroid.Radius, 2);
        }
        
        public static double CalculateCurvatureRadius(Astroid astroid, double angle)
        {
            double cosAngle = Math.Cos(angle);
            double sinAngle = Math.Sin(angle);

            double numerator = Math.Pow(Math.Pow(astroid.Radius, 2) * Math.Abs(cosAngle * sinAngle), 1.5);
            double denominator = Math.Pow(Math.Pow(cosAngle, 4) + Math.Pow(sinAngle, 4), 1.5);

            return denominator != 0 ? numerator / denominator : double.PositiveInfinity;
        }
        
        public static Dot[] CalculateInflectionPoints(Astroid astroid)
        {
            double inflectionDistance = astroid.Radius / Math.Sqrt(2);
            return new[]
            {
                new Dot(astroid.CenterX + inflectionDistance, astroid.CenterY),
                new Dot(astroid.CenterX - inflectionDistance, astroid.CenterY),
                new Dot(astroid.CenterX, astroid.CenterY + inflectionDistance),
                new Dot(astroid.CenterX, astroid.CenterY - inflectionDistance)
            };
        }
    }
}
