using cy_api.Api.DTO.PricePlans.FormSubmissions;
using FluentValidation;

namespace cy_api.Api.Services.Validators;

public class EditPricePlanFormSubmissionValidator : AbstractValidator<EditPricePlanSubmission>
{
    private readonly int _minimumPriceKr = 0;
    private readonly int _minimumPriceOre = 0;
    private readonly int _maxPriceOre = 99;
    
    public EditPricePlanFormSubmissionValidator()
    {
        RuleFor(s => s.Name).NotNull().NotEmpty().MaximumLength(50);
        RuleFor(s => s.Description).NotNull().NotEmpty().MaximumLength(300);
        RuleFor(s => s.PriceKr).NotNull().WithMessage("PriceKr is required");
        RuleFor(s => s.PriceOre).NotNull().WithMessage("PriceOre is required");
        RuleFor(s => s.PriceKr).GreaterThanOrEqualTo(_minimumPriceKr).WithMessage($"PriceKr must be greater than or equal to {_minimumPriceKr}");
        RuleFor(s => s.PriceOre).GreaterThanOrEqualTo(_minimumPriceOre).WithMessage($"PriceOre must be greater than or equal to {_minimumPriceOre}");
        RuleFor(s => s.PriceOre).LessThanOrEqualTo(_maxPriceOre).WithMessage($"PriceOre must be less than or equal to {_maxPriceOre}");
    }
}