
using FluentValidation;
using SmartInventory.Application.Commands;
using SmartInventory.Infrastructure.Interfaces;

namespace SmartInventory.Application.Validators
{
    public class UpdateProductCommandValidator
        : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Product ID is required.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.SKU)
                .NotEmpty()
                .MaximumLength(50)
                .MustAsync(async (command, sku, cancellationToken) =>
                    !await productRepository.ExistsBySkuAsync(
                        sku, command.Id))
                .WithMessage("A product with this SKU already exists.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0);

        }
    }
}
