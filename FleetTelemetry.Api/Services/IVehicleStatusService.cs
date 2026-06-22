using FleetTelemetry.Api.Models;

namespace FleetTelemetry.Api.Services;

public interface IVehicleStatusService
{
    string CalculateStatus(IEnumerable<GpsCoordinate> coordinates);
}
