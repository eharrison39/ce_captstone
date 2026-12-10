using TophBeltSimulator.Models;

namespace TophBeltSimulator.Haptics;

public class TophBelt
{
    public List<VibrationMotor> Motors { get; }

    public TophBelt(int motorCount)
    {
        Motors = new List<VibrationMotor>();

        for (int i = 0; i < motorCount; i++)
        {
            double angle = i * (360.0 / motorCount);
            double radians = angle * Math.PI / 180.0;
            
            double x = Math.Cos(radians) * 3;
            double y = Math.Sin(radians) * 3;
            
            Motors.Add(new VibrationMotor(new Point2D(x, y)));
        }
    }

    public void TurnOffAllMotors()
    {
        foreach (VibrationMotor vibrationMotor in Motors)
        {
            vibrationMotor.TurnOff();
        }
    }
}