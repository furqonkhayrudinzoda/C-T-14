namespace C_T_14;
class Car : IMovable
{
    private string color;
    private double speed;
    private string model;
    public Car(string color, double speed, string model)
    {
        this.color = color;
        this.speed = speed;
        this.model = model;
    }
    public string MoveLeft()
    {
        return $"Car {model} is moving left";
    }
    public string MoveRight()
    {
        return $"Car {model} is moving right";
    }
}
