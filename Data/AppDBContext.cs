using System.Collections.Generic;
using System.Security.Principal;
using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<MonitorLine> MonitorLines { get; set; }
        public DbSet<KaraMonitorLine> KaraMonitorLines { get; set; }
        public DbSet<APT> APTs { get; set; }
        public DbSet<HistoryStatus> HistoryStatuses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Thiết lập quan hệ 1-n: Account có nhiều MonitorLine

            modelBuilder.Entity<MonitorLine>()
                .HasOne(m => m.Account)
                .WithMany()
                .HasForeignKey(m => m.AccountId);

            modelBuilder.Entity<KaraMonitorLine>()
                .HasOne(m => m.Account)
                .WithMany()
                .HasForeignKey(m => m.AccountId);

            modelBuilder.Entity<APT>()
                .HasOne(m => m.Account)
                .WithMany()
                .HasForeignKey(m => m.AccountId);

            modelBuilder.Entity<HistoryStatus>()
                .HasOne(h => h.Account)
                .WithMany()
                .HasForeignKey(h => h.AccountId)
                .OnDelete(DeleteBehavior.Restrict); // hoặc NoAction

            modelBuilder.Entity<HistoryStatus>()
                .HasOne(h => h.MonitorLine)
                .WithMany()
                .HasForeignKey(h => h.MonitorLineId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoryStatus>()
                .HasOne(h => h.KaraMonitorLine)
                .WithMany()
                .HasForeignKey(h => h.KaraMonitorLineId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoryStatus>()
                .HasOne(h => h.APT)
                .WithMany()
                .HasForeignKey(h => h.APTId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
