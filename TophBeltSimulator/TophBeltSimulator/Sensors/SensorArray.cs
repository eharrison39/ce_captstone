using TophBeltSimulator.Models;

namespace TophBeltSimulator.Sensors;

public class SensorArray
{
    public List<ISensor> Sensors { get; }
    private readonly List<Point2D> mountingOffsets = new();

    public SensorArray(int sensorCount, double fieldOfView, double maxRange)
    {
        Sensors = new List<ISensor>();

        for (int i = 0; i < sensorCount; i++)
        {
            double angle = i * (360 / sensorCount);
            Sensors.Add(new LidarSensor(new Point2D(0, 0), fieldOfView, angle, maxRange));
            mountingOffsets.Add(new Point2D(0, 0));
        }
    }

    public SensorArray(IEnumerable<double> directions, double fieldOfView, double maxRange)
    {
        Sensors = new List<ISensor>();

        foreach (double direction in directions)
        {
            Sensors.Add(new LidarSensor(new Point2D(0, 0), fieldOfView, direction, maxRange));
            mountingOffsets.Add(new Point2D(0, 0));
        }
    }

    public SensorArray(IEnumerable<double> directions, double fieldOfView, double maxRange, IEnumerable<Point2D> sensorMountingOffsets)
    {
        Sensors = new List<ISensor>();
        mountingOffsets = sensorMountingOffsets.ToList();
        var sensorDirections = directions.ToList();

        if (sensorDirections.Count != mountingOffsets.Count)
            throw new ArgumentException("Every sensor needs one mounting offset.", nameof(sensorMountingOffsets));

        for (int index = 0; index < sensorDirections.Count; index++)
            Sensors.Add(new LidarSensor(mountingOffsets[index], fieldOfView, sensorDirections[index], maxRange));
    }

    public void SetWearerPosition(Point2D position)
    {
        for (int index = 0; index < Sensors.Count; index++)
        {
            Point2D offset = mountingOffsets[index];
            Sensors[index].Position = new Point2D(position.X + offset.X, position.Y + offset.Y);
        }
    }
}
