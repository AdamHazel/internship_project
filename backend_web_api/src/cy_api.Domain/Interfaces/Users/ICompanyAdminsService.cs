using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

public interface ICompanyAdminsService
{
    Task<CompanyAdmin> CreateCompanyAdminAsync(string externalId, string email, Guid companyId);
    Task<CompanyAdmin?> GetCompanyAdminByIdAsync(Guid id);
    Task<IEnumerable<CompanyAdmin>> GetAllCompanyAdminsAsync();
    Task<CompanyAdmin> UpdateCompanyAdminAsync(Guid id, string? firstName, string? lastName, string? email, bool? isActive);
    Task DeleteCompanyAdminAsync(Guid id);
}
