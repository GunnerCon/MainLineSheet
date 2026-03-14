using System.Collections.Generic;
using System.Security.Principal;
using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Data
{
    public class MySqlDbContext : DbContext
    {
        public MySqlDbContext(DbContextOptions<MySqlDbContext> options) : base(options) { }

        public DbSet<InspectionOrderInfo> InspectionOrderInfos { get; set; }
        public DbSet<InspectionTeresa> InspectionTeresas { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { // Khai báo khóa chính gồm BAR_CODE và INSP_DATE
           modelBuilder.Entity<InspectionOrderInfo>()
                .ToTable("v5_inspectionlog_orderinfo")
                .HasKey(e => new { e.BAR_CODE, e.INSP_DATE });

            // Bảng inspection_teresa_v3
            modelBuilder.Entity<InspectionTeresa>()
                .ToTable("inspection_teresa_v3")
                .HasKey(e => e.barcode);

            base.OnModelCreating(modelBuilder);
        }
    }
}
