namespace ProductoAPI.Application.Handlers;

using MediatR;
using ProductoAPI.Application.Queries;
using ProductoAPI.Application.DTOs;
using ProductoAPI.Domain.Interfaces;

/// <summary>
/// Handler para la query GetProductoById
/// </summary>
public class GetProductoByIdQueryHandler : IRequestHandler<GetProductoByIdQuery, ProductoResponse>
{
    private readonly IProductoRepository _repository;
    private readonly IDiscountService _discountService;
    private readonly IProductoStatusCache _statusCache;

    public GetProductoByIdQueryHandler(
        IProductoRepository repository,
        IDiscountService discountService,
        IProductoStatusCache statusCache)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _discountService = discountService ?? throw new ArgumentNullException(nameof(discountService));
        _statusCache = statusCache ?? throw new ArgumentNullException(nameof(statusCache));
    }

    public async Task<ProductoResponse> Handle(GetProductoByIdQuery request, CancellationToken cancellationToken)
    {
        // Obtener el producto
        var producto = await _repository.GetByIdAsync(request.ProductoId, cancellationToken);
        if (producto == null)
        {
            throw new KeyNotFoundException($"Producto con ID {request.ProductoId} no encontrado");
        }

        // Obtener descuento
        var discount = await _discountService.GetDiscountByProductIdAsync(producto.ProductId, cancellationToken);

        // Obtener diccionario de estados
        var statusDictionary = await _statusCache.GetStatusDictionaryAsync(cancellationToken);
        var statusName = _statusCache.GetStatusName(producto.Status, statusDictionary);

        // Calcular precio final
        var finalPrice = producto.Price * (100 - discount) / 100;

        return new ProductoResponse
        {
            ProductId = producto.ProductId,
            Name = producto.Name,
            StatusName = statusName,
            Stock = producto.Stock,
            Description = producto.Description,
            Price = producto.Price,
            Discount = discount,
            FinalPrice = finalPrice
        };
    }
}
