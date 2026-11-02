using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MVC_Campus_Lost_Found.Migrations
{
    /// <inheritdoc />
    public partial class InitalCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LocationFound = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateFound = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Claimed = table.Column<bool>(type: "bit", nullable: false),
                    ClaimentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "ItemID", "Category", "Claimed", "ClaimentName", "DateFound", "Description", "ItemName", "LocationFound" },
                values: new object[,]
                {
                    { 1, "Bags", false, null, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Black Nike backpack with a laptop inside", "Black Backpack", "Library entrance" },
                    { 2, "Stationery", false, null, new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Scientific calculator, name scratched off", "Casio Calculator", "Lecture Hall B" },
                    { 3, "Electronics", false, null, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Blue case with a cracked screen protector", "Samsung Phone", "Cafeteria" },
                    { 4, "Other", false, null, new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Brown leather card holder", "Student Card Holder", "Bus stop" },
                    { 5, "Clothing", false, null, new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Grey hoodie, size M, left on a bench", "Grey Hoodie", "Sports field" },
                    { 6, "Other", true, "Sipho Dlamini", new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Green steel bottle", "Water Bottle", "Gym" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "PasswordHash", "Username" },
                values: new object[] { 1, "a36aef5a11c4073fbe60314fc9df530a9d5f986533594d1f5190742ff9e0e408", "admin" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
