using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace fkub_website.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedArtikel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artikel_Users_users_id",
                table: "Artikel");

            migrationBuilder.AlterColumn<string>(
                name: "users_id",
                table: "Artikel",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.InsertData(
                table: "Artikel",
                columns: new[] { "Id", "category", "date", "description", "edited", "isi_article", "published_by", "picture_url", "public_id", "slug", "title", "users_id" },
                values: new object[,]
                {
                    { 1, 0, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dialog tokoh lintas agama tingkat kelurahan.", false, "FKUB Jakarta Barat menggelar dialog lintas agama yang dihadiri tokoh dari enam agama untuk membahas kerukunan di tingkat kelurahan.", 1, "-", null, "dialog-lintas-agama-jakarta-barat", "Dialog Lintas Agama Jakarta Barat", null },
                    { 2, 0, new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pembagian sembako oleh relawan lintas agama.", false, "Ratusan relawan dari berbagai rumah ibadah membagikan paket sembako kepada warga yang membutuhkan di wilayah Jakarta Barat.", 1, "-", null, "bakti-sosial-bersama-umat-lintas-agama", "Bakti Sosial Bersama Umat Lintas Agama", null },
                    { 3, 0, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rapat tahunan program kerja dan evaluasi.", true, "Rapat koordinasi tahunan membahas program kerja, evaluasi kegiatan, dan penguatan peran FKUB dalam menjaga kerukunan di ibu kota.", 1, "-", null, "rapat-koordinasi-fkub-dki-jakarta", "Rapat Koordinasi FKUB DKI Jakarta", null },
                    { 4, 0, new DateTime(2025, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Doa bersama dan pentas budaya lintas agama.", false, "Peringatan Hari Toleransi diisi dengan doa bersama, pentas seni budaya, dan penandatanganan komitmen menjaga kerukunan antarumat beragama.", 1, "-", null, "peringatan-hari-toleransi-internasional", "Peringatan Hari Toleransi Internasional", null },
                    { 5, 0, new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pelatihan moderasi beragama bagi pemuda.", false, "Pelatihan selama dua hari ini membekali pemuda dengan pemahaman moderasi beragama, komunikasi lintas iman, dan cara menangkal hoaks bernuansa SARA.", 1, "-", null, "pelatihan-moderasi-beragama-untuk-pemuda", "Pelatihan Moderasi Beragama untuk Pemuda", null }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Artikel_Users_users_id",
                table: "Artikel",
                column: "users_id",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artikel_Users_users_id",
                table: "Artikel");

            migrationBuilder.DeleteData(
                table: "Artikel",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Artikel",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Artikel",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Artikel",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Artikel",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "users_id",
                table: "Artikel",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Artikel_Users_users_id",
                table: "Artikel",
                column: "users_id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
