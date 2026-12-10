namespace TophBeltSimulator.Models;

/// <summary>A solid straight wall represented by two endpoints in the simulated room.</summary>
public class Wall
{
    public Point2D Start { get; }
    public Point2D End { get; }

    public Wall(Point2D start, Point2D end)
    {
        Start = start;
        End = end;
    }
}
