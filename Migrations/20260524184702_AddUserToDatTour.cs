using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QUANLYDULICH.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToDatTour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "DatTour",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DatTour_UserId",
                table: "DatTour",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DatTour_AspNetUsers_UserId",
                table: "DatTour",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatTour_AspNetUsers_UserId",
                table: "DatTour");

            migrationBuilder.DropIndex(
                name: "IX_DatTour_UserId",
                table: "DatTour");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "DatTour");
        }
    }
}
