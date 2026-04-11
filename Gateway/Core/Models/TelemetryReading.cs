// The flat C# record representing our sensor data
public record TelemetryReading
{
    public string RocketID { get; init; }
    public long Timestamp { get; init; }
    public double Altitude { get; init; }
    public double Velocity { get; init; }
    public double Acceleration { get; init; }
    public double Pitch { get; init; }
    public double Yaw { get; init; }
    public double Roll { get; init; }
    public double Thrust { get; init; }
    public double EngineTemp { get; init; }
    public double ChamberPressure { get; init; }
    public double FuelLevel { get; init; }
    public double OxidizerLevel { get; init; }
    public double BatteryVoltage { get; init; }


}