using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IstikbalOdaTasarimAsistani.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFurtnitureSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.InsertData(
                table: "Furnitures",
                columns: new[] { "Id", "Category", "ColorHex", "Depth", "Height", "ImageUrl", "Name", "Price", "Width" },
                values: new object[,]
                {
                    { 1101, "Köşe Koltuk Takımı", "#D2B48C", 200m, 85m, "/mobilyalar/kosekoltuktakimi/legato__kosekoltuktakimi_.png", "Legato Köşe Koltuk Takımı", 54000m, 320m },
                    { 1202, "TV Ünitesi", "#3E2723", 45m, 50m, "/mobilyalar/tvunitesi/lavita__tvunitesi_.png", "Lavita TV Ünitesi", 12750m, 210m },
                    { 1303, "Orta Sehpa", "#F5F5DC", 70m, 42m, "/mobilyalar/ortasehpa/borneo_bohem_ortasehpa_.png", "Borneo Bohem Orta Sehpa", 10250m, 110m },
                    { 1404, "Kitaplık", "#D4B996", 50m, 163m, "/mobilyalar/kitaplik/Daisy_Kitaplik_.png", "Daisy Kitaplık", 7500m, 50m },
                    { 1505, "Koltuk Takımı", "#454546", 200m, 82m, "/mobilyalar/koltuktakimi/tetra_koltuktakimi_.png", "Tetra Koltuk Takımı ", 76500m, 310m },
                    { 2101, "Köşe Koltuk Takımı", "#6B8294", 152m, 83m, "/mobilyalar/kosekoltuktakimi/legato_uzanmali_kosekoltuktakimi_.png", "Legato Uzanmalı Köşe Koltuk Takımı", 37000m, 257m },
                    { 2202, "TV Ünitesi", "#F4F3EF", 47m, 66m, "/mobilyalar/tvunitesi/lena_tvunitesi_.png", "Lena TV Ünitesi", 12000m, 180m },
                    { 2303, "Orta Sehpa", "#F5F5DC", 70m, 42m, "/mobilyalar/ortasehpa/briella_ortasehpa_.png", "Briella Orta Sehpa", 13000m, 110m },
                    { 2404, "Kitaplık", "#8F9499", 46m, 163m, "/mobilyalar/kitaplik/lena_kitaplik_.png", "Lena Kitaplık", 12000m, 93m },
                    { 3101, "Köşe Koltuk Takımı", "#E7DFD3", 157m, 76m, "/mobilyalar/kosekoltuktakimi/mitra_kosekoltuktakimi_.png", "Mitra Köşe Koltuk Takımı", 61000m, 290m },
                    { 3202, "TV Ünitesi", "#E3DDD3", 45m, 64m, "/mobilyalar/tvunitesi/shine_tvunitesi_.png", "Shine TV Ünitesi", 21000m, 202m },
                    { 3303, "Orta Sehpa", "#5C4033", 92m, 45m, "/mobilyalar/ortasehpa/talia_ortasehpa_.png", "Talia Orta Sehpa", 8900m, 92m },
                    { 3404, "Kitaplık", "#C2A683", 46m, 172m, "/mobilyalar/kitaplik/molly_kitaplik_.png", "Molly Kitaplık", 18500m, 85m },
                    { 4101, "Köşe Koltuk Takımı", "#2E4057", 130m, 81m, "/mobilyalar/kosekoltuktakimi/elizyas_kosekoltuktakimi_.png", "Elizya S Köşe Koltuk Takımı", 46000m, 250m },
                    { 4202, "TV Ünitesi", "#7D5C43", 46m, 67m, "/mobilyalar/tvunitesi/vista_tvunitesi_.png", "Vista TV Ünitesi", 11500m, 140m },
                    { 4303, "Orta Sehpa", "#4A3B32", 41m, 85m, "/mobilyalar/ortasehpa/vista_ortasehpa_.png", "Vista Orta Sehpa", 4600m, 85m },
                    { 4404, "Kitaplık", "#3E4246", 45m, 167m, "/mobilyalar/kitaplik/vega_kitaplik_.png", "Vega Kitaplık", 12300m, 97m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1101);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1202);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1303);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1404);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 1505);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2101);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2202);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2303);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 2404);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3101);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3202);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3303);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 3404);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4101);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4202);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4303);

            migrationBuilder.DeleteData(
                table: "Furnitures",
                keyColumn: "Id",
                keyValue: 4404);

            migrationBuilder.InsertData(
                table: "Furnitures",
                columns: new[] { "Id", "Category", "ColorHex", "Depth", "Height", "ImageUrl", "Name", "Price", "Width" },
                values: new object[,]
                {
                    { 1, "Köşe Koltuk Takımı", "#D2B48C", 200m, 85m, "/mobilyalar/legato__kosekotuktakimi", "Legato Köşe Koltuk Takımı", 54000m, 320m },
                    { 2, "TV Ünitesi", "#3E2723", 45m, 50m, "/mobilyalar/lavita__tvunitesi", "Lavita TV Ünitesi", 12750m, 210m },
                    { 3, "Orta Sehpa", "#F5F5DC", 70m, 42m, "/mobilyalar/borneo_bohem_ortasehpa.jpeg", "Borneo Bohem Orta Sehpa", 10250m, 110m },
                    { 4, "Koltuk Takımı", "#454546", 200m, 82m, "/mobilyalar/tetra_koltuktakimi.jpeg", "Tetra Koltuk Takımı ", 76500m, 310m },
                    { 5, "Orta Sehpa", "#F5F5DC", 70m, 42m, "/mobilyalar/briella_ortasehpa.jpeg", "Briella Orta Sehpa", 13000m, 110m }
                });
        }
    }
}
