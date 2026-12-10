using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using TophBeltSimulator.Environment;
using TophBeltSimulator.Haptics;
using TophBeltSimulator.Models;
using TophBeltSimulator.Sensors;
using SimulationEngine = TophBeltSimulator.Simulation.Simulation;

namespace TophBeltSimulator.GUI;

public partial class MainWindow : Window
{
    
    private const double CanvasWidth = 780, CanvasHeight = 570, CenterX = CanvasWidth / 2, CenterY = CanvasHeight / 2;
    private const double BeltRadiusX = 48, BeltRadiusY = 35, PixelsPerMeter = 50, SensorRange = 8, ObstacleRadius = .30;
    private const int MotorCount = 12;
    private readonly SimulationEnvironment environment = new();
    // Sensors mount across the front edge of the belt. Separate 50 degree
    // sectors keep a left-side obstacle from triggering the right-side motors.
    private readonly SensorArray sensorArray = new(
        new[] { 225d, 270d, 315d }, 50, SensorRange,
        new[] { new Point2D(-.68, -.49), new Point2D(0, -.70), new Point2D(.68, -.49) });
    private readonly TophBelt belt = new(MotorCount);
    private readonly Dictionary<Obstacle, Ellipse> obstacleShapes = new();
    private readonly DispatcherTimer trainingTimer;
    private SimulationEngine simulation = null!;
    private Obstacle? draggedObstacle;
    private bool trainingMode;
    private Point2D playerPosition;

    public MainWindow()
    {
        InitializeComponent();
        simulation = new SimulationEngine(environment, sensorArray, belt);
        trainingTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
        trainingTimer.Tick += (_, _) => RefreshScene();
        KeyDown += WindowKeyDown;
        ResetExplorationScene();
    }

    private void ResetExplorationScene()
    {
        trainingMode = false;
        trainingTimer.Stop();
        environment.Obstacles.Clear();
        environment.Walls.Clear();
        playerPosition = new Point2D(0, 0);
        ModeLabel.Text = "EXPLORATION MODE";
        TrainingButton.Content = "Start walking demo";
        ControlHint.Text = "Start with an empty room. Click open space or use Add obstacle, then drag that one object to test each sensor field.";
        RefreshScene();
    }

    private void StartTraining()
    {
        trainingMode = true;
        environment.Obstacles.Clear();
        environment.Walls.Clear();
        // A longer, wider maze. Alternating wall openings require the player to
        // weave between left and right while the exit remains straight ahead.
        environment.AddWall(new Wall(new Point2D(-8.5, -13.2), new Point2D(-8.5, 11.8)));
        environment.AddWall(new Wall(new Point2D(8.5, -13.2), new Point2D(8.5, 11.8)));
        environment.AddWall(new Wall(new Point2D(-8.5, 7.5), new Point2D(1.5, 7.5)));   // go right
        environment.AddWall(new Wall(new Point2D(-1.5, 3.5), new Point2D(8.5, 3.5)));   // go left
        environment.AddWall(new Wall(new Point2D(-8.5, -0.5), new Point2D(1.5, -0.5))); // go right
        environment.AddWall(new Wall(new Point2D(-1.5, -4.5), new Point2D(8.5, -4.5))); // go left
        environment.AddWall(new Wall(new Point2D(-8.5, -8.5), new Point2D(1.5, -8.5))); // go right
        foreach (var point in new[]
                 {
                     new Point2D(4.8, 8.9), new Point2D(-4.8, 4.9),
                     new Point2D(4.7, .8), new Point2D(-4.7, -3.0),
                     new Point2D(4.8, -7.0), new Point2D(5.5, -10.8)
                 })
            environment.AddObstacle(new Obstacle(point));
        playerPosition = new Point2D(0, 10.5);
        ModeLabel.Text = "WALKING DEMO";
        TrainingButton.Content = "Restart walking demo";
        ControlHint.Text = "Use ↑ ↓ ← → to navigate the maze. Follow each opening, avoid orange obstacles, and reach the exit.";
        trainingTimer.Start();
        Focus();
        RefreshScene();
    }

