using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainLineSheet.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HistoryStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MonitorLineId = table.Column<int>(type: "int", nullable: false),
                    KaraMonitorLineId = table.Column<int>(type: "int", nullable: false),
                    APTId = table.Column<int>(type: "int", nullable: false),
                    ChangeAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoryStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoryStatuses_APTs_APTId",
                        column: x => x.APTId,
                        principalTable: "APTs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistoryStatuses_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistoryStatuses_KaraMonitorLines_KaraMonitorLineId",
                        column: x => x.KaraMonitorLineId,
                        principalTable: "KaraMonitorLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistoryStatuses_MonitorLines_MonitorLineId",
                        column: x => x.MonitorLineId,
                        principalTable: "MonitorLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistoryStatuses_AccountId",
                table: "HistoryStatuses",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoryStatuses_APTId",
                table: "HistoryStatuses",
                column: "APTId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoryStatuses_KaraMonitorLineId",
                table: "HistoryStatuses",
                column: "KaraMonitorLineId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoryStatuses_MonitorLineId",
                table: "HistoryStatuses",
                column: "MonitorLineId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoryStatuses");
        }
    }
}
