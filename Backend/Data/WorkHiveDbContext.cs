using Microsoft.EntityFrameworkCore;
using WorkHive2.Api.Models;

namespace WorkHive2.Api.Data;

public class WorkHiveDbContext : DbContext
{
  public WorkHiveDbContext(DbContextOptions<WorkHiveDbContext> options)
      : base(options)
  {
  }

  public DbSet<Users> Users => Set<Users>();
  public DbSet<Admin> Admins => Set<Admin>();
  public DbSet<Jobs> Jobs => Set<Jobs>();
  public DbSet<Companies> Companies => Set<Companies>();
  public DbSet<Sources> Sources => Set<Sources>();
  public DbSet<Bookmarks> Bookmarks => Set<Bookmarks>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Users>()
        .HasMany(u => u.Bookmarks)
        .WithOne(b => b.User)
        .HasForeignKey(b => b.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Jobs>()
        .HasMany(j => j.Bookmarks)
        .WithOne(b => b.Job)
        .HasForeignKey(b => b.JobId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Jobs>()
        .HasOne(j => j.Company)
        .WithMany(c => c.Jobs)
        .HasForeignKey(j => j.CompanyId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Jobs>()
        .HasOne(j => j.Source)
        .WithMany(s => s.Jobs)
        .HasForeignKey(j => j.SourceId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Admin>()
        .Property(a => a.Username)
        .HasMaxLength(191);

    modelBuilder.Entity<Admin>()
        .HasOne(a => a.User)
        .WithMany()
        .HasForeignKey(a => a.UserID)
        .OnDelete(DeleteBehavior.SetNull);
  }
}
