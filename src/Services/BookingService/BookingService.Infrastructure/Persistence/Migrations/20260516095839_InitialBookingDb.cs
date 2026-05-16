using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialBookingDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequests_DateNeeded",
                table: "VehicleRequests",
                column: "DateNeeded");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequests_Status",
                table: "VehicleRequests",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VehicleRequests_DateNeeded",
                table: "VehicleRequests");

            migrationBuilder.DropIndex(
                name: "IX_VehicleRequests_Status",
                table: "VehicleRequests");
        }
    }
}
