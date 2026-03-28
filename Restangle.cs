namespace C_T_14;

public class Restangle : Shape
{
    private double length;
    private double width;
    public Restangle(string description, double length, double width) : base(description)
    {
        this.length = length;
        this.width = width;
    }
     public override double CalculateArea()
    {
        return length * width;
    }

    public override string PrintDescription()
    {
        return $"Rectangle: {description}, Length={length}, Width={width}";
    }
}
