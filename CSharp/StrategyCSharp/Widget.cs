namespace StrategyCSharp;

public class Widget
{
    private Type type = Type.Triangle;

    public string Describe()
    { 
        var strategy = new Strategy();
        return strategy.Describe(type);
    }

    public void SetType(Type type)
    {
        this.type = type;
    }

    public void Draw(ICanvas canvas)
    {
        canvas.DrawVertex(new Point(0, 0));
        canvas.DrawVertex(new Point(2, 0));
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