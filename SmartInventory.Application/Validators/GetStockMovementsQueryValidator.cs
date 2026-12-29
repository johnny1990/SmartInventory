using FluentValidation;
using SmartInventory.Application.Queries;

namespace SmartInventory.Application.Validators
{
    public class GetStockMovementsQueryValidator
        : AbstractValidator<GetStockMovementsQuery>
    {
        public GetStockMovementsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than zero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");
        }
    }
}