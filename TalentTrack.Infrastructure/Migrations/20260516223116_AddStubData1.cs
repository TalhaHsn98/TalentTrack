using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalentTrack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStubData1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Description", "IsActive", "Name", "TechStack" },
                values: new object[,]
                {
                    { 1, "Enterprise LC processing platform", true, "Trade Finance Portal", ".NET 8, React, SQL Server" },
                    { 2, "Executive analytics AI platform", true, "AI Copilot Dashboard", "React, OpenAI, ASP.NET Core" },
                    { 3, "Healthcare workflow automation", true, "Healthcare Claims API", "C#, Azure, REST APIs" }
                });

            migrationBuilder.InsertData(
                table: "TraineeProjects",
                columns: new[] { "Id", "AssignedDate", "ProjectId", "TraineeId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5 },
                    { 2, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5 },
                    { 3, new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TraineeProjects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TraineeProjects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TraineeProjects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
