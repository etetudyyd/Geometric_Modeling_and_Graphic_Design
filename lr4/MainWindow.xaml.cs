using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Math;

namespace lr4
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //Центр екрану
        private double CenterX;
        private double CenterY;

        //Змінні для ліній
        
        private List<BezierCurves> Curves = new List<BezierCurves>();

        //Змінні зсуву мишкою
        private double MouseDX = 0;
        private double MouseDY = 0;

        //Параметр масштабування, пікселів в сантиметрі
        public double GRIDNUM
        {
            get => gridnum;

            set
            {
                if (value > 0)
                    gridnum = value;
            }
        }
        private double gridnum = 50;

        //Параметри самого об'єкта, його місцезнаходження
        private double _X = 0;
        private double _Y = 0;
        private double _Angle = 0;
        private double _Rot_X = 0;
        private double _Rot_Y = 0;



        public MainWindow()
        {
            InitializeComponent();
            canvas.LayoutTransform = new ScaleTransform(1, -1);
            Curves = ReadFromFile(Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName + "/points.txt");
            RenderCanvas();
        }
        
        private async void RenderCanvas()
        {
            //Очистка полотна
            canvas.Children.Clear();
            List<Line> BEZIERLINES = new List<Line>();
            List<Line> BEZIERADDITIONALLINES = new List<Line>();
            CenterX = canvas.ActualWidth / 2;
            CenterY = canvas.ActualHeight / 2;
            
            foreach (BezierCurves arc in Curves)
                BEZIERLINES.AddRange(arc.Lines());
            
            if ((bool)IsAdditionalLinesNeed.IsChecked!)
                foreach (BezierCurves arc in Curves)
                    BEZIERADDITIONALLINES.AddRange(arc.AdditionalLines());



            //Положення в просторі ліній кривої і характеристичного багатокутника
            Transformations.ShiftLines(BEZIERLINES, _X, _Y);
            Transformations.RotateLines(BEZIERLINES, _Angle, _Rot_X, _Rot_Y);
            Transformations.ShiftLines(BEZIERADDITIONALLINES, _X, _Y);
            Transformations.RotateLines(BEZIERADDITIONALLINES, _Angle, _Rot_X, _Rot_Y);

            //Нормалізація ліній в залежності від масштабу, центру і зсуву полотна мишкою
            Transformations.ScaleLines(BEZIERLINES, GRIDNUM);
            Transformations.ShiftLines(BEZIERLINES, MouseDX + CenterX, MouseDY + CenterY);
            Transformations.ScaleLines(BEZIERADDITIONALLINES, GRIDNUM);
            Transformations.ShiftLines(BEZIERADDITIONALLINES, MouseDX + CenterX, MouseDY + CenterY);
            
            foreach (Line line in BEZIERADDITIONALLINES)
            {
                canvas.Children.Add(line);
            }
            foreach (Line line in BEZIERLINES)
            {
                canvas.Children.Add(line);
            }

            //Перемальовуємо картинку
            await Task.Delay(25);
            RenderCanvas();
        }



        //КООРДИНАТНА СІТКА
       


        //Зчитування кривих Безьє 5 порядку з текстового файлу
        private List<BezierCurves> ReadFromFile(string PATH)
        {
            List<BezierCurves> NewCurves = new List<BezierCurves>();
            using (StreamReader sr = new StreamReader(PATH))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] values = line.Split(';');
                    if (values.Length == 12)
                    {
                        Point A = new Point(double.Parse(values[0], new CultureInfo("uk-UA")), double.Parse(values[1], new CultureInfo("uk-UA")));
                        Point B = new Point(double.Parse(values[2], new CultureInfo("uk-UA")), double.Parse(values[3], new CultureInfo("uk-UA")));
                        Point C = new Point(double.Parse(values[4], new CultureInfo("uk-UA")), double.Parse(values[5], new CultureInfo("uk-UA")));
                        Point D = new Point(double.Parse(values[6], new CultureInfo("uk-UA")), double.Parse(values[7], new CultureInfo("uk-UA")));
                        Point E = new Point(double.Parse(values[8], new CultureInfo("uk-UA")), double.Parse(values[9], new CultureInfo("uk-UA")));
                        Point F = new Point(double.Parse(values[10], new CultureInfo("uk-UA")), double.Parse(values[11], new CultureInfo("uk-UA")));
                        NewCurves.Add(new BezierCurves(A, B, C, D, E, F));
                    }
                }
            }
            return NewCurves;
        }
        private void WriteToFile(string PATH, List<BezierCurves> curvesList)
        {
            using (StreamWriter sw = new StreamWriter(PATH))
            {
                foreach (var curve in curvesList)
                {
                    // Writing each point to the file in the format: x1;y1;x2;y2;...;x6;y6
                    sw.WriteLine(
                        $"{curve.P0.X.ToString(new CultureInfo("uk-UA"))};{curve.P0.Y.ToString(new CultureInfo("uk-UA"))};" +
                        $"{curve.P1.X.ToString(new CultureInfo("uk-UA"))};{curve.P1.Y.ToString(new CultureInfo("uk-UA"))};" +
                        $"{curve.P2.X.ToString(new CultureInfo("uk-UA"))};{curve.P2.Y.ToString(new CultureInfo("uk-UA"))};" +
                        $"{curve.P3.X.ToString(new CultureInfo("uk-UA"))};{curve.P3.Y.ToString(new CultureInfo("uk-UA"))};" +
                        $"{curve.P4.X.ToString(new CultureInfo("uk-UA"))};{curve.P4.Y.ToString(new CultureInfo("uk-UA"))};" +
                        $"{curve.P5.X.ToString(new CultureInfo("uk-UA"))};{curve.P5.Y.ToString(new CultureInfo("uk-UA"))}"
                    );
                }
            }
        }
        
        private void Save_Points(object sender, RoutedEventArgs e)
        {
            WriteToFile(Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName + "/points.txt",
                Curves);
        } 


        //З абсолютних координат в відносні
        public Point ResetDot(Point p)
        {
            Point point = new Point(p.X, p.Y);
            point.X -= CenterX;
            point.Y -= CenterY;
            point.X -= MouseDX;
            point.Y -= MouseDY;
            point.X /= GRIDNUM;
            point.Y /= GRIDNUM;
            point = Transformations.RotatePoint(point, -_Angle, _Rot_X, _Rot_Y);
            point = Transformations.ShiftPoint(point, -_X, -_Y);
            return point;
        }

        //Дистанція між точками
        private double DST(Point A, Point B) => Sqrt(Pow(A.X - B.X, 2) + Pow(A.Y - B.Y, 2));

        //Чи поруч точки
        private bool NEAR(Point A, Point B) => Sqrt(Pow(A.X - B.X, 2) + Pow(A.Y - B.Y, 2)) < 0.1;



        //ЛОГІКА ОБРОБКИ МИШКИ
        private Point ClickedPosition;
        //Зміна масштабу колесом мишки
        private void MWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta < 0)
                GRIDNUM -= GRIDNUM * 0.2;
            else if (e.Delta > 0)
                GRIDNUM *= 1.2;
        }
        //Перетягування ПКМ
        private void RightMBDown(object sender, MouseButtonEventArgs e)
        {
            ClickedPosition = e.GetPosition(canvas);
            ClickedPosition.X -= MouseDX;
            ClickedPosition.Y -= MouseDY;
        }

       
        int CurveId = -1;
        //Індекс точки характеристичного багатокутника, яку редагуємо
        int DotBezierIndex = -1;

        private void MMove(object sender, MouseEventArgs e)
        {
            
            var mousePosition = e.GetPosition(canvas);
            Title = $"X/px: {mousePosition.X/GRIDNUM:0.00}, Y/px: {mousePosition.Y/GRIDNUM:0.00}";
            
            //Перетягування полотна
            if (e.RightButton == MouseButtonState.Pressed)
            {
                MouseDX = e.GetPosition(canvas).X - ClickedPosition.X;
                MouseDY = e.GetPosition(canvas).Y - ClickedPosition.Y;
            }
            

            //Режим редагування багатокутників
            if ((bool)IsReshapingNeed.IsChecked! && CurveId != -1)
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    if (DotBezierIndex == 0)
                    {
                        int Previous = CurveId - 1;
                        if (Previous == -1)
                            Previous = Curves.Count - 1;

                        if (NEAR(Curves[CurveId].P0, Curves[Previous].P5))
                            //Якщо є гладкість 1 порядку, то зберігаємо нерозривність
                            Curves[Previous].P5 = ResetDot(Mouse.GetPosition(canvas));

                        Curves[CurveId].P0 = ResetDot(Mouse.GetPosition(canvas));
                        return;
                    }

                    else if (DotBezierIndex == 1)
                    {
                        int Previous = CurveId - 1;
                        if (Previous == -1)
                            Previous = Curves.Count - 1;

                        if ((bool)SmoothCheckBox.IsChecked && NEAR(Curves[CurveId].P0, Curves[Previous].P5))
                        {
                            //Редагуємо точку нашої кривої поточної
                            Curves[CurveId].P1 = ResetDot(Mouse.GetPosition(canvas));

                            BezierCurves PrevBez = Curves[Previous];
                            double PLength = Sqrt(Pow(PrevBez.P5.X - PrevBez.P4.X, 2) + Pow(PrevBez.P5.Y - PrevBez.P4.Y, 2));

                            double deltax = Curves[CurveId].P0.X - Curves[CurveId].P1.X;
                            double deltay = Curves[CurveId].P0.Y - Curves[CurveId].P1.Y;
                            double distance = Sqrt(deltax * deltax + deltay * deltay);
                            deltax /= distance;
                            deltay /= distance;

                            //Нова точка
                            PrevBez.P4 = new Point(Curves[CurveId].P0.X + PLength * deltax, Curves[CurveId].P0.Y + PLength * deltay);
                        }
                        else
                        {
                            Curves[CurveId].P1 = ResetDot(Mouse.GetPosition(canvas));
                        }
                        return;
                    }

                    //Редагування 2 точки. Просто перетягуємо її
                    else if (DotBezierIndex == 2)
                    {
                        Curves[CurveId].P2 = ResetDot(Mouse.GetPosition(canvas));
                        return;
                    }

                    //Редагування 3 точки. Просто перетягуємо її
                    else if (DotBezierIndex == 3)
                    {
                        Curves[CurveId].P3 = ResetDot(Mouse.GetPosition(canvas));
                        return;
                    }

                    else if (DotBezierIndex == 4)
                    {
                        //Редагуємо точку нашої кривої поточної
                        if ((bool)SmoothCheckBox.IsChecked && NEAR(Curves[CurveId].P5, Curves[(CurveId + 1) % Curves.Count].P0))
                        {
                            //Точка поточної кривої, яку редагуємо
                            Curves[CurveId].P4 = ResetDot(Mouse.GetPosition(canvas));

                            //Ми маємо зберегти довжину наступної кривої
                            BezierCurves Next = Curves[(CurveId + 1) % Curves.Count];
                            double nextLength = Sqrt(Pow(Next.P0.X - Next.P1.X, 2) + Pow(Next.P0.Y - Next.P1.Y, 2));

                            //Обчислюємо напрямні вектори і нормалізуємо
                            double deltax = Curves[CurveId].P5.X - Curves[CurveId].P4.X;
                            double deltay = Curves[CurveId].P5.Y - Curves[CurveId].P4.Y;
                            double CD = Sqrt(deltax * deltax + deltay * deltay);
                            deltax /= CD;
                            deltay /= CD;

                            //Нова точка
                            Next.P1 = new Point(Curves[CurveId].P5.X + nextLength * deltax, Curves[CurveId].P5.Y + nextLength * deltay);
                        }
                        else
                        {
                            Curves[CurveId].P4 = ResetDot(Mouse.GetPosition(canvas));
                        }
                        return;
                    }

                    else if (DotBezierIndex == 5)
                    {
                        int Next = (CurveId + 1) % Curves.Count;
                        if (NEAR(Curves[CurveId].P5, Curves[Next].P0))
                            //Якщо є гладкість 1 порядку, то зберігаємо нерозривність
                            Curves[Next].P0 = ResetDot(Mouse.GetPosition(canvas));

                        Curves[CurveId].P5 = ResetDot(Mouse.GetPosition(canvas));
                        return;
                    }
                }
            }
        }

        private void LeftMBDown(object sender, MouseButtonEventArgs e)
        {
            //Визначення точки, яку редагуватимемо при натисненні
            if ((bool)IsReshapingNeed.IsChecked)
            {
                CurveId = -1;
                //Точність пошуку
                double accuracy = 0.1;
                Point SearchingPoint = ResetDot(Mouse.GetPosition(canvas));

                //Проходимось по всім кривим і всім точкам
                foreach (BezierCurves arc in Curves)
                {
                    if (DST(SearchingPoint, arc.P0) < accuracy)
                    {
                        CurveId = Curves.FindIndex(c => c == arc);
                        DotBezierIndex = 0;
                        return;
                    }
                    else if (DST(SearchingPoint, arc.P1) < accuracy)
                    {
                        CurveId = Curves.FindIndex(c => c == arc);
                        DotBezierIndex = 1;
                        return;
                    }
                    else if (DST(SearchingPoint, arc.P2) < accuracy)
                    {
                        CurveId = Curves.FindIndex(c => c == arc);
                        DotBezierIndex = 2;
                        return;
                    }
                    else if (DST(SearchingPoint, arc.P3) < accuracy)
                    {
                        CurveId = Curves.FindIndex(c => c == arc);
                        DotBezierIndex = 3;
                        return;
                    }
                    else if (DST(SearchingPoint, arc.P4) < accuracy)
                    {
                        CurveId = Curves.FindIndex(c => c == arc);
                        DotBezierIndex = 4;
                        return;
                    }
                    else if (DST(SearchingPoint, arc.P5) < accuracy)
                    {
                        CurveId = Curves.FindIndex(c => c == arc);
                        DotBezierIndex = 5;
                        return;
                    }
                }
            }
        }
        private void LeftMBUp(object sender, MouseButtonEventArgs e)
        {
            CurveId = -1;
        }


       
    }
}
