namespace ProductoAPI.Infrastructure.Services;

using System.Text.Json;
using ProductoAPI.Domain.Interfaces;

/// <summary>
/// Servicio para obtener descuentos desde un servicio externo (MockAPI)
/// </summary>
public class DiscountService : IDiscountService
{
    private readonly HttpClient _httpClient;
    private const string ExternalServiceUrl = "https://mockapi.io/api/v1/products";

    public DiscountService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<int> GetDiscountByProductIdAsync(int productoId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Simulación: Usar un valor entre 0-20% basado en el ID del producto
            // En producción, esto llamaría a un servicio externo real
            var discount = (productoId % 20); // Valor entre 0-19
            return await Task.FromResult(discount);
        }
        catch
        {
            // Si algo falla, retornar 0% de descuento
            return 0;
        }
    }
}
