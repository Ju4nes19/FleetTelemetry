namespace FleetTelemetry.Api.Models;

public class GpsCoordinate
{
    public int Id { get; set; }

    public int VehicleIdFk { get; set; }

    public double Lat { get; set; }

    public double Lng { get; set; }

    public DateTime Timestamp { get; set; }

    public Vehicle Vehicle { get; set; } = null!;
}
