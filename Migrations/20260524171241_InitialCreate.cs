using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QUANLYDULICH.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
    name: "Ngay",
    table: "TourSchedules",
    type: "int",
    nullable: false,
    defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TieuDe",
                table: "TourSchedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NoiDung",
                table: "TourSchedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
    name: "Ngay",
    table: "TourSchedules");

            migrationBuilder.DropColumn(
                name: "TieuDe",
                table: "TourSchedules");

            migrationBuilder.DropColumn(
                name: "NoiDung",
                table: "TourSchedules");
        }
    }
}
