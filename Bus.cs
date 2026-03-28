namespace C_T_14;

public class Bus : IMovable
{
    private string color;
    private double speed;
    private string model;
    public Bus(string color, double speed, string model)
    {
        this.color = color;
        this.speed = speed;
        this.model = model;
    }
    public string MoveLeft()
    {
        return $"Bus {model} is moving left";
    }
    public string MoveRight()
    {
        return $"Bus {model} is moving right";
    }
}
