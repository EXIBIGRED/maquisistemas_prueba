namespace ProductoAPI.Application.Queries;

using MediatR;
using ProductoAPI.Application.DTOs;

/// <summary>
/// Query para obtener un producto por ID
/// Implementa el patrón CQRS
/// </summary>
public record GetProductoByIdQuery(int ProductoId) : IRequest<ProductoResponse>;
