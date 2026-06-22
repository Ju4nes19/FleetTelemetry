using FleetTelemetry.Api.Models;

namespace FleetTelemetry.Api.Services;

public class VehicleStatusService : IVehicleStatusService
{
    private static readonly TimeSpan NoSignalThreshold = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan StoppedThreshold = TimeSpan.FromMinutes(1);
    private readonly TimeProvider _timeProvider;

    public VehicleStatusService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public string CalculateStatus(IEnumerable<GpsCoordinate> coordinates)
    {
        var orderedCoordinates = coordinates
            .OrderByDescending(coordinate => coordinate.Timestamp)
            .ToList();

        if (orderedCoordinates.Count == 0)
        {
            return "Sin señal";
        }

        var latest = orderedCoordinates[0];
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        if (now - AsUtc(latest.Timestamp) > NoSignalThreshold)
        {
            return "Sin señal";
        }

        var oldestCoordinateAtSamePosition = orderedCoordinates
            .TakeWhile(coordinate =>
                coordinate.Lat == latest.Lat && coordinate.Lng == latest.Lng)
            .Last();

        if (latest.Timestamp - oldestCoordinateAtSamePosition.Timestamp > StoppedThreshold)
        {
            return "Detenido";
        }

        return "En movimiento";
    }

    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
