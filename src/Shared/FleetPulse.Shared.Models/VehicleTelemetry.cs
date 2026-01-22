namespace FleetPulse.Shared.Models;

public class VehicleTelemetry
{
    public string VehicleId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Speed { get; set; }
    public double Heading { get; set; }
    public double Odometer { get; set; }
    public double FuelLevel { get; set; }
    public double EngineTemperature { get; set; }
    public string Status { get; set; } = "Active";
}
