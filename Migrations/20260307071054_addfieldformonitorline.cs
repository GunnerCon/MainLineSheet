using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainLineSheet.Migrations
{
    /// <inheritdoc />
    public partial class addfieldformonitorline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameMain2",
                table: "MonitorLines",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameMain2",
                table: "MonitorLines");
        }
    }
}
