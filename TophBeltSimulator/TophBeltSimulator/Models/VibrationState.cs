namespace TophBeltSimulator.Models;

public class VibrationState
{
    public Double Intensity { get; set; }

    public VibrationState(Double intensity)
    {
        Intensity = intensity;
    }
}