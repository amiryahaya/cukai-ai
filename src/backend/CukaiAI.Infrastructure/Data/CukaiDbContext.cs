using CukaiAI.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;

namespace CukaiAI.Infrastructure.Data;

public class CukaiDbContext : DbContext
{
    public CukaiDbContext(DbContextOptions<CukaiDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TaxProfile> TaxProfiles => Set<TaxProfile>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<PdpaConsent> PdpaConsents => Set<PdpaConsent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CukaiDbContext).Assembly);
    }
}