    private void RefreshScene()
    {
        sensorArray.SetWearerPosition(playerPosition);
        simulation.RunStep();
        SimulationCanvas.Children.Clear();
        obstacleShapes.Clear();
        MotorReadoutPanel.Children.Clear();
        DrawGrid();
        DrawSensorFields();
        DrawWalls();
        DrawObstacles();
        if (trainingMode) DrawGoal();
        DrawBeltAndPerson();
        DrawMotors();
        UpdateDashboard();
    }

    private void DrawGrid()
    {
        for (var x = 0; x <= CanvasWidth; x += 50) AddLine(x, 0, x, CanvasHeight, "#14283A", 1);
        for (var y = 0; y <= CanvasHeight; y += 50) AddLine(0, y, CanvasWidth, y, "#14283A", 1);
        AddText("FRONT", CenterX - 21, 18, "#7FA2B9", 11);
        AddText("← LEFT", 18, CenterY - 6, "#7FA2B9", 11);
        AddText("RIGHT →", CanvasWidth - 66, CenterY - 6, "#7FA2B9", 11);
    }

    private void DrawSensorFields()
    {
        for (var index = 0; index < sensorArray.Sensors.Count; index++)
        {
            var sensor = sensorArray.Sensors[index];
            var reading = index < simulation.LastReadings.Count ? simulation.LastReadings[index] : null;
            var detected = reading?.Distance > 0;
            var range = sensor.MaxRange * PixelsPerMeter;
            var mount = ToCanvas(new Point2D(sensor.Position.X - playerPosition.X, sensor.Position.Y - playerPosition.Y));
            var start = sensor.Direction - sensor.FieldOfView / 2;
            var end = sensor.Direction + sensor.FieldOfView / 2;
            var field = new Polygon
            {
                Fill = new SolidColorBrush(Color.Parse(SensorFieldFill(detected))),
                IsHitTestVisible = false
            };
            field.Points.Add(new Point(mount.X, mount.Y));

            const int arcSegments = 20;
            for (var step = 0; step <= arcSegments; step++)
            {
                var radians = DegreesToRadians(start + (end - start) * step / arcSegments);
                field.Points.Add(new Point(mount.X + Math.Cos(radians) * range, mount.Y + Math.Sin(radians) * range));
            }
            Put(field, 0, 0);

            var startRadians = DegreesToRadians(start);
            var endRadians = DegreesToRadians(end);
            AddLine(mount.X, mount.Y, mount.X + Math.Cos(startRadians) * range, mount.Y + Math.Sin(startRadians) * range, SensorFieldEdge(detected), 1.5);
            AddLine(mount.X, mount.Y, mount.X + Math.Cos(endRadians) * range, mount.Y + Math.Sin(endRadians) * range, SensorFieldEdge(detected), 1.5);
            for (var step = 0; step < arcSegments; step++)
            {
                var first = DegreesToRadians(start + (end - start) * step / arcSegments);
                var second = DegreesToRadians(start + (end - start) * (step + 1) / arcSegments);
                AddLine(mount.X + Math.Cos(first) * range, mount.Y + Math.Sin(first) * range, mount.X + Math.Cos(second) * range, mount.Y + Math.Sin(second) * range, SensorFieldEdge(detected), 1.5);
            }

            var directionRadians = DegreesToRadians(sensor.Direction);
            AddLine(mount.X, mount.Y, mount.X + Math.Cos(directionRadians) * range, mount.Y + Math.Sin(directionRadians) * range, SensorFieldEdge(detected), 1);
            var labelX = mount.X + Math.Cos(directionRadians) * 135 - 42;
            var labelY = mount.Y + Math.Sin(directionRadians) * 135 - 7;
            AddText($"S{index + 1} {SensorZone(index)}  {sensor.FieldOfView:0}°", labelX, labelY, detected ? "#8CFFD0" : "#B9F2FF", 10, FontWeight.Bold);
        }
    }

