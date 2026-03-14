using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainLineSheet.Migrations
{
    /// <inheritdoc />
    public partial class themfieldaccid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "MonitorLines",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "MonitorLines",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "KaraMonitorLines",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "KaraMonitorLines",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "APTs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "APTs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_MonitorLines_AccountId",
                table: "MonitorLines",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_KaraMonitorLines_AccountId",
                table: "KaraMonitorLines",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_APTs_AccountId",
                table: "APTs",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_APTs_Accounts_AccountId",
                table: "APTs",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KaraMonitorLines_Accounts_AccountId",
                table: "KaraMonitorLines",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MonitorLines_Accounts_AccountId",
                table: "MonitorLines",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APTs_Accounts_AccountId",
                table: "APTs");

            migrationBuilder.DropForeignKey(
                name: "FK_KaraMonitorLines_Accounts_AccountId",
                table: "KaraMonitorLines");

            migrationBuilder.DropForeignKey(
                name: "FK_MonitorLines_Accounts_AccountId",
                table: "MonitorLines");

            migrationBuilder.DropIndex(
                name: "IX_MonitorLines_AccountId",
                table: "MonitorLines");

            migrationBuilder.DropIndex(
                name: "IX_KaraMonitorLines_AccountId",
                table: "KaraMonitorLines");

            migrationBuilder.DropIndex(
                name: "IX_APTs_AccountId",
                table: "APTs");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "MonitorLines");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "MonitorLines");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "KaraMonitorLines");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "KaraMonitorLines");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "APTs");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "APTs");
        }
    }
}
