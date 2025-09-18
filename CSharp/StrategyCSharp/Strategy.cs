namespace StrategyCSharp;

public class Strategy
{
    private Type _type;

    public Strategy(Type type)
    {
        _type = type;
    }

    public string Describe(Type type)
    {
        if (type == Type.Triangle)
        {
            return "Triangle";
        }
        else if (type == Type.Square)
        {
            return "Square";
        }
        else if (type == Type.Pentagon)
        {
            return "Pentagon";
        }
        else if (type == Type.Hexagon)
        {
            return "Hexagon";
        }
        return "";
    }

    public void Draw(Type type, ICanvas canvas)
    {
        if (type == Type.Triangle)
        {
            canvas.DrawVertex(new Point(1, 2));
        }
        else
        {
            canvas.DrawVertex(new Point(0, 2));
            canvas.DrawVertex(new Point(2, 2));
        }
        switch (type)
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
