using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetHotel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHousekeepingTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "housekeeping");

            migrationBuilder.CreateTable(
                name: "tasks",
                schema: "housekeeping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReservationId = table.Column<Guid>(type: "uuid", nullable: true),
                    AssignedEmployeeId = table.Column<Guid>(type: "uuid", nullable: true),
                    AssignedByRoundRobin = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsUrgent = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tasks_employees_AssignedEmployeeId",
                        column: x => x.AssignedEmployeeId,
                        principalSchema: "employee",
                        principalTable: "employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tasks_reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalSchema: "reservation",
                        principalTable: "reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tasks_rooms_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "room",
                        principalTable: "rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "web_push_subscriptions",
                schema: "housekeeping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Endpoint = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    P256dh = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    Auth = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_web_push_subscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_web_push_subscriptions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tasks_AssignedEmployeeId_Status_IsUrgent",
                schema: "housekeeping",
                table: "tasks",
                columns: new[] { "AssignedEmployeeId", "Status", "IsUrgent" });

            migrationBuilder.CreateIndex(
                name: "IX_tasks_ReservationId_RoomId",
                schema: "housekeeping",
                table: "tasks",
                columns: new[] { "ReservationId", "RoomId" },
                unique: true,
                filter: "\"ReservationId\" IS NOT NULL AND \"RoomId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tasks_RoomId",
                schema: "housekeeping",
                table: "tasks",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_web_push_subscriptions_Endpoint",
                schema: "housekeeping",
                table: "web_push_subscriptions",
                column: "Endpoint",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_web_push_subscriptions_UserId",
                schema: "housekeeping",
                table: "web_push_subscriptions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tasks",
                schema: "housekeeping");

            migrationBuilder.DropTable(
                name: "web_push_subscriptions",
                schema: "housekeeping");
        }
    }
}
