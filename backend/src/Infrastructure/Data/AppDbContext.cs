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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(e =>
        {
            e.HasIndex(m => m.Email).IsUnique();
            e.Property(m => m.Email).HasMaxLength(256);
            e.Property(m => m.FirstName).HasMaxLength(100);
            e.Property(m => m.LastName).HasMaxLength(100);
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
