using cy_api.Domain.Models.Company;
using cy_api.Domain.Records.Companies;

namespace cy_api.Domain.Interfaces.Companies;

public interface ICompanyPersistenceService
{
    Task<bool> AddCompanyAsync(Company c, CancellationToken ct = default);
    Task<bool> CompanyExistsByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> CompanyExistsByNameAsync(string name, CancellationToken ct = default);
    Task<bool> RemoveCompanyByIdAsync(Guid id, CancellationToken ct = default);
    Task<ICollection<CompanyInformation>> GetAllCompaniesAsync(CancellationToken ct = default);
    Task<ICollection<CompanyId>> GetAllCompanyIdsAsync(CancellationToken ct = default);
    Task<bool> UpdateCompanyInformationAsync(Guid id, string name, string contactEmail, CancellationToken ct = default);
}