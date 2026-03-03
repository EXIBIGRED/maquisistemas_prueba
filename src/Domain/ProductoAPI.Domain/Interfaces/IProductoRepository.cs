namespace ProductoAPI.Domain.Interfaces;

using ProductoAPI.Domain.Entities;

/// <summary>
/// Interfaz para el repositorio de Productos
/// Implementa el patrón Repository Pattern
/// </summary>
public interface IProductoRepository
{
    Task<Producto?> GetByIdAsync(int productoId, CancellationToken cancellationToken = default);
    Task<Producto> CreateAsync(Producto producto, CancellationToken cancellationToken = default);
    Task<Producto> UpdateAsync(Producto producto, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int productoId, CancellationToken cancellationToken = default);
}
