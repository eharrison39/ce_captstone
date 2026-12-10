using TophBeltSimulator.Environment;
using TophBeltSimulator.Models;

namespace TophBeltSimulator.Sensors;

public class LidarSensor : ISensor
{
    public Point2D Position { get; set; }
    public double Direction { get; }
    public double FieldOfView { get; }
    public double MaxRange { get; }

    public LidarSensor(Point2D position, double fieldOfView, double direction, double maxRange)
    {
        Position = position;
        FieldOfView = fieldOfView;
        Direction = direction;
        MaxRange = maxRange;
    }

    public SensorReading Scan(SimulationEnvironment environment)
    {
        double closestDistance = MaxRange;

        foreach (Obstacle obstacle in environment.Obstacles)
        {
            closestDistance = ConsiderPoint(obstacle.Position, closestDistance);
        }

        foreach (Wall wall in environment.Walls)
        {
            closestDistance = ConsiderWall(wall, closestDistance);
        }

        if (closestDistance == MaxRange)
        {
            return new SensorReading(0);
        }
        
        return new SensorReading(closestDistance);
    }

    private double ConsiderPoint(Point2D point, double closestDistance)
    {
        double dx = point.X - Position.X;
        double dy = point.Y - Position.Y;
        double distance = Math.Sqrt(dx * dx + dy * dy);
        if (distance > MaxRange) return closestDistance;

        double angleToPoint = Math.Atan2(dy, dx) * 180 / Math.PI;
        // Normalize the difference into [-180, 180] before taking its absolute
        // value. The old code subtracted once from 360, which made values below
        // -180 turn negative and accidentally pass every FOV comparison.
        double angleDifference = Math.Abs((angleToPoint - Direction + 540) % 360 - 180);
        return angleDifference <= FieldOfView / 2 ? Math.Min(closestDistance, distance) : closestDistance;
    }

    private double ConsiderWall(Wall wall, double closestDistance)
    {
        // The old implementation sampled only the ends and the point nearest to
        // the wearer. A wall could cross a sensor's FOV while all three sampled
        // points sat outside of it. Check the sector boundaries as well, so the
        // complete wall segment is represented by the sensor model.
        closestDistance = ConsiderPoint(wall.Start, closestDistance);
        closestDistance = ConsiderPoint(wall.End, closestDistance);
        closestDistance = ConsiderPoint(ClosestPointOnWall(wall), closestDistance);

        foreach (double boundary in new[] { Direction - FieldOfView / 2, Direction + FieldOfView / 2 })
        {
            Point2D rayEnd = PointAtDistance(boundary, MaxRange);
            if (TryGetSegmentIntersection(Position, rayEnd, wall.Start, wall.End, out Point2D intersection))
                closestDistance = ConsiderPoint(intersection, closestDistance);
        }

        return closestDistance;
    }

    private Point2D ClosestPointOnWall(Wall wall)
    {
        double dx = wall.End.X - wall.Start.X;
        double dy = wall.End.Y - wall.Start.Y;
        double lengthSquared = dx * dx + dy * dy;
        if (lengthSquared == 0) return wall.Start;
        double progress = ((Position.X - wall.Start.X) * dx + (Position.Y - wall.Start.Y) * dy) / lengthSquared;
        progress = Math.Clamp(progress, 0, 1);
        return new Point2D(wall.Start.X + progress * dx, wall.Start.Y + progress * dy);
    }

    private Point2D PointAtDistance(double direction, double distance)
    {
        double radians = direction * Math.PI / 180;
        return new Point2D(Position.X + Math.Cos(radians) * distance, Position.Y + Math.Sin(radians) * distance);
    }

    private static bool TryGetSegmentIntersection(Point2D firstStart, Point2D firstEnd, Point2D secondStart, Point2D secondEnd, out Point2D intersection)
    {
        double firstX = firstEnd.X - firstStart.X;
        double firstY = firstEnd.Y - firstStart.Y;
        double secondX = secondEnd.X - secondStart.X;
        double secondY = secondEnd.Y - secondStart.Y;
        double denominator = firstX * secondY - firstY * secondX;

        if (Math.Abs(denominator) < 0.0000001)
        {
            intersection = new Point2D(0, 0);
            return false;
        }

        double startX = secondStart.X - firstStart.X;
        double startY = secondStart.Y - firstStart.Y;
        double firstProgress = (startX * secondY - startY * secondX) / denominator;
        double secondProgress = (startX * firstY - startY * firstX) / denominator;

        if (firstProgress is < 0 or > 1 || secondProgress is < 0 or > 1)
        {
            intersection = new Point2D(0, 0);
            return false;
        }

        intersection = new Point2D(firstStart.X + firstProgress * firstX, firstStart.Y + firstProgress * firstY);
        return true;
    }
}
