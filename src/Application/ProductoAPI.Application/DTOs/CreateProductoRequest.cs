namespace ProductoAPI.Application.DTOs;

/// <summary>
/// DTO para la request de crear un producto
/// </summary>
public class CreateProductoRequest
{
    public string Name { get; set; } = null!;
    public int Status { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
}
