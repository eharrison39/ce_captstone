namespace TophBeltSimulator.Models;

public class SensorReading
{
    public double Distance { get; set; }

    public SensorReading(Double distance)
    {
        Distance = distance;
    }
}