using TophBeltSimulator.Models;

namespace TophBeltSimulator.Haptics;

public class HapticMapper
{
    public void ApplyReading(TophBelt belt, int motorIndex, SensorReading reading)
    {
        if (reading.Distance <= 0)
        {
            belt.Motors[motorIndex].TurnOff();
            return;
        }
        
        double intensity = 1.0 / reading.Distance;
        intensity = Math.Clamp(intensity, 0.0, 1.0);
        belt.Motors[motorIndex].SetVibration(intensity);
    }
}