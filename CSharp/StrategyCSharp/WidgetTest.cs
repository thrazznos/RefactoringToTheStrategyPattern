using Moq;
using NUnit.Framework;

namespace StrategyCSharp;

public class WidgetTest
{
    [Test]
    public void AWidgetCanBeCreated()
    {
        // ReSharper disable once UnusedVariable
        var w = new Widget();
    }

    [Test]
    public void AWidgetCanDescribeItself()
    {
        var w = new Widget();
        var s = new Strategy(Type.Square);
        w.SetStrategy(s);
        w.Describe();
    }

    [Test]
    public void AWidgetStartsAsATriangle()
    {
        var w = new Widget();
        var s = new Strategy(Type.Triangle);
        w.SetStrategy(s);
        Assert.AreEqual("Triangle", w.Describe());
    }

    //[Test]
    //public void AWidgetSTypeCanBeChangedAtRunTime()
    //{
    //    var w = new Widget();
    //    var s = new Strategy(Type.Square);
    //    Assert.AreEqual("Triangle", w.Describe());
    //    w.SetStrategy(s);

    //    Assert.AreEqual("Square", w.Describe());
    //}

    [Test]
    public void AWidgetCanSetToBeATriangle()
    {
        var w = new Widget();
        var s = new Strategy(Type.Square);
        w.SetStrategy(s);
    }

    [Test]
    public void ATriangularWidgetDescribesItselfAsATriangle()
    {
        var w = new Widget();
        var s = new Strategy(Type.Triangle);
        w.SetStrategy(s);

        Assert.AreEqual("Triangle", w.Describe());
    }

    [Test]
    public void ATriangularWidgetDrawsAsATriangle()
    {
        VerifyCorrectNumberOfVertices(Type.Triangle, 3);
    }

    [Test]
    public void AWidgetCanSetToBeASquare()
    {
        var w = new Widget();
        var s = new Strategy(Type.Square);
        w.SetStrategy(s);
    }

    [Test]
    public void ASquareWidgetDescribesItselfAsASquare()
    {
        var w = new Widget();
        var s = new Strategy(Type.Square);
        w.SetStrategy(s);

        Assert.AreEqual("Square", w.Describe());
    }

    [Test]
    public void ASquareWidgetDrawsAsASquare()
    {
        VerifyCorrectNumberOfVertices(Type.Square, 4);
    }

    [Test]
    public void AWidgetCanSetToBeAPentagon()
    {
        var w = new Widget();
        var s = new Strategy(Type.Pentagon);
        w.SetStrategy(s);
    }

    [Test]
    public void APentagonWidgetDescribesItselfAsAPentagon()
    {
        var w = new Widget();
        var s = new Strategy(Type.Pentagon);
        w.SetStrategy(s);

        Assert.AreEqual("Pentagon", w.Describe());
    }

    [Test]
    public void APentagonWidgetDrawsAsAPentagon()
    {
        VerifyCorrectNumberOfVertices(Type.Pentagon, 5);
    }

    [Test]
    public void AWidgetCanSetToBeAHexagon()
    {
        var w = new Widget();
        var s = new Strategy(Type.Hexagon);
        w.SetStrategy(s);
    }

    [Test]
    public void AHexagonWidgetDescribesItselfAsAHexagon()
    {
        var w = new Widget();
        var s = new Strategy(Type.Hexagon);
        w.SetStrategy(s);

        Assert.AreEqual("Hexagon", w.Describe());
    }

    [Test]
    public void AHexagonWidgetDrawsAsAHexagon()
    {
        VerifyCorrectNumberOfVertices(Type.Hexagon, 6);
    }

    private static void VerifyCorrectNumberOfVertices(Type type, int vertices)
    {
        var w = new Widget();
        var s = new Strategy(type);
        w.SetStrategy(s);

        var c = new Mock<ICanvas>();

        w.Draw(c.Object);

        c.Verify(mock => mock.DrawVertex(It.IsAny<Point>()), Times.Exactly(vertices));
    }
}