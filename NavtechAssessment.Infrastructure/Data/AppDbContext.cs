using Microsoft.EntityFrameworkCore;
using NavtechAssessment.Domain.Entities;

namespace NavtechAssessment.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<EntityFieldConfiguration> EntityFieldConfigurations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EntityFieldConfiguration>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.EntityName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(e => e.FieldName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(e => e.FieldSource)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasIndex(e => new { e.EntityName, e.FieldName })
                  .IsUnique();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql("GETUTCDATE()");
        });
    }
}