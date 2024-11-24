using System.Windows.Shapes;

namespace Lab3.Core;

public class LineConnection
{
    public Line Line { get; }
    public bool IsStartPoint { get; }

    public LineConnection(Line line, bool isStartPoint)
    {
        Line = line;
        IsStartPoint = isStartPoint;
    }
}