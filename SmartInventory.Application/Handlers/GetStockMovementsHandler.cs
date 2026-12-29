using MediatR;
using SmartInventory.Application.DTOs;
using SmartInventory.Application.Queries;
using SmartInventory.Infrastructure.Interfaces;

namespace SmartInventory.Application.Handlers
{
    public class GetStockMovementsHandler : IRequestHandler<GetStockMovementsQuery, PagedResult<StockMovementDto>>
    {
        private readonly IStockMovementRepository _repository;

        public GetStockMovementsHandler(
            IStockMovementRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<StockMovementDto>> Handle(
            GetStockMovementsQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _repository.GetPagedAsync(
                request.PageNumber,
                request.PageSize);

            var movements = items.Select(x => new StockMovementDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                Quantity = x.Quantity,
                StockBefore = x.StockBefore,
                StockAfter = x.StockAfter,
                MovementType = x.MovementType.ToString(),
                Notes = x.Notes,
                CreatedAt = x.CreatedAt
            }).ToList();

            return new PagedResult<StockMovementDto>
            {
                Items = movements,
                Page = request.PageNumber,
                PageSize = request.PageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(
                    (double)totalCount / request.PageSize)
            };
        }
    }
}