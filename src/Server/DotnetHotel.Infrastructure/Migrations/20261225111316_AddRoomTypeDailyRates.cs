using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetHotel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomTypeDailyRates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DailyRate",
                schema: "room",
                table: "room_types",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DailyRate",
                schema: "reservation",
                table: "reservation_rooms",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DailyRate",
                schema: "room",
                table: "room_types");

            migrationBuilder.DropColumn(
                name: "DailyRate",
                schema: "reservation",
                table: "reservation_rooms");
        }
    }
}
