using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainLineSheet.Migrations
{
    /// <inheritdoc />
    public partial class themfield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APTs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PBACode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PCBCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameMain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SONameSub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SM1NameSub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SM2NameSub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameTcom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FWName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoreDemo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PanelType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalSet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SWName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BomModel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChanelTab = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tuner = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CellAuto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrontColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRM1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRM2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRM3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRM4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramVision = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APTs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KaraMonitorLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramVision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PBACode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PCBCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameMain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRMK1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRMK2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JIG1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JIG2 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KaraMonitorLines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonitorLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramVision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PBACode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PCBCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameMain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRM1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRM2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Digital1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Digital2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JIG1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JIG2 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitorLines", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APTs");

            migrationBuilder.DropTable(
                name: "KaraMonitorLines");

            migrationBuilder.DropTable(
                name: "MonitorLines");
        }
    }
}
