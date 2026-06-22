using FleetTelemetry.Api.Data;
using FleetTelemetry.Api.Dtos;
using FleetTelemetry.Api.Models;
using FleetTelemetry.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetTelemetry.Api.Controllers;

[ApiController]
[Route("vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly TelemetryDbContext _context;
    private readonly IVehicleStatusService _statusService;

    public VehiclesController(
        TelemetryDbContext context,
        IVehicleStatusService statusService)
    {
        _context = context;
        _statusService = statusService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<VehicleResponseDto>>> GetVehicles(
        CancellationToken cancellationToken)
    {
        var vehicles = await _context.Vehicles
            .AsNoTracking()
            .Include(vehicle => vehicle.Coordinates)
            .ToListAsync(cancellationToken);

        var result = vehicles
            .Where(vehicle => vehicle.Coordinates.Count > 0)
            .Select(ToResponseDto)
            .ToList();

        return Ok(result);
    }

    [HttpGet("{vehicleId}")]
    public async Task<ActionResult<VehicleResponseDto>> GetVehicle(
        string vehicleId,
        CancellationToken cancellationToken)
    {
        var vehicle = await _context.Vehicles
            .AsNoTracking()
            .Include(item => item.Coordinates)
            .SingleOrDefaultAsync(
                item => item.VehicleId == vehicleId,
                cancellationToken);

        if (vehicle is null || vehicle.Coordinates.Count == 0)
        {
            return NotFound();
        }

        return Ok(ToResponseDto(vehicle));
    }

    [HttpDelete("{vehicleId}")]
    public async Task<IActionResult> DeleteVehicle(
        string vehicleId,
        CancellationToken cancellationToken)
    {
        var vehicle = await _context.Vehicles
            .SingleOrDefaultAsync(
                item => item.VehicleId == vehicleId,
                cancellationToken);

        if (vehicle is null)
        {
            return NotFound();
        }

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private VehicleResponseDto ToResponseDto(Vehicle vehicle)
    {
        var lastCoordinate = vehicle.Coordinates
            .OrderByDescending(coordinate => coordinate.Timestamp)
            .First();

        return new VehicleResponseDto
        {
            VehicleId = vehicle.VehicleId,
            Lat = lastCoordinate.Lat,
            Lng = lastCoordinate.Lng,
            LastSeen = AsUtc(lastCoordinate.Timestamp),
            Status = _statusService.CalculateStatus(vehicle.Coordinates)
        };
    }

    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
