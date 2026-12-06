
using FluentValidation;
using SmartInventory.Application.Commands;
using SmartInventory.Infrastructure.Interfaces;

namespace SmartInventory.Application.Validators
{
    public class CreateProductCommandValidator
        : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Product name is required.")
                .MaximumLength(200)
                .WithMessage("Product name cannot exceed 200 characters.");

            RuleFor(x => x.SKU)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("SKU is required.")
                .MaximumLength(50)
                .WithMessage("SKU cannot exceed 50 characters.")
                .MustAsync(async (sku, cancellationToken) =>
                    !await productRepository.ExistsBySkuAsync(sku))
                .WithMessage("A product with this SKU already exists.");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Product price must be greater than zero.");

            RuleFor(x => x.QuantityInStock)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Initial stock quantity cannot be negative.");

            RuleFor(x => x.CategoryId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Category ID is required.")
                .MustAsync(async (categoryId, cancellationToken) =>
                    await categoryRepository.GetByIdAsync(categoryId) != null)
                .WithMessage("The specified category does not exist.");
        }
    }
}
