using cy_api.Api.DTO.Games.FormSubmissions;
using FluentValidation;

namespace cy_api.Api.Services.Validators;

public class EditGameFormSubmissionValidator : AbstractValidator<EditGameSubmission>
{
    private const int MaxDescriptionLength = 500;
    public EditGameFormSubmissionValidator()
    {
        RuleFor(s => s.Name).NotNull().NotEmpty().MaximumLength(50);
        RuleFor(s => s.Version).NotNull().GreaterThan(0);
        RuleFor(s => s.GameType).NotNull().NotEmpty();
        RuleFor(s => s.Location).NotNull().NotEmpty();
        RuleFor(s => s.PricePlanId).NotNull().NotEmpty();
        RuleFor(s => s.Description).NotNull().NotEmpty().MaximumLength(MaxDescriptionLength);
    }
}