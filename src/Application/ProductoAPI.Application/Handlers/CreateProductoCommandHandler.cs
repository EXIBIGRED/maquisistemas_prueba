namespace ProductoAPI.Application.Handlers;

using MediatR;
using FluentValidation;
using ProductoAPI.Application.Commands;
using ProductoAPI.Application.DTOs;
using ProductoAPI.Application.Validators;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Interfaces;

/// <summary>
/// Handler para el comando CreateProducto
/// Esta es la orquestación de la lógica de negocio
/// </summary>
public class CreateProductoCommandHandler : IRequestHandler<CreateProductoCommand, ProductoResponse>
{
    private readonly IProductoRepository _repository;
    private readonly IDiscountService _discountService;
    private readonly IProductoStatusCache _statusCache;
    private readonly IValidator<CreateProductoRequest> _validator;

    public CreateProductoCommandHandler(
        IProductoRepository repository,
        IDiscountService discountService,
        IProductoStatusCache statusCache,
        CreateProductoRequestValidator validator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _discountService = discountService ?? throw new ArgumentNullException(nameof(discountService));
        _statusCache = statusCache ?? throw new ArgumentNullException(nameof(statusCache));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<ProductoResponse> Handle(CreateProductoCommand request, CancellationToken cancellationToken)
    {
        // Validar el request
        var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Crear la entidad
        var producto = new Producto
        {
            Name = request.Request.Name,
            Status = request.Request.Status,
            Stock = request.Request.Stock,
            Description = request.Request.Description,
            Price = request.Request.Price,
            CreatedAt = DateTime.UtcNow
        };

        // Guardar en la base de datos
        var productoCreado = await _repository.CreateAsync(producto, cancellationToken);

        // Obtener descuento
        var discount = await _discountService.GetDiscountByProductIdAsync(productoCreado.ProductId, cancellationToken);

        // Obtener diccionario de estados
        var statusDictionary = await _statusCache.GetStatusDictionaryAsync(cancellationToken);
        var statusName = _statusCache.GetStatusName(productoCreado.Status, statusDictionary);

        // Calcular precio final
        var finalPrice = productoCreado.Price * (100 - discount) / 100;

        return new ProductoResponse
        {
            ProductId = productoCreado.ProductId,
            Name = productoCreado.Name,
            StatusName = statusName,
            Stock = productoCreado.Stock,
            Description = productoCreado.Description,
            Price = productoCreado.Price,
            Discount = discount,
            FinalPrice = finalPrice
        };
    }
}
