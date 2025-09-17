using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TumorDetector.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditingApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "info",
                schema: "security",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "specialty",
                schema: "security",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "info",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "specialty",
                schema: "security",
                table: "Users");
        }
    }
}
