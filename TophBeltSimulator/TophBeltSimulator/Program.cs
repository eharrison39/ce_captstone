
using TophBeltSimulator.Environment;
using TophBeltSimulator.Haptics;
using TophBeltSimulator.Models;
using TophBeltSimulator.Sensors;
using TophBeltSimulator.Simulation;

SimulationEnvironment environment = new();

environment.AddObstacle(new Obstacle(new Point2D(3, 0)));

environment.AddObstacle(new Obstacle(new Point2D(0, 5)));

environment.AddObstacle(new Obstacle(new Point2D(-4, 0)));

SensorArray sensorArray = new(4, 60, 10);

TophBelt belt = new(4);

Simulation simulation = new(environment, sensorArray, belt);

simulation.RunStep();

for (int i = 0; i < belt.Motors.Count; i++)
{
    Console.WriteLine($"Motor Intensity {i}: {belt.Motors[i].State.Intensity}");
}
