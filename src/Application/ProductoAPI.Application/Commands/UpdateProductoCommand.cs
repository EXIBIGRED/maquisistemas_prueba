namespace ProductoAPI.Application.Commands;

using MediatR;
using ProductoAPI.Application.DTOs;

/// <summary>
/// Comando para actualizar un producto existente
/// Implementa el patrón CQRS
/// </summary>
public record UpdateProductoCommand(UpdateProductoRequest Request) : IRequest<ProductoResponse>;
