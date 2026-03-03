namespace ProductoAPI.Domain.Interfaces;

/// <summary>
/// Interfaz para obtener descuentos desde un servicio externo
/// </summary>
public interface IDiscountService
{
    Task<int> GetDiscountByProductIdAsync(int productoId, CancellationToken cancellationToken = default);
}
