using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Curriculum_Vitae.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PassWork",
                table: "TBUser");

            migrationBuilder.RenameColumn(
                name: "UserRole",
                table: "TBUser",
                newName: "PassWord");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PassWord",
                table: "TBUser",
                newName: "UserRole");

            migrationBuilder.AddColumn<string>(
                name: "PassWork",
                table: "TBUser",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
