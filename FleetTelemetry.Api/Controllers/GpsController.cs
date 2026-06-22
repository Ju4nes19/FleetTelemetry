using FleetTelemetry.Api.Data;
using FleetTelemetry.Api.Dtos;
using FleetTelemetry.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetTelemetry.Api.Controllers;

[ApiController]
[Route("gps")]
public class GpsController : ControllerBase
{
    private readonly TelemetryDbContext _context;

    public GpsController(TelemetryDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveGps(
        [FromBody] GpsRequestDto request,
        CancellationToken cancellationToken)
    {
        var vehicleId = request.VehicleId.Trim();
        var vehicle = await _context.Vehicles
            .SingleOrDefaultAsync(
                vehicle => vehicle.VehicleId == vehicleId,
                cancellationToken);

        if (vehicle is null)
        {
            vehicle = new Vehicle { VehicleId = vehicleId };
            _context.Vehicles.Add(vehicle);
        }

        vehicle.Coordinates.Add(new GpsCoordinate
        {
            Lat = request.Lat,
            Lng = request.Lng,
            Timestamp = request.Timestamp
        });

        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(VehiclesController.GetVehicle),
            "Vehicles",
            new { vehicleId = vehicle.VehicleId },
            new { message = "Coordenada guardada correctamente" });
    }
}
