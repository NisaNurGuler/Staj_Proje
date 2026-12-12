using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IstikbalOdaTasarimAsistani.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFurnitureList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/mobilyalar/legato__kosekotuktakimi");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/mobilyalar/lavita__tvunitesi");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/mobilyalar/borneo_bohem_ortasehpa.jpeg");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/mobilyalar/tetra_koltuktakimi.jpeg");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/mobilyalar/briella_ortasehpa.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/mobilyalar/legato_kosekotuktakimi");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/mobilyalar/briella_orta_sehpa");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/mobilyalar/borneo_bohem_orta_sehpa.jpeg");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/mobilyalar/tetra_koltuk_takimi.jpeg");

            migrationBuilder.UpdateData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/mobilyalar/briella_orta_sehpa.jpeg");
        }
    }
}
