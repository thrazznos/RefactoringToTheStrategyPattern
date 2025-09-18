namespace StrategyCSharp;

public class Strategy
{
    private Type _type;

    protected Strategy(Type type)
    {
        _type = type;
    }

    public string Describe()
    {
        if (_type == Type.Triangle)
        {
            return "Triangle";
        }
        else if (_type == Type.Square)
        {
            return "Square";
        }
        else if (_type == Type.Pentagon)
        {
            return "Pentagon";
        }
        else if (_type == Type.Hexagon)
        {
            return "Hexagon";
        }
        return "";
    }

    public void Draw(ICanvas canvas)
    {
        if (_type == Type.Triangle)
        {
            canvas.DrawVertex(new Point(1, 2));
        }
        else
        {
            canvas.DrawVertex(new Point(0, 2));
            canvas.DrawVertex(new Point(2, 2));
        }
        switch (_type)
        {
            case Type.Pentagon:
                canvas.DrawVertex(new Point(1, 3));
                break;
            case Type.Hexagon:
                canvas.DrawVertex(new Point(3, 1));
                canvas.DrawVertex(new Point(-1, 1));
                break;
        }
    }
}

public class TriangleStrategy : Strategy
{ 
    public TriangleStrategy() : base(Type.Triangle) { }
}

public class SquareStrategy : Strategy
{
    public SquareStrategy() : base(Type.Square) { }
}

public class PentagonStrategy : Strategy
{
    public PentagonStrategy() : base(Type.Pentagon) { }
}

public class HexagonStrategy : Strategy
{
    public HexagonStrategy() : base(Type.Hexagon) { }
}

