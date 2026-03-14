using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainLineSheet.Migrations
{
    /// <inheritdoc />
    public partial class changefield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DRM1",
                table: "APTs");

            migrationBuilder.DropColumn(
                name: "DRM2",
                table: "APTs");

            migrationBuilder.DropColumn(
                name: "DRM3",
                table: "APTs");

            migrationBuilder.RenameColumn(
                name: "DRM4",
                table: "APTs",
                newName: "Spec");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Spec",
                table: "APTs",
                newName: "DRM4");

            migrationBuilder.AddColumn<string>(
                name: "DRM1",
                table: "APTs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DRM2",
                table: "APTs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DRM3",
                table: "APTs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
