namespace ProductoAPI.Domain.Entities;

/// <summary>
/// Entidad que representa un Producto en el sistema
/// </summary>
public class Producto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public int Status { get; set; } // 0=Inactive, 1=Active
    public int Stock { get; set; }
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
