namespace ProductoAPI.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using ProductoAPI.Domain.Entities;

/// <summary>
/// DbContext para la aplicación
/// Gestiona la persistencia de datos
/// </summary>
public class ProductoDbContext : DbContext
{
    public ProductoDbContext(DbContextOptions<ProductoDbContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad Producto
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(e => e.Price)
                .HasPrecision(18, 2);

            entity.Property(e => e.Status)
                .IsRequired();

            entity.Property(e => e.Stock)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();
        });
    }
}
