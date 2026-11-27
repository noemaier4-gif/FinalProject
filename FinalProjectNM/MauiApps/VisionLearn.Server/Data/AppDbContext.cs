using Microsoft.EntityFrameworkCore;
using VisionLearn.Server.Models;

namespace VisionLearn.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Scan> Scans => Set<Scan>();
    public DbSet<ScanPrediction> ScanPredictions => Set<ScanPrediction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).HasMaxLength(20).IsRequired();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.PasswordSalt).IsRequired();
        });

        modelBuilder.Entity<Scan>(entity =>
        {
            entity.Property(s => s.ImageFileName).HasMaxLength(100).IsRequired();
            entity.Property(s => s.TopLabel).HasMaxLength(100).IsRequired();
            entity.Property(s => s.CorrectedLabel).HasMaxLength(100);
            entity.HasIndex(s => new { s.UserId, s.CreatedAt });

            entity.HasOne(s => s.User)
                  .WithMany(u => u.Scans)
                  .HasForeignKey(s => s.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ScanPrediction>(entity =>
        {
            entity.Property(p => p.Label).HasMaxLength(100).IsRequired();

            entity.HasOne(p => p.Scan)
                  .WithMany(s => s.Predictions)
                  .HasForeignKey(p => p.ScanId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
