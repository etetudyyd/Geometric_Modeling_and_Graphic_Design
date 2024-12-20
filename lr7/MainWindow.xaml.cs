using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace lr7
{
    public partial class MainWindow : Window
    {
        private const double Angle = 22.5; // Кут повороту в градусах

        public MainWindow()
        {
            InitializeComponent();
            MainCanvas.LayoutTransform = new ScaleTransform(1, -1);
            DrawFractal(1, 300); // За замовчуванням 1 ітерація і довжина лінії 300
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            int iterations = (int)IterationsSlider.Value; // Отримуємо значення з слайдера для ітерацій
            double lineLength = LengthSlider.Value; // Отримуємо значення з слайдера для довжини лінії
            MainCanvas.Children.Clear(); // Очищення Canvas перед новим малюнком
            DrawFractal(iterations, lineLength); // Малюємо фрактал з новими значеннями
        }

        private void IterationsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Оновлюємо текстовий блок, щоб відображати поточну кількість ітерацій
            IterationsTextBlock.Text = $"Iterations: {IterationsSlider.Value}";
        }

        private void LengthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Оновлюємо текстовий блок, щоб відображати поточну довжину лінії
            LengthTextBlock.Text = $"Line Length: {LengthSlider.Value}";
        }

        private void DrawFractal(int iterations, double lineLength)
        {
            // Початкова точка
            Point startPoint = new Point(600, 100);
            double initialAngle = 270; // Початковий кут (вертикальна лінія)

            // Генерація команди малювання фрактала
            string instructions = GenerateLSystem("X", iterations);

            // Малювання фрактала на полотні
            DrawLSystem(instructions, startPoint, lineLength / Math.Pow(3, iterations - 1), initialAngle);
        }


        private string GenerateLSystem(string axiom, int iterations)
        {
            // Правила переписування
            Dictionary<char, string> rules = new Dictionary<char, string>
            {
                { 'X', "F" },
                { 'F', "FF+[+F-F-F]-[-F+F+F]" }
            };

            string result = axiom;

            for (int i = 0; i < iterations; i++)
            {
                string next = "";
                foreach (char c in result)
                {
                    if (rules.ContainsKey(c))
                        next += rules[c]; // Застосовуємо правило
                    else
                        next += c; // Додаємо символ без змін
                }
                result = next;
            }

            return result;
        }

        private void DrawLSystem(string instructions, Point startPoint, double length, double angle)
        {
            Stack<(Point, double)> stateStack = new Stack<(Point, double)>();
            Point currentPoint = startPoint;

            foreach (char command in instructions)
            {
                switch (command)
                {
                    case 'F': // Малюємо лінію вперед
                        Point nextPoint = new Point(
                            currentPoint.X + length * Math.Cos(angle * Math.PI / 180),
                            currentPoint.Y - length * Math.Sin(angle * Math.PI / 180)
                        );

                        DrawLine(currentPoint, nextPoint, Brushes.Black);
                        currentPoint = nextPoint;
                        break;

                    case '+': // Поворот ліворуч
                        angle += Angle;
                        break;

                    case '-': // Поворот праворуч
                        angle -= Angle;
                        break;

                    case '[': // Збереження стану
                        stateStack.Push((currentPoint, angle));
                        break;

                    case ']': // Відновлення стану
                        (currentPoint, angle) = stateStack.Pop();
                        break;
                }
            }
        }

        private void DrawLine(Point start, Point end, Brush color)
        {
            Line line = new Line
            {
                X1 = start.X,
                Y1 = start.Y,
                X2 = end.X,
                Y2 = end.Y,
                Stroke = color,
                StrokeThickness = 2
            };

            MainCanvas.Children.Add(line); // Додаємо лінію на Canvas
        }
    }
}
