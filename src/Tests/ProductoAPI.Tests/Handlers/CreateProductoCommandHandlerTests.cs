namespace ProductoAPI.Tests.Handlers;

using Moq;
using Xunit;
using FluentAssertions;
using ProductoAPI.Application.Commands;
using ProductoAPI.Application.DTOs;
using ProductoAPI.Application.Handlers;
using ProductoAPI.Application.Validators;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Interfaces;

public class CreateProductoCommandHandlerTests
{
    private readonly Mock<IProductoRepository> _repositoryMock;
    private readonly Mock<IDiscountService> _discountServiceMock;
    private readonly Mock<IProductoStatusCache> _statusCacheMock;
    private readonly CreateProductoRequestValidator _validator;
    private readonly CreateProductoCommandHandler _handler;

    public CreateProductoCommandHandlerTests()
    {
        _repositoryMock = new Mock<IProductoRepository>();
        _discountServiceMock = new Mock<IDiscountService>();
        _statusCacheMock = new Mock<IProductoStatusCache>();
        _validator = new CreateProductoRequestValidator();

        _handler = new CreateProductoCommandHandler(
            _repositoryMock.Object,
            _discountServiceMock.Object,
            _statusCacheMock.Object,
            _validator);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateProducto()
    {
        // Arrange
        var request = new CreateProductoRequest
        {
            Name = "Producto Test",
            Status = 1,
            Stock = 10,
            Description = "Descripción test",
            Price = 100m
        };

        var command = new CreateProductoCommand(request);
        var productoCreado = new Producto
        {
            ProductId = 1,
            Name = request.Name,
            Status = request.Status,
            Stock = request.Stock,
            Description = request.Description,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow
        };

        var statusDictionary = new Dictionary<int, string> { { 1, "Active" } };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Producto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(productoCreado);

        _discountServiceMock
            .Setup(d => d.GetDiscountByProductIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        _statusCacheMock
            .Setup(s => s.GetStatusDictionaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(statusDictionary);

        _statusCacheMock
            .Setup(s => s.GetStatusName(It.IsAny<int>(), It.IsAny<Dictionary<int, string>>()))
            .Returns("Active");

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.ProductId.Should().Be(1);
        response.Name.Should().Be("Producto Test");
        response.StatusName.Should().Be("Active");
        response.Discount.Should().Be(10);
        response.FinalPrice.Should().Be(90m);

        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Producto>(), It.IsAny<CancellationToken>()), Times.Once);
        _discountServiceMock.Verify(d => d.GetDiscountByProductIdAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidStatus_ShouldThrowValidationException()
    {
        // Arrange
        var request = new CreateProductoRequest
        {
            Name = "Producto Test",
            Status = 5, // Invalid status
            Stock = 10,
            Description = "Descripción test",
            Price = 100m
        };

        var command = new CreateProductoCommand(request);

        // Act & Assert
        await Assert.ThrowsAsync<FluentValidation.ValidationException>(
            () => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithZeroPrice_ShouldThrowValidationException()
    {
        // Arrange
        var request = new CreateProductoRequest
        {
            Name = "Producto Test",
            Status = 1,
            Stock = 10,
            Description = "Descripción test",
            Price = 0 // Invalid price
        };

        var command = new CreateProductoCommand(request);

        // Act & Assert
        await Assert.ThrowsAsync<FluentValidation.ValidationException>(
            () => _handler.Handle(command, CancellationToken.None));
    }
}
