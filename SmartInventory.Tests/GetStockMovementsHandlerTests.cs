using Moq;
using SmartInventory.Application.Handlers;
using SmartInventory.Application.Queries;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Enums;
using SmartInventory.Infrastructure.Interfaces;

namespace SmartInventory.Tests
{
    [TestFixture]
    public class GetStockMovementsHandlerTests
    {
        private Mock<IStockMovementRepository> _repository = null!;
        private GetStockMovementsHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            _repository = new Mock<IStockMovementRepository>();

            _handler = new GetStockMovementsHandler(
                _repository.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnPagedStockMovements()
        {
            // Arrange
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop"
            };

            var movements = new List<StockMovement>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Product = product,
                    Quantity = 15,
                    StockBefore = 0,
                    StockAfter = 15,
                    MovementType = MovementType.StockIn,
                    Notes = "Supplier",
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Product = product,
                    Quantity = 5,
                    StockBefore = 15,
                    StockAfter = 10,
                    MovementType = MovementType.StockOut,
                    Notes = "Customer",
                    CreatedAt = DateTime.UtcNow
                }
            };

            _repository
                .Setup(x => x.GetPagedAsync(1, 10))
                .ReturnsAsync((movements, 25));

            // Act
            var result = await _handler.Handle(
                new GetStockMovementsQuery(),
                CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Items.Count, Is.EqualTo(2));

            Assert.That(result.Page, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(10));
            Assert.That(result.TotalItems, Is.EqualTo(25));
            Assert.That(result.TotalPages, Is.EqualTo(3));

            Assert.That(result.Items[0].ProductName, Is.EqualTo("Laptop"));
            Assert.That(result.Items[0].Quantity, Is.EqualTo(15));
            Assert.That(result.Items[0].StockBefore, Is.EqualTo(0));
            Assert.That(result.Items[0].StockAfter, Is.EqualTo(15));
            Assert.That(result.Items[0].MovementType, Is.EqualTo("StockIn"));

            Assert.That(result.Items[1].StockBefore, Is.EqualTo(15));
            Assert.That(result.Items[1].StockAfter, Is.EqualTo(10));

            _repository.Verify(
                x => x.GetPagedAsync(1, 10),
                Times.Once);
        }

        [Test]
        public async Task Handle_WhenNoMovements_ShouldReturnEmptyPage()
        {
            // Arrange
            _repository
                .Setup(x => x.GetPagedAsync(1, 10))
                .ReturnsAsync((new List<StockMovement>(), 0));

            // Act
            var result = await _handler.Handle(
                new GetStockMovementsQuery(),
                CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Items, Is.Empty);

            Assert.That(result.Page, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(10));
            Assert.That(result.TotalItems, Is.EqualTo(0));
            Assert.That(result.TotalPages, Is.EqualTo(0));

            _repository.Verify(
                x => x.GetPagedAsync(1, 10),
                Times.Once);
        }

        [Test]
        public async Task Handle_ShouldPassRequestedPaginationParameters()
        {
            // Arrange
            _repository
                .Setup(x => x.GetPagedAsync(2, 5))
                .ReturnsAsync((new List<StockMovement>(), 12));

            // Act
            var result = await _handler.Handle(
                new GetStockMovementsQuery(2, 5),
                CancellationToken.None);

            // Assert
            Assert.That(result.Page, Is.EqualTo(2));
            Assert.That(result.PageSize, Is.EqualTo(5));
            Assert.That(result.TotalItems, Is.EqualTo(12));
            Assert.That(result.TotalPages, Is.EqualTo(3));

            _repository.Verify(
                x => x.GetPagedAsync(2, 5),
                Times.Once);
        }
    }
}