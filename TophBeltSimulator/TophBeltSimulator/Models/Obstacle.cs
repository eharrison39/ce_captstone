namespace TophBeltSimulator.Models;

public class Obstacle
{
    public Point2D Position { get; set; }

    public  Obstacle(Point2D position)
    {
        Position = position;
    }
}