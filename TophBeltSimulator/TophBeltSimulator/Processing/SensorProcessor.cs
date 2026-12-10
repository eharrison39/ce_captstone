using TophBeltSimulator.Environment;
using TophBeltSimulator.Models;
using TophBeltSimulator.Sensors;

namespace TophBeltSimulator.Processing;

public class SensorProcessor
{
    public List<SensorReading> Process(List<ISensor> sensors, SimulationEnvironment environment)
    {
        List<SensorReading> readings = new();

        foreach (ISensor sensor in sensors)
        {
            SensorReading reading = sensor.Scan(environment);
            readings.Add(reading);
        }

        return readings;
    }
}
