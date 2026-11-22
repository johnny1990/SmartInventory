using FluentValidation;
using SmartInventory.Application.Commands;

namespace SmartInventory.Application.Validators
{
    public class CreateProductCommandValidator
        : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Product name is required.")
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Product name cannot contain only whitespace.")
                .MaximumLength(200)
                .WithMessage("Product name cannot exceed 200 characters.");

            RuleFor(x => x.SKU)
                .NotEmpty()
                .WithMessage("SKU is required.")
                .Must(sku => !string.IsNullOrWhiteSpace(sku))
                .WithMessage("SKU cannot contain only whitespace.")
                .MaximumLength(50)
                .WithMessage("SKU cannot exceed 50 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Product price must be greater than zero.");

            RuleFor(x => x.QuantityInStock)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Initial stock quantity cannot be negative.");

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category ID is required.");
        }
    }
}
