namespace ProductoAPI.Application.DTOs;

/// <summary>
/// DTO para la response de un producto
/// Contiene información del producto con descuento y estado
/// </summary>
public class ProductoResponse
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public string StatusName { get; set; } = null!;
    public int Stock { get; set; }
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Discount { get; set; }
    public decimal FinalPrice { get; set; }
}
