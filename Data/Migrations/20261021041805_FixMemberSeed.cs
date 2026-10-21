using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fkub_website.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixMemberSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Departement", "Email", "FirstName", "HireDate", "LastName", "Salary", "Status" },
                values: new object[] { 1, "Staff", "nopal@gmail.com", "Naufal", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Baihaqi", 5000000m, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
