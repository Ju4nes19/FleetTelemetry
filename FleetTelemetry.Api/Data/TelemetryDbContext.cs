using FleetTelemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetTelemetry.Api.Data;

public class TelemetryDbContext : DbContext
{
    public TelemetryDbContext(
        DbContextOptions<TelemetryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    public DbSet<GpsCoordinate> GpsCoordinates => Set<GpsCoordinate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(vehicle => vehicle.VehicleId)
                .IsUnique();

            entity.Property(vehicle => vehicle.VehicleId)
                .IsRequired();

            entity.HasMany(vehicle => vehicle.Coordinates)
                .WithOne(coordinate => coordinate.Vehicle)
                .HasForeignKey(coordinate => coordinate.VehicleIdFk)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GpsCoordinate>()
            .HasIndex(coordinate => new
            {
                coordinate.VehicleIdFk,
                coordinate.Timestamp
            });
    }
}
