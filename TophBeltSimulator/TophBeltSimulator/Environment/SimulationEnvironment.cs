using TophBeltSimulator.Models;

namespace TophBeltSimulator.Environment;

public class SimulationEnvironment
{
    public List<Obstacle> Obstacles { get; } = new();
    public List<Wall> Walls { get; } = new();

    public void AddObstacle(Obstacle obstacle)
    {
        Obstacles.Add(obstacle);
    }

    public void RemoveObstacle(Obstacle obstacle)
    {
        Obstacles.Remove(obstacle);
    }

    public void AddWall(Wall wall) => Walls.Add(wall);
}
