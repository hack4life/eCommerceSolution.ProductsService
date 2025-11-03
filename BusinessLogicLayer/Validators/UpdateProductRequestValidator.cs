using BusinessLogicLayer.DTO;
using FluentValidation;

namespace BusinessLogicLayer.Validators
{
    public class UpdateProductRequestValidator : AbstractValidator<ProductUpdateRequest>
    {
        public UpdateProductRequestValidator()
        {
            RuleFor(m => m.ProductID)
                .NotEmpty().WithMessage("Product ID is required.");
            RuleFor(m => m.ProductName)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(50).WithMessage("Product name should not exceed 50 characters.");
            RuleFor(m => m.Category)
                .NotEmpty().WithMessage("Product Category is required.")
                .MaximumLength(50).WithMessage("Product category should not exceed 50 characters.");
            RuleFor(m => m.UnitPrice)
                .NotEmpty().WithMessage("Product unit price is required.")
                .Must(price => price > 0).WithMessage("Price must be greater than 0");
            RuleFor(m => m.QuantityInStock)
                .NotEmpty().WithMessage("Product quantity in stock is required.")
                .Must(quantityInStock => quantityInStock > 0);
        }
    }
}
