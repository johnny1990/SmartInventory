
using FluentValidation;
using SmartInventory.Application.Commands;
using SmartInventory.Domain.Enums;

namespace SmartInventory.Application.Validators
{
    public class CreateStockMovementCommandValidator
        : AbstractValidator<CreateStockMovementCommand>
    {
        public CreateStockMovementCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required.");

            RuleFor(x => x.MovementType)
                .IsInEnum()
                .WithMessage("Invalid movement type.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .When(x =>
                    x.MovementType == MovementType.StockIn ||
                    x.MovementType == MovementType.StockOut)
                .WithMessage("Quantity must be greater than zero for Stock In and Stock Out.");

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MovementType == MovementType.Adjustment)
                .WithMessage("Adjustment quantity cannot be negative.");

            RuleFor(x => x.Notes)
                .MaximumLength(500);
        }
    }
}
