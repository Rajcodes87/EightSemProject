using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pawchums.Migrations.ApplicationDb
{
    /// <inheritdoc />
    public partial class newpropss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
               name: "Status",
               table: "Requestrescue",
               type: "nvarchar(max)",
               nullable: false,
               defaultValue: "Not Initiated",
               oldClrType: typeof(string),
               oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Requestrescue",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "Not Initiated");
        }
    }
}
