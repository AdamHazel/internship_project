using cy_api.Domain.Models.Company;
namespace cy_api.Domain.Interfaces.Companies;

public interface ICompanyCreationService
{
    Company CreateCompany(Guid id, string name, string email);
}