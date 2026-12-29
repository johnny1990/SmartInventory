using MediatR;
using SmartInventory.Application.DTOs;

namespace SmartInventory.Application.Queries
{
    public record GetStockMovementsQuery(
        int PageNumber = 1,
        int PageSize = 10)
        : IRequest<PagedResult<StockMovementDto>>;
}