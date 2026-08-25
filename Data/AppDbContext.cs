using Microsoft.EntityFrameworkCore;
using TalentAcquisition.Api.Models;

namespace TalentAcquisition.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Requisition> Requisitions => Set<Requisition>();
    public DbSet<ActivityLogEntry> ActivityLogs => Set<ActivityLogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Requisition>(entity =>
        {
            entity.HasIndex(e => e.RequisitionNumber).IsUnique();
            entity.Property(e => e.Budget).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<ActivityLogEntry>(entity =>
        {
            entity.HasIndex(e => e.RequisitionId);
            entity.HasIndex(e => e.Timestamp);
        });
    }
}
