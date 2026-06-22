using System.ComponentModel.DataAnnotations;

namespace FleetTelemetry.Api.Dtos;

public class GpsRequestDto
{
    [Required(ErrorMessage = "VehicleId es obligatorio")]
    public string VehicleId { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90")]
    public double Lat { get; set; }

    [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180")]
    public double Lng { get; set; }

    public DateTime Timestamp { get; set; }
}
