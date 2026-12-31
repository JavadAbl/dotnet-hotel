using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DotnetHotel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedGuestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "guest",
                table: "guests",
                columns: new[] { "Id", "Address", "CreatedAtUtc", "DateOfBirth", "Email", "IdentityDocumentNumber", "IdentityDocumentType", "IsActive", "Name", "Nationality", "Notes", "Phone", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "1428 Willow Street, Seattle, WA 98101", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1988, 4, 12), "olivia.bennett@example.com", "US-P-1842057", "Passport", true, "Olivia Bennett", "American", "Prefers a quiet room.", "+1 202 555 0141", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "Calle de Alcalá 84, Madrid 28009", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1979, 9, 3), "mateo.silva@example.com", "ES-P-7294310", "Passport", true, "Mateo Silva", "Spanish", "Returning guest.", "+34 612 555 018", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "18 Elm Grove, London SW19 4HE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1992, 1, 24), "aisha.rahman@example.com", "GB-P-5082614", "Passport", true, "Aisha Rahman", "British", "Late arrival expected.", "+44 20 7946 0284", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "27 Rue des Lilas, Lyon 69003", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1985, 7, 16), "lucas.martin@example.com", "FR-ID-3928175", "National ID", true, "Lucas Martin", "French", "Business stay.", "+33 6 12 34 56 78", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "509 Cedar Avenue, Vancouver, BC V6B 2W2", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1995, 11, 8), "emma.chen@example.com", "CA-P-6419038", "Passport", true, "Emma Chen", "Canadian", "Vegetarian breakfast requested.", "+1 415 555 0176", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000006"), "731 North Clark Street, Chicago, IL 60610", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1972, 3, 29), "noah.williams@example.com", "IL-DL-8204176", "Driver License", true, "Noah Williams", "American", "Wheelchair accessible room requested.", "+1 312 555 0129", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000007"), "12 Vitosha Boulevard, Sofia 1000", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1990, 6, 21), "sofia.petrova@example.com", "BG-P-2746193", "Passport", true, "Sofia Petrova", "Bulgarian", "Travelling with one child.", "+359 2 555 0148", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20000000-0000-0000-0000-000000000008"), "4 Marina Road, Lagos 101241", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateOnly(1968, 12, 5), "daniel.okafor@example.com", "NG-P-9136402", "Passport", false, "Daniel Okafor", "Nigerian", "Corporate account guest.", "+234 1 555 0192", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                schema: "guest",
                table: "guests",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000008"));
        }
    }
}