    private void DrawBeltAndPerson()
    {
        var beltShape = new Ellipse { Width = BeltRadiusX * 2, Height = BeltRadiusY * 2, Stroke = new SolidColorBrush(Color.Parse("#58D6FF")), StrokeThickness = 3, Fill = new SolidColorBrush(Color.Parse("#163D5080")) };
        Put(beltShape, CenterX - BeltRadiusX, CenterY - BeltRadiusY);
        var body = new Ellipse { Width = 36, Height = 52, Fill = new SolidColorBrush(Color.Parse("#EAF7FF")), Stroke = Brushes.White, StrokeThickness = 2 };
        Put(body, CenterX - 18, CenterY - 26);
        AddText("YOU", CenterX - 13, CenterY - 7, "#0B1A27", 11, FontWeight.Bold);
        AddText("ELLIPTICAL BELT", CenterX - 49, CenterY + BeltRadiusY + 14, "#66CBEA", 10);
    }

    private void DrawMotors()
    {
        for (var i = 0; i < MotorCount; i++)
        {
            // Each front-facing sensor drives four nearby motors.  Drawing the
            // groups in their matching front-left, front-center, and front-right
            // zones prevents a front obstacle from appearing to activate the back.
            var radians = DegreesToRadians(MotorAngle(i));
            var x = CenterX + Math.Cos(radians) * (BeltRadiusX - 10);
            var y = CenterY + Math.Sin(radians) * (BeltRadiusY - 7);
            var intensity = belt.Motors[i].State.Intensity;
            var size = 12 + intensity * 18;
            var motor = new Ellipse { Width = size, Height = size, Fill = new SolidColorBrush(IntensityColor(intensity)), Stroke = Brushes.White, StrokeThickness = intensity > 0 ? 1.5 : .5 };
            Put(motor, x - size / 2, y - size / 2);
            AddText((i + 1).ToString(), x - 3, y - 6, intensity > .5 ? "#05111D" : "#DFF7FF", 9, FontWeight.Bold);
            MotorReadoutPanel.Children.Add(new TextBlock { Text = $"M{i + 1:00}  {MotorDirection(i),-11} {intensity * 100,3:0}%", Foreground = new SolidColorBrush(IntensityColor(intensity)), FontSize = 12 });
        }
    }

    private void DrawObstacles()
    {
        foreach (var obstacle in environment.Obstacles)
        {
            var relative = RelativeToPlayer(obstacle);
            var (x, y) = ToCanvas(relative);
            var distance = Distance(relative);
            var close = distance < 1.4;
            var shape = new Ellipse { Width = 30, Height = 30, Fill = new SolidColorBrush(Color.Parse(close ? "#FF5D3D" : "#F6A01A")), Stroke = Brushes.White, StrokeThickness = 1.5 };
            Put(shape, x - 15, y - 15);
            shape.PointerPressed += ObstaclePointerPressed;
            obstacleShapes.Add(obstacle, shape);
            AddText($"{distance:0.0} m", x - 18, y - 33, close ? "#FF8A70" : "#FFD38B", 11, FontWeight.Bold);
        }
    }

    private void DrawWalls()
    {
        foreach (Wall wall in environment.Walls)
        {
            var start = ToCanvas(new Point2D(wall.Start.X - playerPosition.X, wall.Start.Y - playerPosition.Y));
            var end = ToCanvas(new Point2D(wall.End.X - playerPosition.X, wall.End.Y - playerPosition.Y));
            AddLine(start.X, start.Y, end.X, end.Y, "#8EA8BA", 10);
            AddLine(start.X, start.Y, end.X, end.Y, "#D7E6ED", 2);
        }
    }

    private void DrawGoal()
    {
        var (x, y) = ToCanvas(new Point2D(-playerPosition.X, -12.4 - playerPosition.Y));
        var goal = new Rectangle { Width = 108, Height = 16, Fill = new SolidColorBrush(Color.Parse("#43E68B")), RadiusX = 4, RadiusY = 4 };
        Put(goal, x - 54, y - 8);
        AddText("EXIT", x - 14, y - 28, "#81FFB8", 12, FontWeight.Bold);
    }

