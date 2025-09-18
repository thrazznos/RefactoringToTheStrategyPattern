namespace StrategyCSharp;

public class Widget
{
    private Type type = Type.Triangle;

    private static Strategy strategy = new Strategy();

    public string Describe()
    { 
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

        strategy.Draw(type, canvas);
    }
}