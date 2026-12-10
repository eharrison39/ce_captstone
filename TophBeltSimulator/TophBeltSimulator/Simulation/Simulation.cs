using TophBeltSimulator.Environment;
using TophBeltSimulator.Haptics;
using TophBeltSimulator.Models;
using TophBeltSimulator.Processing;
using TophBeltSimulator.Sensors;

namespace TophBeltSimulator.Simulation;

public class Simulation
{
    public SimulationEnvironment Environment { get; }
    public SensorArray SensorArray { get; }
    public TophBelt Belt { get; }
    public IReadOnlyList<SensorReading> LastReadings { get; private set; } = Array.Empty<SensorReading>();
    
    private SensorProcessor sensorProcessor { get; }
    private HapticMapper hapticMapper { get; }

    public Simulation(SimulationEnvironment environment, SensorArray sensorArray, TophBelt belt)
    {
        Environment = environment;
        SensorArray = sensorArray;
        Belt = belt;
        
        sensorProcessor = new SensorProcessor();
        hapticMapper = new HapticMapper();
    }

    public void RunStep()
    {
        Belt.TurnOffAllMotors();
        List<SensorReading> readings = sensorProcessor.Process(SensorArray.Sensors, Environment);
        LastReadings = readings;

        if (readings.Count == 0)
            return;

        int motorsPerSensor = Math.Max(1, Belt.Motors.Count / readings.Count);

        for (int i = 0; i < readings.Count; i++)
        {
            int firstMotor = i * motorsPerSensor;
            int lastMotor = Math.Min(firstMotor + motorsPerSensor, Belt.Motors.Count);

            for (int motorIndex = firstMotor; motorIndex < lastMotor; motorIndex++)
                hapticMapper.ApplyReading(Belt, motorIndex, readings[i]);
        }
    }
}
