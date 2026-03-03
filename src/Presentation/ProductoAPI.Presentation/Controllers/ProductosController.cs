namespace ProductoAPI.Presentation.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductoAPI.Application.Commands;
using ProductoAPI.Application.DTOs;
using ProductoAPI.Application.Queries;

/// <summary>
/// Controlador para gestionar las operaciones de Productos
/// Endpoints RESTful seguindo los mejores estándares
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class ProductosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductosController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    /// <summary>
    /// Obtener un producto por ID
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Datos del producto con descuento y estado</returns>
    [HttpGet("{id}", Name = "GetProductoById")]
    public async Task<ActionResult<ProductoResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetProductoByIdQuery(id);
            var resultado = await _mediator.Send(query, cancellationToken);
            return Ok(resultado);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Producto con ID {id} no encontrado" });
        }
    }

    /// <summary>
    /// Crear un nuevo producto
    /// </summary>
    /// <param name="request">Datos del producto a crear</param>
    /// <returns>Producto creado con descuento y estado</returns>
    [HttpPost]
    public async Task<ActionResult<ProductoResponse>> Create(
        [FromBody] CreateProductoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new CreateProductoCommand(request);
            var resultado = await _mediator.Send(command, cancellationToken);
            return CreatedAtRoute("GetProductoById", new { id = resultado.ProductId }, resultado);
        }
        catch (FluentValidation.ValidationException ex)
        {
            var errors = ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
            return BadRequest(new { message = "Validation failed", errors });
        }
    }

    /// <summary>
    /// Actualizar un producto existente
    /// </summary>
    /// <param name="id">ID del producto a actualizar</param>
    /// <param name="request">Nuevos datos del producto</param>
    /// <returns>Producto actualizado</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ProductoResponse>> Update(
        int id,
        [FromBody] UpdateProductoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (id != request.ProductId)
            {
                return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo" });
            }

            var command = new UpdateProductoCommand(request);
            var resultado = await _mediator.Send(command, cancellationToken);
            return Ok(resultado);
        }
        catch (FluentValidation.ValidationException ex)
        {
            var errors = ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
            return BadRequest(new { message = "Validation failed", errors });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Producto con ID {id} no encontrado" });
        }
    }
}
