using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;

public class MySqlDbContext2 : DbContext
{
    public MySqlDbContext2(DbContextOptions<MySqlDbContext2> options) : base(options) { }

    public DbSet<Inspection> Inspections { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Inspection>()
            .ToTable("inspections")
            .HasKey(e => e.id);

        base.OnModelCreating(modelBuilder);
    }
}
