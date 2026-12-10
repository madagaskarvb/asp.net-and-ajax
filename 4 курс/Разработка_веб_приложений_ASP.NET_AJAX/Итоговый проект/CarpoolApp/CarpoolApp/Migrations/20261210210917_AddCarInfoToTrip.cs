using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarpoolApp.Migrations
{
    /// <inheritdoc />
    public partial class AddCarInfoToTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CarInfo",
                table: "Trips",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarInfo",
                table: "Trips");
        }
    }
}
