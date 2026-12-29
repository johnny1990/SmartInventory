using SmartInventory.Domain.Entities;

namespace SmartInventory.Infrastructure.Interfaces
{
    public interface IStockMovementRepository
    {
        Task<(List<StockMovement> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);

        Task AddAsync(StockMovement movement);
    }
}