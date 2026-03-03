namespace ProductoAPI.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Interfaces;
using ProductoAPI.Infrastructure.Data;

/// <summary>
/// Repositorio para Productos
/// Implementa el patrón Repository Pattern
/// Proporciona la abstracción de acceso a datos
/// </summary>
public class ProductoRepository : IProductoRepository
{
    private readonly ProductoDbContext _context;

    public ProductoRepository(ProductoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Producto?> GetByIdAsync(int productoId, CancellationToken cancellationToken = default)
    {
        return await _context.Productos
            .FirstOrDefaultAsync(p => p.ProductId == productoId, cancellationToken);
    }

    public async Task<Producto> CreateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return producto;
    }

    public async Task<Producto> UpdateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return producto;
    }

    public async Task<bool> ExistsAsync(int productoId, CancellationToken cancellationToken = default)
    {
        return await _context.Productos
            .AnyAsync(p => p.ProductId == productoId, cancellationToken);
    }
}
