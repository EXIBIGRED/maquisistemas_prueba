namespace ProductoAPI.Tests.Handlers;

using Moq;
using Xunit;
using FluentAssertions;
using ProductoAPI.Application.Queries;
using ProductoAPI.Application.Handlers;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Interfaces;

public class GetProductoByIdQueryHandlerTests
{
    private readonly Mock<IProductoRepository> _repositoryMock;
    private readonly Mock<IDiscountService> _discountServiceMock;
    private readonly Mock<IProductoStatusCache> _statusCacheMock;
    private readonly GetProductoByIdQueryHandler _handler;

    public GetProductoByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IProductoRepository>();
        _discountServiceMock = new Mock<IDiscountService>();
        _statusCacheMock = new Mock<IProductoStatusCache>();

        _handler = new GetProductoByIdQueryHandler(
            _repositoryMock.Object,
            _discountServiceMock.Object,
            _statusCacheMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidId_ShouldReturnProducto()
    {
        // Arrange
        var productoId = 1;
        var producto = new Producto
        {
            ProductId = productoId,
            Name = "Producto Test",
            Status = 1,
            Stock = 10,
            Description = "Descripción test",
            Price = 100m,
            CreatedAt = DateTime.UtcNow
        };

        var statusDictionary = new Dictionary<int, string> { { 1, "Active" } };
        var query = new GetProductoByIdQuery(productoId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(productoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(producto);

        _discountServiceMock
            .Setup(d => d.GetDiscountByProductIdAsync(productoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        _statusCacheMock
            .Setup(s => s.GetStatusDictionaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(statusDictionary);

        _statusCacheMock
            .Setup(s => s.GetStatusName(1, It.IsAny<Dictionary<int, string>>()))
            .Returns("Active");

        // Act
        var response = await _handler.Handle(query, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.ProductId.Should().Be(productoId);
        response.Name.Should().Be("Producto Test");
        response.StatusName.Should().Be("Active");
        response.Discount.Should().Be(5);
        response.FinalPrice.Should().Be(95m);

        _repositoryMock.Verify(r => r.GetByIdAsync(productoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var productoId = 999;
        var query = new GetProductoByIdQuery(productoId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(productoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Producto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _handler.Handle(query, CancellationToken.None));
    }
}
