namespace FleetTelemetry.Api.Dtos;

public class VehicleResponseDto
{
    public string VehicleId { get; set; } = string.Empty;

    public double Lat { get; set; }

    public double Lng { get; set; }

    public DateTime LastSeen { get; set; }

    public string Status { get; set; } = string.Empty;
}