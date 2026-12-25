using Microsoft.EntityFrameworkCore;
using ThiCongNgheThongTin.Models;

namespace ThiCongNgheThongTin.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExamResult>()
            .HasIndex(x => x.StudentCode)
            .IsUnique();

        modelBuilder.Entity<ExamResult>().Property(x => x.Score).HasPrecision(4, 2);
    }
}
