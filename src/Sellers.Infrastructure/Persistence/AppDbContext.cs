using Microsoft.EntityFrameworkCore;
using Sellers.Domain.Entities;

namespace Sellers.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Seller> Sellers => Set<Seller>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ✅ Soft delete: por defecto NO trae los borrados
        modelBuilder.Entity<Seller>()
            .HasQueryFilter(s => !s.IsDeleted);

        // Si tenés configuraciones por Fluent API, se siguen aplicando
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}