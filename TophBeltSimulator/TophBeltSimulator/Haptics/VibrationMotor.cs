using TophBeltSimulator.Models;

namespace TophBeltSimulator.Haptics;

public class VibrationMotor
{
    public Point2D Position { get; }
    
    public VibrationState State { get; set; }

    public VibrationMotor(Point2D position)
    {
        Position = position;
        State = new VibrationState(0);
    }

    public void SetVibration(double intensity)
    {
        State = new VibrationState(intensity);
    }

    public void TurnOff()
    {
        State = new VibrationState(0);
    }
}