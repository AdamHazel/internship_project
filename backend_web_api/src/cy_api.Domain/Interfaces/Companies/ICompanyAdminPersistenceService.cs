using cy_api.Domain.Models.Users;
using cy_api.Domain.Records.CompanyAdmin;

namespace cy_api.Domain.Interfaces.Companies;

public interface ICompanyAdminPersistenceService
{
    Task<ICollection<CompanyAdminWithExternalId>> GetConnectedAdminIdsAsync(Guid companyId, CancellationToken ct);
    Task<bool> AddCompanyAdminFromExistingUserAsync(Guid companyId, Guid systemUserId, CancellationToken ct = default);
    Task<bool> AddCompanyAdminWithNewUserAsync(Guid companyId, SystemUser systemUser, CancellationToken ct = default);
    Task<bool> CompanyAdminExistsAsync(Guid companyId, Guid systemUserId, CancellationToken ct = default);
    Task<bool> RemoveCompanyAdminAsync(Guid companyId, Guid systemUserId, CancellationToken ct = default);
    Task<bool> UserIsACompanyAdminAsync(Guid systemUserId, CancellationToken ct = default);
}