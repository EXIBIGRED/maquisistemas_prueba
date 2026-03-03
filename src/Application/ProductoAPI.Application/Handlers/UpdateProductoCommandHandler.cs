namespace ProductoAPI.Application.Handlers;

using MediatR;
using FluentValidation;
using ProductoAPI.Application.Commands;
using ProductoAPI.Application.DTOs;
using ProductoAPI.Application.Validators;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Interfaces;

/// <summary>
/// Handler para el comando UpdateProducto
/// </summary>
public class UpdateProductoCommandHandler : IRequestHandler<UpdateProductoCommand, ProductoResponse>
{
    private readonly IProductoRepository _repository;
    private readonly IDiscountService _discountService;
    private readonly IProductoStatusCache _statusCache;
    private readonly IValidator<UpdateProductoRequest> _validator;

    public UpdateProductoCommandHandler(
        IProductoRepository repository,
        IDiscountService discountService,
        IProductoStatusCache statusCache,
        UpdateProductoRequestValidator validator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _discountService = discountService ?? throw new ArgumentNullException(nameof(discountService));
        _statusCache = statusCache ?? throw new ArgumentNullException(nameof(statusCache));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<ProductoResponse> Handle(UpdateProductoCommand request, CancellationToken cancellationToken)
    {
        // Validar el request
        var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Verificar que el producto existe
        var productoExistente = await _repository.GetByIdAsync(request.Request.ProductId, cancellationToken);
        if (productoExistente == null)
        {
            throw new KeyNotFoundException($"Producto con ID {request.Request.ProductId} no encontrado");
        }

        // Actualizar los datos
        productoExistente.Name = request.Request.Name;
        productoExistente.Status = request.Request.Status;
        productoExistente.Stock = request.Request.Stock;
        productoExistente.Description = request.Request.Description;
        productoExistente.Price = request.Request.Price;
        productoExistente.UpdatedAt = DateTime.UtcNow;

        // Guardar cambios
        var productoActualizado = await _repository.UpdateAsync(productoExistente, cancellationToken);

        // Obtener descuento
        var discount = await _discountService.GetDiscountByProductIdAsync(productoActualizado.ProductId, cancellationToken);

        // Obtener diccionario de estados
        var statusDictionary = await _statusCache.GetStatusDictionaryAsync(cancellationToken);
        var statusName = _statusCache.GetStatusName(productoActualizado.Status, statusDictionary);

        // Calcular precio final
        var finalPrice = productoActualizado.Price * (100 - discount) / 100;

        return new ProductoResponse
        {
            ProductId = productoActualizado.ProductId,
            Name = productoActualizado.Name,
            StatusName = statusName,
            Stock = productoActualizado.Stock,
            Description = productoActualizado.Description,
            Price = productoActualizado.Price,
            Discount = discount,
            FinalPrice = finalPrice
        };
    }
}
