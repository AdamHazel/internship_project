using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

public interface ILocationAdminsService
{
    Task<LocationAdmin> CreateLocationAdminAsync(string externalId, string email, Guid? locationId);
    Task<LocationAdmin?> GetLocationAdminByIdAsync(Guid id);
    Task<IEnumerable<LocationAdmin>> GetAllLocationAdminsAsync();
    Task<LocationAdmin> UpdateLocationAdminAsync(Guid id, string? firstName, string? lastName, string? email, Guid? locationId, bool? isActive);
    Task DeleteLocationAdminAsync(Guid id);
}
