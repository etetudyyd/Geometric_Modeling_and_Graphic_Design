using System.Windows;
using System.Windows.Controls;

namespace Lab1;

public abstract class Shape
{
    
    public Point A, B, C, D, E, F, G, H;

    //public double abLength = 71.55, bcRadius = 50, cdLenght = 71.55, deRadius = 20, efLenght = 71.55, fgRadius = 50, ghLenght = 71.55, haRadius = 20;

    public abstract void Draw(Canvas canvas); // Абстрактний метод для малювання
}