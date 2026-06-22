using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FleetTelemetry.Api.Data;

public class TelemetryDbContextFactory
    : IDesignTimeDbContextFactory<TelemetryDbContext>
{
    public TelemetryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<TelemetryDbContext>();

        optionsBuilder.UseSqlite(
            "Data Source=fleettelemetry.db");

        return new TelemetryDbContext(
            optionsBuilder.Options);
    }
}