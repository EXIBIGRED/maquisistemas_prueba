namespace ProductoAPI.Application.Commands;

using MediatR;
using ProductoAPI.Application.DTOs;

/// <summary>
/// Comando para crear un nuevo producto
/// Implementa el patrón CQRS
/// </summary>
public record CreateProductoCommand(CreateProductoRequest Request) : IRequest<ProductoResponse>;
