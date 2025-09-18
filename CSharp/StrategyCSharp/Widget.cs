namespace StrategyCSharp;

public class Widget
{
    private Strategy strategy;

    public Widget() { }

    public Widget(Strategy strategy)
    {
        this.strategy = strategy;
    }

    public string Describe()
    { 
        return strategy.Describe();
    }

    public void SetStrategy(Strategy strategy)
    {
        this.strategy = strategy;
    }

    public void Draw(ICanvas canvas)
    {
        canvas.DrawVertex(new Point(0, 0));
        canvas.DrawVertex(new Point(2, 0));

        strategy.Draw(canvas);
    }
}