using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pawchums.Migrations.ApplicationDb
{
    /// <inheritdoc />
    public partial class QrScanner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QrScanner",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QrScanner",
                table: "AspNetUsers");
        }
    }
}
