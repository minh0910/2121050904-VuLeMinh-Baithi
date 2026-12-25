using Microsoft.EntityFrameworkCore;
using ThiCongNgheThongTin.Models;

namespace ThiCongNgheThongTin.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExamResult>()
            .HasIndex(x => x.StudentCode)
            .IsUnique();

        modelBuilder.Entity<ExamResult>().Property(x => x.Score).HasPrecision(4, 2);
        modelBuilder.Entity<UserAccount>().HasIndex(x => x.Username).IsUnique();
    }
}
