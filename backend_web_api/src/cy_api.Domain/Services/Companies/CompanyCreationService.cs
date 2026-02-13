using System.Net.Mail;
using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Models.Company;

namespace cy_api.Domain.Services.Companies;

public class CompanyCreationService : ICompanyCreationService
{
    public Company CreateCompany(Guid id, string name, string email)
    {
        if (!MailAddress.TryCreate(email, out var emailAddress))
            return new Company
            {
                Id = Guid.Empty,
                Name = string.Empty,
                ContactEmail = string.Empty,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
        
        return new Company
        {
            Id   =  id,
            Name = name,
            ContactEmail =  email,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }
}