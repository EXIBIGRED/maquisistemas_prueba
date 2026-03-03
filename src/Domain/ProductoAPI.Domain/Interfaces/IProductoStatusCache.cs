namespace ProductoAPI.Domain.Interfaces;

/// <summary>
/// Interfaz para obtener información del estado (caché)
/// </summary>
public interface IProductoStatusCache
{
    Task<Dictionary<int, string>> GetStatusDictionaryAsync(CancellationToken cancellationToken = default);
    string GetStatusName(int status, Dictionary<int, string> dictionary);
}
