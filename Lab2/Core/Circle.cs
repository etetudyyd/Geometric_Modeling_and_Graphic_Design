using System.Windows.Controls;
using System.Windows.Media;
using Lab2.Core;

namespace Lab1Test.Core.Models;

public class Circle
{
    public Dot Center { get; set; }
    
    public double Radius { get; set; }

    public Circle(Dot center, double radius)
    {
        Center = center;
        Radius = radius;
    }
    
   
}