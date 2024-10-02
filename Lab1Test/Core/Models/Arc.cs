namespace Lab1Test.Core.Models;

public class Arc : Circle
{
    private Dot StartDot { get; set; }
    
    private Dot EndDot { get; set; }
    
    private double StartAngle { get; set; }
    
    private double EndAngle { get; set; }
}