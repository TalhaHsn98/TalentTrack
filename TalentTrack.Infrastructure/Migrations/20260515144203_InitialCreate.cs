using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalentTrack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    IsPlaced = table.Column<bool>(type: "bit", nullable: false),
                    PlacementCompany = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Package = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PlacementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoginTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    DeviceInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendances_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MentorAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MentorId = table.Column<int>(type: "int", nullable: false),
                    TraineeId = table.Column<int>(type: "int", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MentorAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MentorAssignments_Users_MentorId",
                        column: x => x.MentorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MentorAssignments_Users_TraineeId",
                        column: x => x.TraineeId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Training" },
                    { 2, "Transition" },
                    { 3, "Marketing" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "CEO" },
                    { 2, "Admin" },
                    { 3, "Mentor" },
                    { 4, "Trainee" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "Email", "FullName", "IsActive", "IsPlaced", "Package", "PasswordHash", "PlacementCompany", "PlacementDate", "RoleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "jibin@inrika.com", "Jibin", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 3 },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "anudeep@inrika.com", "Anudeep", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 3 },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "vash@inrika.com", "Vash", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 3 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "gurjeet@inrika.com", "Gurjeet", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 3 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "aarav@inrika.com", "Aarav", true, true, 65000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "vihaan@inrika.com", "Vihaan", true, true, 66000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "aditya@inrika.com", "Aditya", true, true, 67000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "arjun@inrika.com", "Arjun", true, true, 68000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "krish@inrika.com", "Krish", true, true, 69000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "sai@inrika.com", "Sai", true, true, 70000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "rohan@inrika.com", "Rohan", true, true, 71000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "rahul@inrika.com", "Rahul", true, true, 72000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 13, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "ayaan@inrika.com", "Ayaan", true, true, 73000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 14, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "karan@inrika.com", "Karan", true, true, 74000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "dev@inrika.com", "Dev", true, true, 75000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 16, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "yash@inrika.com", "Yash", true, true, 76000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 17, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "harsh@inrika.com", "Harsh", true, true, 77000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 18, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "nikhil@inrika.com", "Nikhil", true, true, 78000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 19, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "aryan@inrika.com", "Aryan", true, true, 79000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "ishaan@inrika.com", "Ishaan", true, true, 80000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 21, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "manav@inrika.com", "Manav", true, true, 81000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 22, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "varun@inrika.com", "Varun", true, true, 82000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 23, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "akash@inrika.com", "Akash", true, true, 83000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 24, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "neel@inrika.com", "Neel", true, true, 84000m, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", "TechNova Solutions", new DateTime(2025, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 25, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "ritik@inrika.com", "Ritik", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 26, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "suraj@inrika.com", "Suraj", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 27, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "aman@inrika.com", "Aman", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 28, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "rajat@inrika.com", "Rajat", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 29, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "abhinav@inrika.com", "Abhinav", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 30, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "siddharth@inrika.com", "Siddharth", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 31, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "tanish@inrika.com", "Tanish", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 32, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "pranav@inrika.com", "Pranav", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 33, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "kabir@inrika.com", "Kabir", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 34, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "dhruv@inrika.com", "Dhruv", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 35, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "mohit@inrika.com", "Mohit", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 36, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "tarun@inrika.com", "Tarun", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 37, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "rishi@inrika.com", "Rishi", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 38, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "samarth@inrika.com", "Samarth", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 39, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "piyush@inrika.com", "Piyush", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 40, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "rakesh@inrika.com", "Rakesh", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 41, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "ankit@inrika.com", "Ankit", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 42, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "naveen@inrika.com", "Naveen", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 43, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "deepak@inrika.com", "Deepak", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 },
                    { 44, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "kishore@inrika.com", "Kishore", true, false, null, "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K", null, null, 4 }
                });

            migrationBuilder.InsertData(
                table: "MentorAssignments",
                columns: new[] { "Id", "AssignedDate", "MentorId", "TraineeId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5 },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6 },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 7 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 8 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 9 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 10 },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 11 },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 12 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 13 },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 14 },
                    { 11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 15 },
                    { 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 16 },
                    { 13, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 17 },
                    { 14, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 18 },
                    { 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 19 },
                    { 16, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 20 },
                    { 17, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 21 },
                    { 18, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 22 },
                    { 19, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 23 },
                    { 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 24 },
                    { 21, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 25 },
                    { 22, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 26 },
                    { 23, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 27 },
                    { 24, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 28 },
                    { 25, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 29 },
                    { 26, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 30 },
                    { 27, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 31 },
                    { 28, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 32 },
                    { 29, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 33 },
                    { 30, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 34 },
                    { 31, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 35 },
                    { 32, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 36 },
                    { 33, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 37 },
                    { 34, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 38 },
                    { 35, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 39 },
                    { 36, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 40 },
                    { 37, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 41 },
                    { 38, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 42 },
                    { 39, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 43 },
                    { 40, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 44 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_UserId",
                table: "Attendances",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MentorAssignments_MentorId",
                table: "MentorAssignments",
                column: "MentorId");

            migrationBuilder.CreateIndex(
                name: "IX_MentorAssignments_TraineeId",
                table: "MentorAssignments",
                column: "TraineeId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId",
                table: "Users",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "MentorAssignments");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
