using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IstikbalOdaTasarimAsistani.Migrations
{
    /// <inheritdoc />
    public partial class InitialCleanSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Furnitures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Category = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Price = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Width = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Height = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Depth = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    ColorHex = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ImageUrl = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Furnitures", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoomImageUrl = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DetectedColorHex = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BudgetList = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    AnalysisDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Furnitures",
                columns: new[] { "Id", "Category", "ColorHex", "Depth", "Height", "ImageUrl", "Name", "Price", "Width" },
                values: new object[,]
                {
                    { 1, "Köşe Koltuk Takımı", "#D2B48C", 200m, 85m, "/mobilyalar/legato_kosekotuktakimi", "Legato Köşe Koltuk Takımı", 54000m, 320m },
                    { 2, "TV Ünitesi", "#3E2723", 45m, 50m, "/mobilyalar/briella_orta_sehpa", "Lavita TV Ünitesi", 12750m, 210m },
                    { 3, "Orta Sehpa", "#F5F5DC", 70m, 42m, "/mobilyalar/borneo_bohem_orta_sehpa.jpeg", "Borneo Bohem Orta Sehpa", 10250m, 110m },
                    { 4, "Koltuk Takımı", "#454546", 200m, 82m, "/mobilyalar/tetra_koltuk_takimi.jpeg", "Tetra Koltuk Takımı ", 76500m, 310m },
                    { 5, "Orta Sehpa", "#F5F5DC", 70m, 42m, "/mobilyalar/briella_orta_sehpa.jpeg", "Briella Orta Sehpa", 13000m, 110m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Furnitures");

            migrationBuilder.DropTable(
                name: "Offers");
        }
    }
}
