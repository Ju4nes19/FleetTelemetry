using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FleetTelemetry.Api.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureVehicleCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_VehicleId",
                table: "Vehicles",
                column: "VehicleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GpsCoordinates_VehicleIdFk_Timestamp",
                table: "GpsCoordinates",
                columns: new[] { "VehicleIdFk", "Timestamp" });

            migrationBuilder.AddForeignKey(
                name: "FK_GpsCoordinates_Vehicles_VehicleIdFk",
                table: "GpsCoordinates",
                column: "VehicleIdFk",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GpsCoordinates_Vehicles_VehicleIdFk",
                table: "GpsCoordinates");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_VehicleId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_GpsCoordinates_VehicleIdFk_Timestamp",
                table: "GpsCoordinates");
        }
    }
}
