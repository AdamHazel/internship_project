using cy_api.Api.DTO.CompanyAdmin.FormSubmissions;
using FluentValidation;

namespace cy_api.Api.Services.Validators;

public class AddCompanyAdminSubmissionValidator : AbstractValidator<AddCompanyAdminSubmission>
{
    private const int MaxLength = 100;
    
    public AddCompanyAdminSubmissionValidator()
    {
        RuleFor(x => x.AdminName).NotEmpty().MaximumLength(MaxLength);
        RuleFor(x => x.AdminEmail).NotEmpty().MaximumLength(MaxLength).EmailAddress();
    }
}