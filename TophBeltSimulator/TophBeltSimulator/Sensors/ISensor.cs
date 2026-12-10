using TophBeltSimulator.Environment;
using TophBeltSimulator.Models;

namespace TophBeltSimulator.Sensors;

public interface ISensor
{
    Point2D Position { get; set; }
    
    double Direction { get; }
    
    double FieldOfView { get; }

    double MaxRange { get; }

    SensorReading Scan(SimulationEnvironment environment);
}
