// Data/AgmeDbContext.cs
using Microsoft.EntityFrameworkCore;
using Agme.Domain.Models;

namespace Agme.Infrastructure.Data;

public class AgmeDbContext : DbContext
{
    public AgmeDbContext(DbContextOptions<AgmeDbContext> options) : base(options) { }

    public DbSet<UrgencyLevel> UrgencyLevels => Set<UrgencyLevel>();
    public DbSet<Recurrency> Recurrencies => Set<Recurrency>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<RecurringPayment> RecurringPayments => Set<RecurringPayment>();
    public DbSet<ScheduledPayment> ScheduledPayments => Set<ScheduledPayment>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Provider>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Providers)
            .HasForeignKey(p => p.FkCategory)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecurringPayment>(e =>
        {
            e.HasOne(r => r.UrgencyLevel)
                .WithMany(u => u.RecurringPayments)
                .HasForeignKey(r => r.UrgencyLevelId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Recurrency)
                .WithMany(rc => rc.RecurringPayments)
                .HasForeignKey(r => r.FkRecurrency)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Provider)
                .WithMany(p => p.RecurringPayments)
                .HasForeignKey(r => r.FkProvider)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Category)
                .WithMany(c => c.RecurringPayments)
                .HasForeignKey(r => r.FkCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ScheduledPayment>(e =>
        {
            e.HasOne(s => s.Provider)
                .WithMany(p => p.ScheduledPayments)
                .HasForeignKey(s => s.FkProvider)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(s => s.Category)
                .WithMany(c => c.ScheduledPayments)
                .HasForeignKey(s => s.FkCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasOne(p => p.RecurringPayment)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => p.FkRecurringPayment)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.ScheduledPayment)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.FkScheduledPayment)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Provider)
                .WithMany(pr => pr.Payments)
                .HasForeignKey(p => p.FkProvider)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Category)
                .WithMany(c => c.Payments)
                .HasForeignKey(p => p.FkCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}