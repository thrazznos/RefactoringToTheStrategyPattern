namespace StrategyCSharp;

public class Widget
{
    private Type type = Type.Triangle;

    public string Describe()
    { 
        var strategy = new Strategy(type);
        return strategy.Describe(type);
    }

    public void SetType(Type type)
    {
        this.type = type;
    }

    public void Draw(ICanvas canvas)
    {
        var strategy = new Strategy(type);
        canvas.DrawVertex(new Point(0, 0));
        canvas.DrawVertex(new Point(2, 0));

        strategy.Draw(type, canvas);
    }
}