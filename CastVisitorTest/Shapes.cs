namespace CastVisitorTest;

public interface IMovable
{
    void Move(double deltaX, double deltaY);
}

public interface IShapeVisitor
{
    void Visit(Circle circle);
    void Visit(Rectangle rectangle);
    void Visit(Logic logic);
}


public abstract class Shape
{
    public abstract void Accept(IShapeVisitor visitor);
}


public class Circle : Shape, IMovable
{
    public double Radius { get; set; }
    public double X { get; set; }
    public double Y { get; set; }

    public Circle(double radius, double x, double y)
    {
        Radius = radius;
        X = x;
        Y = y;
    }

    public void Move(double deltaX, double deltaY)
    {
        X += deltaX;
        Y += deltaY;
    }

    public override void Accept(IShapeVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public class Rectangle : Shape, IMovable
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double X { get; set; }
    public double Y { get; set; }

    public Rectangle(double width, double height, double x, double y)
    {
        Width = width;
        Height = height;
        X = x;
        Y = y;
    }

    public void Move(double deltaX, double deltaY)
    {
        X += deltaX;
        Y += deltaY;
    }

    public override void Accept(IShapeVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public class Logic : Shape
{
    public string State { get; set; }


    public Logic(string state)
    {
        State = state;
    }


    public override void Accept(IShapeVisitor visitor)
    {
        visitor.Visit(this);
    }
}

// Визитор для перемещения фигур
public class MoveVisitor : IShapeVisitor
{
    private readonly double _deltaX;
    private readonly double _deltaY;

    public MoveVisitor(double deltaX, double deltaY)
    {
        _deltaX = deltaX;
        _deltaY = deltaY;
    }

    public void Visit(Circle circle)
    {
        circle.Move(_deltaX, _deltaY);
    }

    public void Visit(Rectangle rectangle)
    {
        rectangle.Move(_deltaX, _deltaY);
    }

    public void Visit(Logic logic)
    {

    }
}
