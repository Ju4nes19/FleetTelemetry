namespace FleetTelemetry.Api.Models;

public class Vehicle
{
    public int Id { get; set; }

    public string VehicleId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<GpsCoordinate> Coordinates { get; set; } =
        new List<GpsCoordinate>();
}