    private void UpdateDashboard()
    {
        var distances = environment.Obstacles.Select(o => Distance(RelativeToPlayer(o)))
            .Concat(environment.Walls.Select(w => DistanceToSegment(playerPosition, w)))
            .ToList();
        var nearest = distances.Count == 0 ? double.PositiveInfinity : distances.Min();
        NearestDistanceText.Text = double.IsPositiveInfinity(nearest) ? "No obstacle in range" : $"Nearest: {nearest:0.00} m";
        NearestDistanceText.Foreground = new SolidColorBrush(IntensityColor(Math.Clamp(1 / Math.Max(nearest, .01), 0, 1)));
        var active = belt.Motors.Select((motor, index) => (motor.State.Intensity, index)).Where(x => x.Intensity > 0).OrderByDescending(x => x.Intensity).FirstOrDefault();
        FeedbackText.Text = active.Intensity > 0 ? $"Strongest vibration: Motor {active.index + 1} ({MotorDirection(active.index)}), {active.Intensity * 100:0}%" : "No obstacle detected within the provisional 8 m sensing range.";
    }

    private void SimulationCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (trainingMode || e.Source is Ellipse) return;
        var relative = FromCanvas(e.GetPosition(SimulationCanvas));
        if (!IsOutsideBelt(relative)) return;
        environment.AddObstacle(new Obstacle(new Point2D(relative.X + playerPosition.X, relative.Y + playerPosition.Y)));
        RefreshScene();
    }

    private void ObstaclePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        draggedObstacle = obstacleShapes.FirstOrDefault(pair => ReferenceEquals(pair.Value, sender)).Key;
        if (draggedObstacle != null) e.Pointer.Capture(SimulationCanvas);
        e.Handled = true;
    }

    private void SimulationCanvasPointerMoved(object? sender, PointerEventArgs e)
    {
        if (draggedObstacle == null || trainingMode) return;
        var relative = FromCanvas(e.GetPosition(SimulationCanvas));
        relative = KeepOutsideBelt(relative);
        draggedObstacle.Position = new Point2D(relative.X + playerPosition.X, relative.Y + playerPosition.Y);
        RefreshScene();
        e.Handled = true;
    }

    private void SimulationCanvasPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        draggedObstacle = null;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    private void WindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (!trainingMode) return;
        const double step = .22;
        var next = e.Key switch { Key.Up => new Point2D(playerPosition.X, playerPosition.Y - step), Key.Down => new Point2D(playerPosition.X, playerPosition.Y + step), Key.Left => new Point2D(playerPosition.X - step, playerPosition.Y), Key.Right => new Point2D(playerPosition.X + step, playerPosition.Y), _ => playerPosition };
        if (next.Equals(playerPosition)) return;
        var candidate = new Point2D(Math.Clamp(next.X, -8.0, 8.0), Math.Clamp(next.Y, -13.0, 11.3));
        if (environment.Walls.Any(w => DistanceToSegment(candidate, w) < BeltCollisionRadius))
        {
            ControlHint.Text = "That would put the belt into a wall — use the next opening.";
        }
        else if (environment.Obstacles.Any(o => !IsOutsideBelt(new Point2D(o.Position.X - candidate.X, o.Position.Y - candidate.Y))))
        {
            ControlHint.Text = "That would put an obstacle inside the belt — move around it.";
        }
        else
        {
            playerPosition = candidate;
            if (playerPosition.Y < -11.7) ControlHint.Text = "You reached the exit! You navigated the maze using the belt feedback.";
        }
        RefreshScene();
        e.Handled = true;
    }

    private void AddObstacleClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var placed = new Point2D(3.2, -2.8);
        while (!IsOutsideBelt(new Point2D(placed.X - playerPosition.X, placed.Y - playerPosition.Y)) || environment.Obstacles.Any(o => Distance(new Point2D(o.Position.X - placed.X, o.Position.Y - placed.Y)) < .8)) placed = new Point2D(placed.X - .7, placed.Y + .5);
        environment.AddObstacle(new Obstacle(placed));
        RefreshScene();
    }

    private void ResetSceneClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => ResetExplorationScene();
    private void TrainingButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => StartTraining();
    private Point2D RelativeToPlayer(Obstacle obstacle) => new(obstacle.Position.X - playerPosition.X, obstacle.Position.Y - playerPosition.Y);
    private static double Distance(Point2D point) => Math.Sqrt(point.X * point.X + point.Y * point.Y);
    private static double BeltRadiusXMeters => BeltRadiusX / PixelsPerMeter;
    private static double BeltRadiusYMeters => BeltRadiusY / PixelsPerMeter;
    private static double BeltCollisionRadius => Math.Max(BeltRadiusXMeters, BeltRadiusYMeters);
    private static bool IsOutsideBelt(Point2D relativeObstacle)
    {
        var xRadius = BeltRadiusXMeters + ObstacleRadius;
        var yRadius = BeltRadiusYMeters + ObstacleRadius;
        return relativeObstacle.X * relativeObstacle.X / (xRadius * xRadius) + relativeObstacle.Y * relativeObstacle.Y / (yRadius * yRadius) >= 1;
    }
    private static Point2D KeepOutsideBelt(Point2D point)
    {
        var xRadius = BeltRadiusXMeters + ObstacleRadius;
        var yRadius = BeltRadiusYMeters + ObstacleRadius;
        var normalizedDistance = Math.Sqrt(point.X * point.X / (xRadius * xRadius) + point.Y * point.Y / (yRadius * yRadius));
        if (normalizedDistance >= 1) return point;
        if (normalizedDistance < .001) return new Point2D(0, -yRadius);
        return new Point2D(point.X / normalizedDistance, point.Y / normalizedDistance);
    }
    private static double DistanceToSegment(Point2D point, Wall wall)
    {
        var dx = wall.End.X - wall.Start.X;
        var dy = wall.End.Y - wall.Start.Y;
        var lengthSquared = dx * dx + dy * dy;
        if (lengthSquared == 0) return Distance(new Point2D(point.X - wall.Start.X, point.Y - wall.Start.Y));
        var progress = ((point.X - wall.Start.X) * dx + (point.Y - wall.Start.Y) * dy) / lengthSquared;
        progress = Math.Clamp(progress, 0, 1);
        return Distance(new Point2D(point.X - (wall.Start.X + progress * dx), point.Y - (wall.Start.Y + progress * dy)));
    }
    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180;
    private static Color IntensityColor(double intensity) => intensity switch { > .75 => Color.Parse("#EBFFFF"), > .45 => Color.Parse("#56DAFF"), > 0 => Color.Parse("#247795"), _ => Color.Parse("#345066") };
    private static string SensorFieldFill(bool detected) => detected ? "#27D99A58" : "#1D4D6330";
    private static string SensorFieldEdge(bool detected) => detected ? "#4CF1B0" : "#4FADC9";
    private static string SensorZone(int index) => index switch { 0 => "LEFT", 1 => "CENTER", _ => "RIGHT" };
    private static string MotorDirection(int index) => $"S{index / 4 + 1} {SensorZone(index / 4)}";
    private static double MotorAngle(int index)
    {
        var sensorIndex = index / 4;
        var motorWithinSensor = index % 4;
        var sensorDirections = new[] { 225d, 270d, 315d };
        var withinGroupOffsets = new[] { -18d, -6d, 6d, 18d };
        return sensorDirections[sensorIndex] + withinGroupOffsets[motorWithinSensor];
    }
    private (double X, double Y) ToCanvas(Point2D point) => (CenterX + point.X * PixelsPerMeter, CenterY + point.Y * PixelsPerMeter);
    private Point2D FromCanvas(Point point) => new((point.X - CenterX) / PixelsPerMeter, (point.Y - CenterY) / PixelsPerMeter);
    private void Put(Control control, double x, double y) { Canvas.SetLeft(control, x); Canvas.SetTop(control, y); SimulationCanvas.Children.Add(control); }
    private void AddLine(double x1, double y1, double x2, double y2, string color, double thickness) => Put(new Line { StartPoint = new Point(x1, y1), EndPoint = new Point(x2, y2), Stroke = new SolidColorBrush(Color.Parse(color)), StrokeThickness = thickness }, 0, 0);
    private void AddText(string text, double x, double y, string color, double size, FontWeight? weight = null) => Put(new TextBlock { Text = text, Foreground = new SolidColorBrush(Color.Parse(color)), FontSize = size, FontWeight = weight ?? FontWeight.Normal }, x, y);
}
