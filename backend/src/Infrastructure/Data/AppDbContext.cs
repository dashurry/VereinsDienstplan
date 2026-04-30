using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Period> Periods => Set<Period>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Assignment> Assignments => Set<Assignment>();

    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries()
                     .Where(e => e.State == EntityState.Added))
        {
            var createdProp = entry.Properties
                .FirstOrDefault(p => p.Metadata.Name == nameof(Member.CreatedAtUtc));

            if (createdProp != null && createdProp.CurrentValue is DateTime dt && dt == default)
            {
                createdProp.CurrentValue = now;
            }

            var assignedProp = entry.Properties
                .FirstOrDefault(p => p.Metadata.Name == nameof(Assignment.AssignedAtUtc));

            if (assignedProp != null && assignedProp.CurrentValue is DateTime at && at == default)
            {
                assignedProp.CurrentValue = now;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(e =>
        {
            e.HasIndex(m => m.Email).IsUnique();
            e.Property(m => m.Email).HasMaxLength(256);
            e.Property(m => m.FirstName).HasMaxLength(100);
            e.Property(m => m.LastName).HasMaxLength(100);
            e.Property(m => m.PasswordHash).HasMaxLength(256);
            e.Property(m => m.RefreshTokenHash).HasMaxLength(256);
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.HasIndex(r => r.Name).IsUnique();
            e.Property(r => r.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Period>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Shift>(e =>
        {
            e.HasOne(s => s.Period)
                .WithMany(p => p.Shifts)
                .HasForeignKey(s => s.PeriodId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(s => s.Role)
                .WithMany(r => r.Shifts)
                .HasForeignKey(s => s.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Assignment>(e =>
        {
            e.HasIndex(a => new { a.ShiftId, a.MemberId }).IsUnique();

            e.HasOne(a => a.Shift)
                .WithMany(s => s.Assignments)
                .HasForeignKey(a => a.ShiftId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(a => a.Member)
                .WithMany(m => m.Assignments)
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
