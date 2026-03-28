namespace C_T_14;

public abstract class Shape
{
    protected string description;
    public Shape(string description)
    {
        this.description = description;
    }
    public abstract double CalculateArea();

    public virtual string PrintDescription()
    {
        return "Shape: " + description;
    }
}
