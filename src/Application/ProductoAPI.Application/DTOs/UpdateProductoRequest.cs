namespace ProductoAPI.Application.DTOs;

/// <summary>
/// DTO para la request de actualizar un producto
/// </summary>
public class UpdateProductoRequest
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public int Status { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
}
