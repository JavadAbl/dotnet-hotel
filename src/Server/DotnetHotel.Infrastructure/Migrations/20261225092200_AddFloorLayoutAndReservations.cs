using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetHotel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFloorLayoutAndReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "reservation");

            migrationBuilder.AddColumn<int>(
                name: "GridColumn",
                schema: "room",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "GridRow",
                schema: "room",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "floors",
                schema: "room",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_floors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "reservations",
                schema: "reservation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GuestId = table.Column<Guid>(type: "uuid", nullable: false),
                    CheckInDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CheckOutDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PaymentStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    NightlyRate = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reservations_guests_GuestId",
                        column: x => x.GuestId,
                        principalSchema: "guest",
                        principalTable: "guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reservation_rooms",
                schema: "reservation",
                columns: table => new
                {
                    ReservationId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservation_rooms", x => new { x.ReservationId, x.RoomId });
                    table.ForeignKey(
                        name: "FK_reservation_rooms_reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalSchema: "reservation",
                        principalTable: "reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reservation_rooms_rooms_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "room",
                        principalTable: "rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_floors_Number",
                schema: "room",
                table: "floors",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reservation_rooms_RoomId",
                schema: "reservation",
                table: "reservation_rooms",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_reservations_CheckInDate_CheckOutDate_Status",
                schema: "reservation",
                table: "reservations",
                columns: new[] { "CheckInDate", "CheckOutDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_reservations_GuestId",
                schema: "reservation",
                table: "reservations",
                column: "GuestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "floors",
                schema: "room");

            migrationBuilder.DropTable(
                name: "reservation_rooms",
                schema: "reservation");

            migrationBuilder.DropTable(
                name: "reservations",
                schema: "reservation");

            migrationBuilder.DropColumn(
                name: "GridColumn",
                schema: "room",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "GridRow",
                schema: "room",
                table: "rooms");
        }
    }
}
