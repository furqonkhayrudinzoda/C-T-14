namespace C_T_14;

public class Circle : Shape
{
    private double radius;
    public Circle(string description, double radius) : base(description)
    {
        this.radius = radius;
    }
    public override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
    public override string PrintDescription()
    {
        return $"Circle: {description}, Radius={radius}";
    }
}
